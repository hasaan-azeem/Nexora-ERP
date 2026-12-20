using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface ISaleRepository
{
    Task<Sale?> GetByIdAsync(int id);

    Task<Sale?> GetByInvoiceNumberAsync(string invoiceNumber);

    Task<List<Sale>> GetAllAsync();

    Task<List<Sale>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate);

    Task AddAsync(Sale sale);

    Task UpdateAsync(Sale sale);

    Task<bool> ExistsByInvoiceNumberAsync(string invoiceNumber);
}