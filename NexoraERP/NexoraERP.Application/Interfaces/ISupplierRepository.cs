using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface ISupplierRepository
{
    Task<Supplier?> GetByIdAsync(int id);

    Task<List<Supplier>> GetAllAsync();

    Task<List<Supplier>> GetActiveAsync();

    Task AddAsync(Supplier supplier);

    Task UpdateAsync(Supplier supplier);

    Task DeleteAsync(Supplier supplier);

    Task<bool> ExistsByCodeAsync(string supplierCode);

    Task<List<SupplierTransaction>> GetTransactionsAsync(int supplierId);
}