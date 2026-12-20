
using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class SaleReturnRepository : ISaleReturnRepository
{
    private readonly NexoraDbContext _context;

    public SaleReturnRepository(NexoraDbContext context)
    {
        _context = context;
    }

    public async Task<SaleReturn?> GetByIdAsync(int id)
    {
        return await _context.SaleReturns
            .AsNoTracking()
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<SaleReturn>> GetAllAsync()
    {
        return await _context.SaleReturns
            .AsNoTracking()
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.ReturnDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync();
    }

    public async Task<List<SaleReturn>> GetBySaleIdAsync(int saleId)
    {
        return await _context.SaleReturns
            .AsNoTracking()
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .Where(x => x.SaleId == saleId)
            .OrderByDescending(x => x.ReturnDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync();
    }

    public async Task<Sale?> GetSaleWithItemsAsync(int saleId)
    {
        // Keep tracking enabled because the service updates
        // the original sale's outstanding balance and payment status.
        return await _context.Sales
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == saleId);
    }

    public async Task AddAsync(SaleReturn saleReturn)
    {
        await _context.SaleReturns.AddAsync(saleReturn);
    }
}
