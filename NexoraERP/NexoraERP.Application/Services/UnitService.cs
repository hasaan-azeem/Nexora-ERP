
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Services;

public class UnitService : IUnitService
{
    private const int MaxNameLength = 50;
    private const int MaxSymbolLength = 20;
    private const int MaxDescriptionLength = 200;

    private readonly IUnitRepository _unitRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UnitService(
        IUnitRepository unitRepository,
        IUnitOfWork unitOfWork)
    {
        _unitRepository = unitRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<UnitDto>>> GetAllAsync()
    {
        var units = await _unitRepository.GetAllAsync();

        return Result<List<UnitDto>>.Ok(
            units.Select(MapToDto).ToList());
    }

    public async Task<Result<List<UnitDto>>> GetActiveAsync()
    {
        var units = await _unitRepository.GetActiveAsync();

        return Result<List<UnitDto>>.Ok(
            units.Select(MapToDto).ToList());
    }

    public async Task<Result<UnitDto>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return Result<UnitDto>.Fail("Invalid unit ID.");

        var unit = await _unitRepository.GetByIdAsync(id);

        if (unit == null)
            return Result<UnitDto>.Fail("Unit not found.");

        return Result<UnitDto>.Ok(MapToDto(unit));
    }

    public async Task<Result<UnitDto>> CreateAsync(UnitDto dto)
    {
        if (dto == null)
            return Result<UnitDto>.Fail("Unit data is required.");

        var validationError = ValidateUnit(dto);

        if (validationError != null)
            return Result<UnitDto>.Fail(validationError);

        var name = dto.Name.Trim();
        var symbol = dto.Symbol.Trim();

        if (await _unitRepository.ExistsByNameAsync(name))
        {
            return Result<UnitDto>.Fail(
                "A unit with this name already exists.");
        }

        if (await _unitRepository.ExistsBySymbolAsync(symbol))
        {
            return Result<UnitDto>.Fail(
                "A unit with this symbol already exists.");
        }

        var unit = new Unit
        {
            Name = name,
            Symbol = symbol,
            Description = NormalizeDescription(dto.Description),
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _unitRepository.AddAsync(unit);
        await _unitOfWork.SaveChangesAsync();

        return Result<UnitDto>.Ok(
            MapToDto(unit),
            "Unit created successfully.");
    }

    public async Task<Result<UnitDto>> UpdateAsync(UnitDto dto)
    {
        if (dto == null)
            return Result<UnitDto>.Fail("Unit data is required.");

        if (dto.Id <= 0)
            return Result<UnitDto>.Fail("Valid unit ID is required.");

        var validationError = ValidateUnit(dto);

        if (validationError != null)
            return Result<UnitDto>.Fail(validationError);

        var unit = await _unitRepository.GetByIdAsync(dto.Id);

        if (unit == null)
            return Result<UnitDto>.Fail("Unit not found.");

        var name = dto.Name.Trim();
        var symbol = dto.Symbol.Trim();

        if (!string.Equals(
                unit.Name,
                name,
                StringComparison.OrdinalIgnoreCase) &&
            await _unitRepository.ExistsByNameAsync(name))
        {
            return Result<UnitDto>.Fail(
                "A unit with this name already exists.");
        }

        if (!string.Equals(
                unit.Symbol,
                symbol,
                StringComparison.OrdinalIgnoreCase) &&
            await _unitRepository.ExistsBySymbolAsync(symbol))
        {
            return Result<UnitDto>.Fail(
                "A unit with this symbol already exists.");
        }

        unit.Name = name;
        unit.Symbol = symbol;
        unit.Description = NormalizeDescription(dto.Description);
        unit.IsActive = dto.IsActive;
        unit.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _unitRepository.UpdateAsync(unit);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (ConcurrencyException ex)
        {
            return Result<UnitDto>.Fail(ex.Message);
        }

        return Result<UnitDto>.Ok(
            MapToDto(unit),
            "Unit updated successfully.");
    }

    public async Task<Result> DeleteAsync(int id)
    {
        if (id <= 0)
            return Result.Fail("Invalid unit ID.");

        var unit = await _unitRepository.GetByIdAsync(id);

        if (unit == null)
            return Result.Fail("Unit not found.");

        if (!unit.IsActive)
            return Result.Fail("Unit is already inactive.");

        // Soft delete preserves product history.
        unit.IsActive = false;
        unit.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _unitRepository.UpdateAsync(unit);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (ConcurrencyException ex)
        {
            return Result.Fail(ex.Message);
        }

        return Result.Ok("Unit deactivated successfully.");
    }

    private static string? ValidateUnit(UnitDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return "Unit name is required.";

        if (dto.Name.Trim().Length > MaxNameLength)
            return $"Unit name cannot exceed {MaxNameLength} characters.";

        if (string.IsNullOrWhiteSpace(dto.Symbol))
            return "Unit symbol is required.";

        if (dto.Symbol.Trim().Length > MaxSymbolLength)
            return $"Unit symbol cannot exceed {MaxSymbolLength} characters.";

        if (dto.Description?.Trim().Length > MaxDescriptionLength)
        {
            return $"Unit description cannot exceed {MaxDescriptionLength} characters.";
        }

        return null;
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
    }

    private static UnitDto MapToDto(Unit unit)
    {
        return new UnitDto
        {
            Id = unit.Id,
            Name = unit.Name,
            Symbol = unit.Symbol,
            Description = unit.Description,
            IsActive = unit.IsActive,
            CreatedAt = unit.CreatedAt,
            UpdatedAt = unit.UpdatedAt
        };
    }
}
