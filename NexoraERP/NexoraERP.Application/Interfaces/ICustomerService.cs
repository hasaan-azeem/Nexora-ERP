
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;

namespace NexoraERP.Application.Interfaces;

public interface ICustomerService
{
    Task<Result<List<CustomerDto>>> GetAllAsync();

    Task<Result<List<CustomerDto>>> GetActiveAsync();

    Task<Result<CustomerDto>> GetByIdAsync(int id);

    Task<Result<CustomerDto>> CreateAsync(CustomerDto dto);

    Task<Result<CustomerDto>> UpdateAsync(CustomerDto dto);

    Task<Result> DeleteAsync(int id);
}
