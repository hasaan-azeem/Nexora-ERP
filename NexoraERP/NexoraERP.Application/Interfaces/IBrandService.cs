using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;

namespace NexoraERP.Application.Interfaces;

public interface IBrandService
{
    Task<Result<List<BrandDto>>> GetAllAsync();

    Task<Result<List<BrandDto>>> GetActiveAsync();

    Task<Result<BrandDto>> GetByIdAsync(int id);

    Task<Result<BrandDto>> CreateAsync(BrandDto dto);

    Task<Result<BrandDto>> UpdateAsync(BrandDto dto);

    Task<Result> DeleteAsync(int id);
}