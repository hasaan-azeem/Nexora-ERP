using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface IPurchaseRepository
{
    Task<Purchase?> GetByIdAsync(int id);

    Task<Purchase?> GetByPurchaseNumberAsync(string purchaseNumber);

    Task<List<Purchase>> GetAllAsync();

    Task<List<Purchase>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate);

    Task AddAsync(Purchase purchase);

    Task UpdateAsync(Purchase purchase);

    Task<bool> ExistsByPurchaseNumberAsync(string purchaseNumber);
}