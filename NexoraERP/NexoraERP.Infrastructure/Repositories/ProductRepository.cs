
using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly NexoraDbContext _context;

    public ProductRepository(NexoraDbContext context)
    {
        _context = context;
    }

    // Get product by ID, tracking enabled for updates.
    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Unit)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    // Get product by barcode, read-only.
    public async Task<Product?> GetByBarcodeAsync(string barcode)
    {
        return await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Unit)
            .FirstOrDefaultAsync(p => p.Barcode == barcode);
    }

    // Get product by SKU, read-only.
    public async Task<Product?> GetBySkuAsync(string sku)
    {
        return await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Unit)
            .FirstOrDefaultAsync(p => p.SKU == sku);
    }

    // Get all products.
    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Unit)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    // Get active products only.
    public async Task<List<Product>> GetActiveAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Unit)
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    // Add product.
    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    // Update product.
    public Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        return Task.CompletedTask;
    }

    // Delete product.
    public Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        return Task.CompletedTask;
    }

    // Check whether barcode already exists.
    public async Task<bool> ExistsByBarcodeAsync(string barcode)
    {
        return await _context.Products
            .AsNoTracking()
            .AnyAsync(p => p.Barcode == barcode);
    }

    // Check whether SKU already exists.
    public async Task<bool> ExistsBySkuAsync(string sku)
    {
        return await _context.Products
            .AsNoTracking()
            .AnyAsync(p => p.SKU == sku);
    }
}
