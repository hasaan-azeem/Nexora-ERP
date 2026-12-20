
using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class InventoryTransactionRepository : IInventoryTransactionRepository
{
    private readonly NexoraDbContext _context;

    public InventoryTransactionRepository(NexoraDbContext context)
    {
        _context = context;
    }

    public async Task<List<InventoryTransaction>> GetByProductIdAsync(
        int productId)
    {
        return await _context.InventoryTransactions
            .AsNoTracking()
            .Include(t => t.Product)
            .Where(t => t.ProductId == productId)
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task<List<InventoryTransaction>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        return await _context.InventoryTransactions
            .AsNoTracking()
            .Include(t => t.Product)
            .Where(t => t.TransactionDate >= fromDate &&
                        t.TransactionDate <= toDate)
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task AddAsync(InventoryTransaction transaction)
    {
        await _context.InventoryTransactions.AddAsync(transaction);
    }

    public async Task AddRangeAsync(
        List<InventoryTransaction> transactions)
    {
        await _context.InventoryTransactions.AddRangeAsync(transactions);
    }
}
