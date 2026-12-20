
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;

namespace NexoraERP.Application.Interfaces;

public interface IPurchaseService
{
    Task<Result<List<PurchaseDto>>> GetAllAsync();

    Task<Result<PurchaseDto>> GetByIdAsync(int id);

    Task<Result<PurchaseDto>> GetByPurchaseNumberAsync(string purchaseNumber);

    Task<Result<List<PurchaseDto>>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate);

    Task<Result<PurchaseDto>> CreateAsync(CreatePurchaseDto dto);
}
