
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;

namespace NexoraERP.Application.Interfaces;

public interface ISupplierService
{
    Task<Result<List<SupplierDto>>> GetAllAsync();

    Task<Result<List<SupplierDto>>> GetActiveAsync();

    Task<Result<SupplierDto>> GetByIdAsync(int id);

    Task<Result<SupplierDto>> CreateAsync(SupplierDto dto);

    Task<Result<SupplierDto>> UpdateAsync(SupplierDto dto);

    Task<Result> DeleteAsync(int id);
}
