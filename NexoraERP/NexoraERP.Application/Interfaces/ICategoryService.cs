using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;

namespace NexoraERP.Application.Interfaces;

public interface ICategoryService
{
    Task<Result<List<CategoryDto>>> GetAllAsync();

    Task<Result<List<CategoryDto>>> GetActiveAsync();

    Task<Result<CategoryDto>> GetByIdAsync(int id);

    Task<Result<CategoryDto>> CreateAsync(CategoryDto dto);

    Task<Result<CategoryDto>> UpdateAsync(CategoryDto dto);

    Task<Result> DeleteAsync(int id);
}