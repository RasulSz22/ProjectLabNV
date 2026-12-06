using Microsoft.AspNetCore.Mvc;
using ProjectLabNV.DTOs;
using ProjectLabNV.Services.Interfaces;

namespace ProjectLabNV.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueueController : ControllerBase
{
    private readonly IQueueService _queueService;

    public QueueController(IQueueService queueService)
    {
        _queueService = queueService;
    }

    // POST: api/queue
    [HttpPost]
    public async Task<IActionResult> AddCustomer(
        [FromBody] CreateQueueRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Customer name is required.");

        var result = await _queueService.AddCustomerAsync(request);

        return CreatedAtAction(
            nameof(GetCustomerById),
            new { id = result.Id },
            result);
    }

    // GET: api/queue
    [HttpGet]
    public async Task<IActionResult> GetWaitingCustomers()
    {
        var customers = await _queueService.GetWaitingCustomersAsync();

        return Ok(customers);
    }

    // GET: api/queue/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCustomerById(int id)
    {
        var customer = await _queueService.GetCustomerByIdAsync(id);

        if (customer == null)
            return NotFound("Customer not found.");

        return Ok(customer);
    }

    // POST: api/queue/next
    [HttpPost("next")]
    public async Task<IActionResult> CallNext()
    {
        var customer = await _queueService.CallNextAsync();

        if (customer == null)
            return NoContent();

        return Ok(customer);
    }

    // DELETE: api/queue/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> RemoveCustomer(int id)
    {
        var result = await _queueService.RemoveCustomerAsync(id);

        if (!result)
            return NotFound("Customer not found or cannot be removed.");

        return NoContent();
    }
}