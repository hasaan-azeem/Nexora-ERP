
using Microsoft.AspNetCore.Mvc;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;

namespace NexoraERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SaleController : ControllerBase
{
    private readonly ISaleService _saleService;

    public SaleController(ISaleService saleService)
    {
        _saleService = saleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _saleService.GetAllAsync();

        if (!result.Success)
            return BadRequest(new { result.Message });

        return Ok(result.Data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _saleService.GetByIdAsync(id);

        if (!result.Success)
        {
            if (id <= 0)
                return BadRequest(new { result.Message });

            return NotFound(new { result.Message });
        }

        return Ok(result.Data);
    }

    [HttpGet("invoice/{invoiceNumber}")]
    public async Task<IActionResult> GetByInvoiceNumber(string invoiceNumber)
    {
        var result = await _saleService.GetByInvoiceNumberAsync(invoiceNumber);

        if (!result.Success)
            return NotFound(new { result.Message });

        return Ok(result.Data);
    }

    [HttpGet("date-range")]
    public async Task<IActionResult> GetByDateRange(
        [FromQuery] DateTime fromDate,
        [FromQuery] DateTime toDate)
    {
        var result = await _saleService.GetByDateRangeAsync(fromDate, toDate);

        if (!result.Success)
            return BadRequest(new { result.Message });

        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSaleDto dto)
    {
        var result = await _saleService.CreateAsync(dto);

        if (!result.Success)
            return BadRequest(new { result.Message });

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Data!.Id },
            result.Data);
    }
}
