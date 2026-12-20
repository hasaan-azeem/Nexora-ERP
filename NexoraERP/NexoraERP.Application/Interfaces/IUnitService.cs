using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;

namespace NexoraERP.Application.Interfaces;

public interface IUnitService
{
    Task<Result<List<UnitDto>>> GetAllAsync();

    Task<Result<List<UnitDto>>> GetActiveAsync();

    Task<Result<UnitDto>> GetByIdAsync(int id);

    Task<Result<UnitDto>> CreateAsync(UnitDto dto);

    Task<Result<UnitDto>> UpdateAsync(UnitDto dto);

    Task<Result> DeleteAsync(int id);
}