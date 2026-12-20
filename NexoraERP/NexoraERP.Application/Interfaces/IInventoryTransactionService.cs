
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;

namespace NexoraERP.Application.Interfaces;

public interface IInventoryTransactionService
{
    Task<Result<List<InventoryTransactionDto>>> GetByProductIdAsync(
        int productId);

    Task<Result<List<InventoryTransactionDto>>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate);
}
