using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class SupplierTransactionRepository : ISupplierTransactionRepository
{
    private readonly NexoraDbContext _context;

    public SupplierTransactionRepository(NexoraDbContext context)
    {
        _context = context;
    }

    public async Task<List<SupplierTransaction>> GetBySupplierIdAsync(
        int supplierId)
    {
        return await _context.SupplierTransactions
            .Include(t => t.Supplier)
            .Where(t => t.SupplierId == supplierId)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
    }

    public async Task<List<SupplierTransaction>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        return await _context.SupplierTransactions
            .Include(t => t.Supplier)
            .Where(t => t.TransactionDate >= fromDate &&
                        t.TransactionDate <= toDate)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
    }

    public async Task AddAsync(SupplierTransaction transaction)
    {
        await _context.SupplierTransactions.AddAsync(transaction);
    }

    public async Task AddRangeAsync(
        List<SupplierTransaction> transactions)
    {
        await _context.SupplierTransactions.AddRangeAsync(transactions);
    }
}