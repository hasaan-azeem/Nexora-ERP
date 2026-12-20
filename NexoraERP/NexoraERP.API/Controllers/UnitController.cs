
using Microsoft.AspNetCore.Mvc;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;

namespace NexoraERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UnitController : ControllerBase
{
    private readonly IUnitService _unitService;

    public UnitController(IUnitService unitService)
    {
        _unitService = unitService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _unitService.GetAllAsync();

        return result.Success
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var result = await _unitService.GetActiveAsync();

        return result.Success
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid unit ID.");

        var result = await _unitService.GetByIdAsync(id);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UnitDto dto)
    {
        var result = await _unitService.CreateAsync(dto);

        if (!result.Success)
            return BadRequest(result);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Data!.Id },
            result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UnitDto dto)
    {
        if (id <= 0)
            return BadRequest("Invalid unit ID.");

        if (dto == null)
            return BadRequest("Unit data is required.");

        if (id != dto.Id)
        {
            return BadRequest(new
            {
                Success = false,
                Message = "Unit ID in URL does not match unit ID in request."
            });
        }

        var result = await _unitService.UpdateAsync(dto);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid unit ID.");

        var result = await _unitService.DeleteAsync(id);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }
}
