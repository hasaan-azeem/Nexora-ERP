
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Services;

public class BrandService : IBrandService
{
    private const int MaxNameLength = 100;
    private const int MaxDescriptionLength = 500;

    private readonly IBrandRepository _brandRepository;
    private readonly IUnitOfWork _unitOfWork;

    public BrandService(
        IBrandRepository brandRepository,
        IUnitOfWork unitOfWork)
    {
        _brandRepository = brandRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<BrandDto>>> GetAllAsync()
    {
        var brands = await _brandRepository.GetAllAsync();

        return Result<List<BrandDto>>.Ok(
            brands.Select(MapToDto).ToList());
    }

    public async Task<Result<List<BrandDto>>> GetActiveAsync()
    {
        var brands = await _brandRepository.GetActiveAsync();

        return Result<List<BrandDto>>.Ok(
            brands.Select(MapToDto).ToList());
    }

    public async Task<Result<BrandDto>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return Result<BrandDto>.Fail("Invalid brand ID.");

        var brand = await _brandRepository.GetByIdAsync(id);

        if (brand == null)
            return Result<BrandDto>.Fail("Brand not found.");

        return Result<BrandDto>.Ok(MapToDto(brand));
    }

    public async Task<Result<BrandDto>> CreateAsync(BrandDto dto)
    {
        if (dto == null)
            return Result<BrandDto>.Fail("Brand data is required.");

        var validationError = ValidateBrand(dto);

        if (validationError != null)
            return Result<BrandDto>.Fail(validationError);

        var name = dto.Name.Trim();

        if (await _brandRepository.ExistsByNameAsync(name))
        {
            return Result<BrandDto>.Fail(
                "A brand with this name already exists.");
        }

        var brand = new Brand
        {
            Name = name,
            Description = NormalizeDescription(dto.Description),
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _brandRepository.AddAsync(brand);
        await _unitOfWork.SaveChangesAsync();

        return Result<BrandDto>.Ok(
            MapToDto(brand),
            "Brand created successfully.");
    }

    public async Task<Result<BrandDto>> UpdateAsync(BrandDto dto)
    {
        if (dto == null)
            return Result<BrandDto>.Fail("Brand data is required.");

        if (dto.Id <= 0)
            return Result<BrandDto>.Fail("Valid brand ID is required.");

        var validationError = ValidateBrand(dto);

        if (validationError != null)
            return Result<BrandDto>.Fail(validationError);

        var brand = await _brandRepository.GetByIdAsync(dto.Id);

        if (brand == null)
            return Result<BrandDto>.Fail("Brand not found.");

        var name = dto.Name.Trim();

        if (!string.Equals(
                brand.Name,
                name,
                StringComparison.OrdinalIgnoreCase) &&
            await _brandRepository.ExistsByNameAsync(name))
        {
            return Result<BrandDto>.Fail(
                "A brand with this name already exists.");
        }

        brand.Name = name;
        brand.Description = NormalizeDescription(dto.Description);
        brand.IsActive = dto.IsActive;
        brand.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _brandRepository.UpdateAsync(brand);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (ConcurrencyException ex)
        {
            return Result<BrandDto>.Fail(ex.Message);
        }

        return Result<BrandDto>.Ok(
            MapToDto(brand),
            "Brand updated successfully.");
    }

    public async Task<Result> DeleteAsync(int id)
    {
        if (id <= 0)
            return Result.Fail("Invalid brand ID.");

        var brand = await _brandRepository.GetByIdAsync(id);

        if (brand == null)
            return Result.Fail("Brand not found.");

        if (!brand.IsActive)
            return Result.Fail("Brand is already inactive.");

        brand.IsActive = false;
        brand.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _brandRepository.UpdateAsync(brand);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (ConcurrencyException ex)
        {
            return Result.Fail(ex.Message);
        }

        return Result.Ok("Brand deactivated successfully.");
    }

    private static string? ValidateBrand(BrandDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return "Brand name is required.";

        if (dto.Name.Trim().Length > MaxNameLength)
            return $"Brand name cannot exceed {MaxNameLength} characters.";

        if (dto.Description?.Trim().Length > MaxDescriptionLength)
            return $"Brand description cannot exceed {MaxDescriptionLength} characters.";

        return null;
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
    }

    private static BrandDto MapToDto(Brand brand)
    {
        return new BrandDto
        {
            Id = brand.Id,
            Name = brand.Name,
            Description = brand.Description,
            IsActive = brand.IsActive,
            CreatedAt = brand.CreatedAt,
            UpdatedAt = brand.UpdatedAt
        };
    }
}
