
using Microsoft.AspNetCore.Mvc;
using NexoraERP.Application.Interfaces;

namespace NexoraERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryTransactionsController : ControllerBase
{
    private readonly IInventoryTransactionService _service;

    public InventoryTransactionsController(
        IInventoryTransactionService service)
    {
        _service = service;
    }

    // GET: api/InventoryTransactions/product/5
    [HttpGet("product/{productId:int}")]
    public async Task<IActionResult> GetByProductId(int productId)
    {
        var result = await _service.GetByProductIdAsync(productId);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    // GET: api/InventoryTransactions/date-range?fromDate=2026-11-01&toDate=2026-11-19
    [HttpGet("date-range")]
    public async Task<IActionResult> GetByDateRange(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        if (!fromDate.HasValue || !toDate.HasValue)
        {
            return BadRequest(
                "Both fromDate and toDate are required.");
        }

        var result = await _service.GetByDateRangeAsync(
            fromDate.Value,
            toDate.Value);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}
