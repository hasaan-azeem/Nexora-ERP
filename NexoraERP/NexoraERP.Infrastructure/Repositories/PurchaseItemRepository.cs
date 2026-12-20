using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class PurchaseItemRepository : IPurchaseItemRepository
{
    private readonly NexoraDbContext _context;

    public PurchaseItemRepository(NexoraDbContext context)
    {
        _context = context;
    }

    public async Task<List<PurchaseItem>> GetByPurchaseIdAsync(int purchaseId)
    {
        return await _context.PurchaseItems
            .Include(i => i.Product)
            .Where(i => i.PurchaseId == purchaseId)
            .ToListAsync();
    }

    public async Task AddAsync(PurchaseItem purchaseItem)
    {
        await _context.PurchaseItems.AddAsync(purchaseItem);
    }

    public async Task AddRangeAsync(List<PurchaseItem> purchaseItems)
    {
        await _context.PurchaseItems.AddRangeAsync(purchaseItems);
    }

    public async Task DeleteAsync(PurchaseItem purchaseItem)
    {
        _context.PurchaseItems.Remove(purchaseItem);
        await Task.CompletedTask;
    }
}