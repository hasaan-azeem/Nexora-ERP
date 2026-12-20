
using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class CustomerTransactionRepository : ICustomerTransactionRepository
{
    private readonly NexoraDbContext _context;

    public CustomerTransactionRepository(NexoraDbContext context)
    {
        _context = context;
    }

    public async Task<List<CustomerTransaction>> GetByCustomerIdAsync(
        int customerId)
    {
        return await _context.CustomerTransactions
            .AsNoTracking()
            .Include(t => t.Customer)
            .Where(t => t.CustomerId == customerId)
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task<List<CustomerTransaction>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        return await _context.CustomerTransactions
            .AsNoTracking()
            .Include(t => t.Customer)
            .Where(t => t.TransactionDate >= fromDate &&
                        t.TransactionDate < toDate)
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task AddAsync(CustomerTransaction transaction)
    {
        await _context.CustomerTransactions.AddAsync(transaction);
    }

    public async Task AddRangeAsync(
        List<CustomerTransaction> transactions)
    {
        await _context.CustomerTransactions.AddRangeAsync(transactions);
    }
}
