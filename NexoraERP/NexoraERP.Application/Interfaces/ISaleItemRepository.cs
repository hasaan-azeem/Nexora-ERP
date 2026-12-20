using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface ISaleItemRepository
{
    Task<List<SaleItem>> GetBySaleIdAsync(int saleId);

    Task AddAsync(SaleItem saleItem);

    Task AddRangeAsync(List<SaleItem> saleItems);

    Task DeleteAsync(SaleItem saleItem);
}