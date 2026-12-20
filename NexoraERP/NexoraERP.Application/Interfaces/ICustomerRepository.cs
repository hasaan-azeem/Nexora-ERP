using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id);

    Task<List<Customer>> GetAllAsync();

    Task<List<Customer>> GetActiveAsync();

    Task AddAsync(Customer customer);

    Task UpdateAsync(Customer customer);

    Task DeleteAsync(Customer customer);

    Task<bool> ExistsByCodeAsync(string customerCode);

    Task<Customer?> GetByCodeAsync(string customerCode);
    Task<List<CustomerTransaction>> GetTransactionsAsync(int customerId);
}