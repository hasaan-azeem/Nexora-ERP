using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs.SaleReturns;

namespace NexoraERP.Application.Interfaces;

public interface ISaleReturnService
{
    Task<Result<List<SaleReturnDto>>> GetAllAsync();

    Task<Result<SaleReturnDto>> GetByIdAsync(int id);

    Task<Result<List<SaleReturnDto>>> GetBySaleIdAsync(int saleId);

    Task<Result<SaleReturnDto>> CreateAsync(CreateSaleReturnDto dto);
}