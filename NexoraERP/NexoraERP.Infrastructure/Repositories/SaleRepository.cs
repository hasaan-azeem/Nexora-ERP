using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class SaleRepository : ISaleRepository
{
    private readonly NexoraDbContext _context;

    public SaleRepository(NexoraDbContext context)
    {
        _context = context;
    }

    public async Task<Sale?> GetByIdAsync(int id)
    {
        return await _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.Items)
                .ThenInclude(i => i.Product)
            .Include(s => s.Payments)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Sale?> GetByInvoiceNumberAsync(string invoiceNumber)
    {
        return await _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.Items)
                .ThenInclude(i => i.Product)
            .Include(s => s.Payments)
            .FirstOrDefaultAsync(s => s.InvoiceNumber == invoiceNumber);
    }

    public async Task<List<Sale>> GetAllAsync()
    {
        return await _context.Sales
            .Include(s => s.Customer)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task<List<Sale>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        return await _context.Sales
            .Include(s => s.Customer)
            .Where(s => s.SaleDate >= fromDate &&
                        s.SaleDate <= toDate)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task AddAsync(Sale sale)
    {
        await _context.Sales.AddAsync(sale);
    }

    public async Task UpdateAsync(Sale sale)
    {
        _context.Sales.Update(sale);
        await Task.CompletedTask;
    }

    public async Task<bool> ExistsByInvoiceNumberAsync(
        string invoiceNumber)
    {
        return await _context.Sales
            .AnyAsync(s => s.InvoiceNumber == invoiceNumber);
    }
}