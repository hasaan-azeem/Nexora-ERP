using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class PurchaseRepository : IPurchaseRepository
{
    private readonly NexoraDbContext _context;

    public PurchaseRepository(NexoraDbContext context)
    {
        _context = context;
    }

    public async Task<Purchase?> GetByIdAsync(int id)
    {
        return await _context.Purchases
            .Include(p => p.Supplier)
            .Include(p => p.Items)
                .ThenInclude(i => i.Product)
            .Include(p => p.Payments)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Purchase?> GetByPurchaseNumberAsync(
        string purchaseNumber)
    {
        return await _context.Purchases
            .Include(p => p.Supplier)
            .Include(p => p.Items)
                .ThenInclude(i => i.Product)
            .Include(p => p.Payments)
            .FirstOrDefaultAsync(
                p => p.PurchaseNumber == purchaseNumber);
    }

    public async Task<List<Purchase>> GetAllAsync()
    {
        return await _context.Purchases
            .Include(p => p.Supplier)
            .OrderByDescending(p => p.PurchaseDate)
            .ToListAsync();
    }

    public async Task<List<Purchase>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        return await _context.Purchases
            .Include(p => p.Supplier)
            .Where(p => p.PurchaseDate >= fromDate &&
                        p.PurchaseDate <= toDate)
            .OrderByDescending(p => p.PurchaseDate)
            .ToListAsync();
    }

    public async Task AddAsync(Purchase purchase)
    {
        await _context.Purchases.AddAsync(purchase);
    }

    public async Task UpdateAsync(Purchase purchase)
    {
        _context.Purchases.Update(purchase);
        await Task.CompletedTask;
    }

    public async Task<bool> ExistsByPurchaseNumberAsync(
        string purchaseNumber)
    {
        return await _context.Purchases
            .AnyAsync(p => p.PurchaseNumber == purchaseNumber);
    }
}