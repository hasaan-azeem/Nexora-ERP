using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);

    Task<Product?> GetByBarcodeAsync(string barcode);

    Task<Product?> GetBySkuAsync(string sku);

    Task<List<Product>> GetAllAsync();

    Task<List<Product>> GetActiveAsync();

    Task AddAsync(Product product);

    Task UpdateAsync(Product product);

    Task DeleteAsync(Product product);

    Task<bool> ExistsByBarcodeAsync(string barcode);

    Task<bool> ExistsBySkuAsync(string sku);
}