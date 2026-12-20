using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly NexoraDbContext _context;

    public SupplierRepository(NexoraDbContext context)
    {
        _context = context;
    }

    public async Task<Supplier?> GetByIdAsync(int id)
    {
        return await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<List<Supplier>> GetAllAsync()
    {
        return await _context.Suppliers
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<List<Supplier>> GetActiveAsync()
    {
        return await _context.Suppliers
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task AddAsync(Supplier supplier)
    {
        await _context.Suppliers.AddAsync(supplier);
    }

    public async Task UpdateAsync(Supplier supplier)
    {
        _context.Suppliers.Update(supplier);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Supplier supplier)
    {
        _context.Suppliers.Remove(supplier);
        await Task.CompletedTask;
    }

    public async Task<bool> ExistsByCodeAsync(string supplierCode)
    {
        return await _context.Suppliers
            .AnyAsync(s => s.SupplierCode == supplierCode);
    }

    public async Task<List<SupplierTransaction>> GetTransactionsAsync(
        int supplierId)
    {
        return await _context.SupplierTransactions
            .Where(t => t.SupplierId == supplierId)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
    }
}