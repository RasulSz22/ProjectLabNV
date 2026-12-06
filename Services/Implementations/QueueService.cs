using System.Data;
using Microsoft.EntityFrameworkCore;
using ProjectLabNV.Data;
using ProjectLabNV.DTOs;
using ProjectLabNV.Enums;
using ProjectLabNV.Models;
using ProjectLabNV.Services.Interfaces;

namespace ProjectLabNV.Services;

public class QueueService : IQueueService
{
    private readonly AppDbContext _context;

    public QueueService(AppDbContext context)
    {
        _context = context;
    }

    // Add new customer
    public async Task<QueueResponse> AddCustomerAsync(
        CreateQueueRequest request)
    {
        var customer = new QueueCustomer
        {
            Name = request.Name.Trim(),
            CreatedAt = DateTime.UtcNow,
            Status = QueueStatus.Waiting
        };

        _context.QueueCustomers.Add(customer);
        await _context.SaveChangesAsync();

        return (await GetCustomerByIdAsync(customer.Id))!;
    }

    // Get all waiting customers
    public async Task<List<QueueResponse>> GetWaitingCustomersAsync()
    {
        var customers = await _context.QueueCustomers
            .Where(x => x.Status == QueueStatus.Waiting)
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .ToListAsync();

        return customers.Select((customer, index) =>
            MapToResponse(customer, index + 1)).ToList();
    }

    // Get customer by ID and position
    public async Task<QueueResponse?> GetCustomerByIdAsync(int id)
    {
        var customer = await _context.QueueCustomers
            .FirstOrDefaultAsync(x => x.Id == id);

        if (customer == null)
            return null;

        int? position = null;

        if (customer.Status == QueueStatus.Waiting)
        {
            position = await _context.QueueCustomers.CountAsync(x =>
                x.Status == QueueStatus.Waiting &&
                (x.CreatedAt < customer.CreatedAt ||
                 (x.CreatedAt == customer.CreatedAt && x.Id < customer.Id))) + 1;
        }

        return MapToResponse(customer, position);
    }

    // Call next customer
    public async Task<QueueResponse?> CallNextAsync()
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var currentCustomer = await _context.QueueCustomers
            .FirstOrDefaultAsync(x => x.Status == QueueStatus.Serving);

        if (currentCustomer != null)
        {
            currentCustomer.Status = QueueStatus.Completed;
        }

        var nextCustomer = await _context.QueueCustomers
            .Where(x => x.Status == QueueStatus.Waiting)
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .FirstOrDefaultAsync();

        if (nextCustomer == null)
        {
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return null;
        }

        nextCustomer.Status = QueueStatus.Serving;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return MapToResponse(nextCustomer, null);
    }

    // Remove customer from queue
    public async Task<bool> RemoveCustomerAsync(int id)
    {
        var customer = await _context.QueueCustomers
            .FirstOrDefaultAsync(x => x.Id == id);

        if (customer == null ||
            customer.Status != QueueStatus.Waiting)
        {
            return false;
        }

        _context.QueueCustomers.Remove(customer);

        await _context.SaveChangesAsync();

        return true;
    }

    // Map Entity to DTO
    private static QueueResponse MapToResponse(
        QueueCustomer customer, int? position)
    {
        return new QueueResponse
        {
            Id = customer.Id,
            Name = customer.Name,
            CreatedAt = customer.CreatedAt,
            Status = customer.Status,
            Position = position
        };
    }
}
