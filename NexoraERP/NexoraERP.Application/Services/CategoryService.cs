
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Services;

public class CategoryService : ICategoryService
{
    private const int MaxNameLength = 100;
    private const int MaxDescriptionLength = 500;

    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<CategoryDto>>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();

        return Result<List<CategoryDto>>.Ok(
            categories.Select(MapToDto).ToList());
    }

    public async Task<Result<List<CategoryDto>>> GetActiveAsync()
    {
        var categories = await _categoryRepository.GetActiveAsync();

        return Result<List<CategoryDto>>.Ok(
            categories.Select(MapToDto).ToList());
    }

    public async Task<Result<CategoryDto>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return Result<CategoryDto>.Fail("Invalid category ID.");

        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
            return Result<CategoryDto>.Fail("Category not found.");

        return Result<CategoryDto>.Ok(MapToDto(category));
    }

    public async Task<Result<CategoryDto>> CreateAsync(CategoryDto dto)
    {
        if (dto == null)
            return Result<CategoryDto>.Fail("Category data is required.");

        var validation = ValidateCategory(dto.Name, dto.Description);

        if (validation != null)
            return Result<CategoryDto>.Fail(validation);

        var name = dto.Name.Trim();

        if (await _categoryRepository.ExistsByNameAsync(name))
            return Result<CategoryDto>.Fail(
                "A category with this name already exists.");

        var category = new Category
        {
            Name = name,
            Description = string.IsNullOrWhiteSpace(dto.Description)
                ? null
                : dto.Description.Trim(),
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _categoryRepository.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        var createdCategory = await _categoryRepository.GetByIdAsync(category.Id);

        if (createdCategory == null)
            return Result<CategoryDto>.Fail(
                "Category was created but could not be retrieved.");

        return Result<CategoryDto>.Ok(
            MapToDto(createdCategory),
            "Category created successfully.");
    }

    public async Task<Result<CategoryDto>> UpdateAsync(CategoryDto dto)
    {
        if (dto == null)
            return Result<CategoryDto>.Fail("Category data is required.");

        if (dto.Id <= 0)
            return Result<CategoryDto>.Fail("Valid category ID is required.");

        var validation = ValidateCategory(dto.Name, dto.Description);

        if (validation != null)
            return Result<CategoryDto>.Fail(validation);

        var category = await _categoryRepository.GetByIdAsync(dto.Id);

        if (category == null)
            return Result<CategoryDto>.Fail("Category not found.");

        var name = dto.Name.Trim();

        if (await _categoryRepository.ExistsByNameAsync(name) &&
            !string.Equals(
                category.Name,
                name,
                StringComparison.OrdinalIgnoreCase))
        {
            return Result<CategoryDto>.Fail(
                "A category with this name already exists.");
        }

        category.Name = name;
        category.Description = string.IsNullOrWhiteSpace(dto.Description)
            ? null
            : dto.Description.Trim();
        category.IsActive = dto.IsActive;
        category.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _categoryRepository.UpdateAsync(category);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (ConcurrencyException)
        {
            return Result<CategoryDto>.Fail(
                "This category was modified by another operation. Please reload it and try again.");
        }

        var updatedCategory = await _categoryRepository.GetByIdAsync(category.Id);

        if (updatedCategory == null)
            return Result<CategoryDto>.Fail(
                "Category was updated but could not be retrieved.");

        return Result<CategoryDto>.Ok(
            MapToDto(updatedCategory),
            "Category updated successfully.");
    }

    public async Task<Result> DeleteAsync(int id)
    {
        if (id <= 0)
            return Result.Fail("Invalid category ID.");

        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
            return Result.Fail("Category not found.");

        if (!category.IsActive)
            return Result.Fail("Category is already inactive.");

        category.IsActive = false;
        category.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _categoryRepository.UpdateAsync(category);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (ConcurrencyException)
        {
            return Result.Fail(
                "This category was modified by another operation. Please reload it and try again.");
        }

        return Result.Ok("Category deactivated successfully.");
    }

    private static string? ValidateCategory(
        string? name,
        string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Category name is required.";

        if (name.Trim().Length > MaxNameLength)
            return $"Category name cannot exceed {MaxNameLength} characters.";

        if (description?.Trim().Length > MaxDescriptionLength)
            return $"Description cannot exceed {MaxDescriptionLength} characters.";

        return null;
    }

    private static CategoryDto MapToDto(Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }
}
