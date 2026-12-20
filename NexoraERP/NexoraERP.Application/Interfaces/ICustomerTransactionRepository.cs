using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface ICustomerTransactionRepository
{
    Task<List<CustomerTransaction>> GetByCustomerIdAsync(int customerId);

    Task<List<CustomerTransaction>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate);

    Task AddAsync(CustomerTransaction transaction);

    Task AddRangeAsync(List<CustomerTransaction> transactions);
}