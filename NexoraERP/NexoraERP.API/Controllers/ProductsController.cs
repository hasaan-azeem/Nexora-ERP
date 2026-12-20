
using Microsoft.AspNetCore.Mvc;
using NexoraERP.Application.Interfaces;
using NexoraERP.Application.DTOs;

namespace NexoraERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    // GET: api/Products
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _productService.GetAllAsync();
        return Ok(result);
    }

    // GET: api/Products/active
    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var result = await _productService.GetActiveAsync();
        return Ok(result);
    }

    // GET: api/Products/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _productService.GetByIdAsync(id);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    // GET: api/Products/barcode/123456
    [HttpGet("barcode/{barcode}")]
    public async Task<IActionResult> GetByBarcode(string barcode)
    {
        var result = await _productService.GetByBarcodeAsync(barcode);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    // GET: api/Products/sku/PROD-001
    [HttpGet("sku/{sku}")]
    public async Task<IActionResult> GetBySku(string sku)
    {
        var result = await _productService.GetBySkuAsync(sku);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    // POST: api/Products
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductDto dto)
    {
        var result = await _productService.CreateAsync(dto);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    // PUT: api/Products
    [HttpPut]
    public async Task<IActionResult> Update(
        [FromBody] UpdateProductDto dto)
    {
        var result = await _productService.UpdateAsync(dto);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    // DELETE: api/Products/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _productService.DeleteAsync(id);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    // POST: api/Products/5/stock-in
    [HttpPost("{id:int}/stock-in")]
    public async Task<IActionResult> StockIn(
        int id,
        [FromQuery] decimal quantity,
        [FromQuery] string? referenceNumber,
        [FromQuery] string? notes)
    {
        var result = await _productService.StockInAsync(
            id, quantity, referenceNumber, notes);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    // POST: api/Products/5/stock-out
    [HttpPost("{id:int}/stock-out")]
    public async Task<IActionResult> StockOut(
        int id,
        [FromQuery] decimal quantity,
        [FromQuery] string? referenceNumber,
        [FromQuery] string? notes)
    {
        var result = await _productService.StockOutAsync(
            id, quantity, referenceNumber, notes);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    // POST: api/Products/5/stock-adjustment
    [HttpPost("{id:int}/stock-adjustment")]
    public async Task<IActionResult> AdjustStock(
        int id,
        [FromQuery] decimal actualStock,
        [FromQuery] string? notes)
    {
        var result = await _productService.AdjustStockAsync(
            id, actualStock, notes);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}
