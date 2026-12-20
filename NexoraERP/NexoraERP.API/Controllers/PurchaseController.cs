
using Microsoft.AspNetCore.Mvc;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;

namespace NexoraERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchaseController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;

    public PurchaseController(IPurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _purchaseService.GetAllAsync();

        if (!result.Success)
            return BadRequest(new { result.Message });

        return Ok(result.Data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _purchaseService.GetByIdAsync(id);

        if (!result.Success)
        {
            if (id <= 0)
                return BadRequest(new { result.Message });

            return NotFound(new { result.Message });
        }

        return Ok(result.Data);
    }

    [HttpGet("number/{purchaseNumber}")]
    public async Task<IActionResult> GetByPurchaseNumber(
        string purchaseNumber)
    {
        var result = await _purchaseService.GetByPurchaseNumberAsync(
            purchaseNumber);

        if (!result.Success)
            return NotFound(new { result.Message });

        return Ok(result.Data);
    }

    [HttpGet("date-range")]
    public async Task<IActionResult> GetByDateRange(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate)
    {
        var result = await _purchaseService.GetByDateRangeAsync(
            fromDate, toDate);

        if (!result.Success)
            return BadRequest(new { result.Message });

        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePurchaseDto dto)
    {
        var result = await _purchaseService.CreateAsync(dto);

        if (!result.Success)
            return BadRequest(new { result.Message });

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Data!.Id },
            result.Data);
    }
}
