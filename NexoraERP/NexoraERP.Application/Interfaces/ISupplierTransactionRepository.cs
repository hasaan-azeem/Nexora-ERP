using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface ISupplierTransactionRepository
{
    Task<List<SupplierTransaction>> GetBySupplierIdAsync(int supplierId);

    Task<List<SupplierTransaction>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate);

    Task AddAsync(SupplierTransaction transaction);

    Task AddRangeAsync(List<SupplierTransaction> transactions);
}