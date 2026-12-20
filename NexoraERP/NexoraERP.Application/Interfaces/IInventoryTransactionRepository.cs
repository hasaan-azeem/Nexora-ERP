using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface IInventoryTransactionRepository
{
    Task<List<InventoryTransaction>> GetByProductIdAsync(int productId);

    Task<List<InventoryTransaction>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate);

    Task AddAsync(InventoryTransaction transaction);

    Task AddRangeAsync(List<InventoryTransaction> transactions);
}