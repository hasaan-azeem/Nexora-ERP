
using Microsoft.AspNetCore.Mvc;
using NexoraERP.Application.DTOs.SaleReturns;
using NexoraERP.Application.Interfaces;

namespace NexoraERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SaleReturnsController : ControllerBase
{
    private readonly ISaleReturnService _saleReturnService;

    public SaleReturnsController(
        ISaleReturnService saleReturnService)
    {
        _saleReturnService = saleReturnService;
    }

    // GET: api/SaleReturns
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _saleReturnService.GetAllAsync();

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    // GET: api/SaleReturns/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _saleReturnService.GetByIdAsync(id);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    // GET: api/SaleReturns/sale/5
    [HttpGet("sale/{saleId:int}")]
    public async Task<IActionResult> GetBySaleId(int saleId)
    {
        var result = await _saleReturnService.GetBySaleIdAsync(saleId);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    // POST: api/SaleReturns
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateSaleReturnDto dto)
    {
        var result = await _saleReturnService.CreateAsync(dto);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}
