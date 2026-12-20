using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface IPurchaseItemRepository
{
    Task<List<PurchaseItem>> GetByPurchaseIdAsync(int purchaseId);

    Task AddAsync(PurchaseItem purchaseItem);

    Task AddRangeAsync(List<PurchaseItem> purchaseItems);

    Task DeleteAsync(PurchaseItem purchaseItem);
}