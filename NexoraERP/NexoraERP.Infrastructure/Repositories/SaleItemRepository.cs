using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class SaleItemRepository : ISaleItemRepository
{
    private readonly NexoraDbContext _context;

    public SaleItemRepository(NexoraDbContext context)
    {
        _context = context;
    }

    public async Task<List<SaleItem>> GetBySaleIdAsync(int saleId)
    {
        return await _context.SaleItems
            .Include(i => i.Product)
            .Where(i => i.SaleId == saleId)
            .ToListAsync();
    }

    public async Task AddAsync(SaleItem saleItem)
    {
        await _context.SaleItems.AddAsync(saleItem);
    }

    public async Task AddRangeAsync(List<SaleItem> saleItems)
    {
        await _context.SaleItems.AddRangeAsync(saleItems);
    }

    public async Task DeleteAsync(SaleItem saleItem)
    {
        _context.SaleItems.Remove(saleItem);
        await Task.CompletedTask;
    }
}