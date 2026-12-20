
using Microsoft.AspNetCore.Mvc;
using NexoraERP.Application.Interfaces;

namespace NexoraERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerTransactionsController : ControllerBase
{
    private readonly ICustomerTransactionService _service;

    public CustomerTransactionsController(
        ICustomerTransactionService service)
    {
        _service = service;
    }

    [HttpGet("customer/{customerId:int}")]
    public async Task<IActionResult> GetByCustomerId(int customerId)
    {
        if (customerId <= 0)
            return BadRequest("Invalid customer ID.");

        var result = await _service.GetByCustomerIdAsync(customerId);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("date-range")]
    public async Task<IActionResult> GetByDateRange(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        if (!fromDate.HasValue || !toDate.HasValue)
            return BadRequest("Both fromDate and toDate are required.");

        var result = await _service.GetByDateRangeAsync(
            fromDate.Value,
            toDate.Value);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}
