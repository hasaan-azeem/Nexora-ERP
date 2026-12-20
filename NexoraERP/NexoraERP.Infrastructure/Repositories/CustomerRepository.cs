
using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly NexoraDbContext _context;

    public CustomerRepository(NexoraDbContext context)
    {
        _context = context;
    }

    // Tracking enabled for updates.
    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    // Read-only lookup.
    public async Task<Customer?> GetByCodeAsync(string customerCode)
    {
        return await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CustomerCode == customerCode);
    }

    // Read-only query.
    public async Task<List<Customer>> GetAllAsync()
    {
        return await _context.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    // Read-only query.
    public async Task<List<Customer>> GetActiveAsync()
    {
        return await _context.Customers
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task AddAsync(Customer customer)
    {
        await _context.Customers.AddAsync(customer);
    }

    public Task UpdateAsync(Customer customer)
    {
        _context.Customers.Update(customer);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Customer customer)
    {
        _context.Customers.Remove(customer);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsByCodeAsync(string customerCode)
    {
        return await _context.Customers
            .AsNoTracking()
            .AnyAsync(c => c.CustomerCode == customerCode);
    }

    // Read-only transaction history.
    public async Task<List<CustomerTransaction>> GetTransactionsAsync(
        int customerId)
    {
        return await _context.CustomerTransactions
            .AsNoTracking()
            .Where(t => t.CustomerId == customerId)
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }
}
