using ProjectLabNV.DTOs;

namespace ProjectLabNV.Services.Interfaces;

public interface IQueueService
{
    Task<QueueResponse> AddCustomerAsync(CreateQueueRequest request);

    Task<List<QueueResponse>> GetWaitingCustomersAsync();

    Task<QueueResponse?> GetCustomerByIdAsync(int id);

    Task<QueueResponse?> CallNextAsync();

    Task<bool> RemoveCustomerAsync(int id);
}
