
using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface ISaleReturnRepository
{
    Task<SaleReturn?> GetByIdAsync(int id);

    Task<List<SaleReturn>> GetAllAsync();

    Task<List<SaleReturn>> GetBySaleIdAsync(int saleId);

    Task<Sale?> GetSaleWithItemsAsync(int saleId);

    Task AddAsync(SaleReturn saleReturn);
}
