
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;

namespace NexoraERP.Application.Interfaces;

public interface IProductService
{
    Task<Result<List<ProductDto>>> GetAllAsync();

    Task<Result<List<ProductDto>>> GetActiveAsync();

    Task<Result<ProductDto>> GetByIdAsync(int id);

    Task<Result<ProductDto>> GetByBarcodeAsync(string barcode);

    Task<Result<ProductDto>> GetBySkuAsync(string sku);

    Task<Result<ProductDto>> CreateAsync(CreateProductDto dto);

    Task<Result<ProductDto>> UpdateAsync(UpdateProductDto dto);

    Task<Result> DeleteAsync(int id);

    // Inventory Management
    Task<Result<ProductDto>> StockInAsync(
        int productId,
        decimal quantity,
        string? referenceNumber,
        string? notes);

    Task<Result<ProductDto>> StockOutAsync(
        int productId,
        decimal quantity,
        string? referenceNumber,
        string? notes);

    Task<Result<ProductDto>> AdjustStockAsync(
        int productId,
        decimal actualStock,
        string? notes);
}
