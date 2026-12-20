
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Services;

public class ProductService : IProductService
{
    private const int MaxSkuLength = 50;
    private const int MaxBarcodeLength = 100;
    private const int MaxNameLength = 200;
    private const int MaxDescriptionLength = 500;
    private const int MaxReferenceLength = 100;
    private const int MaxNotesLength = 300;

    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IBrandRepository _brandRepository;
    private readonly IUnitRepository _unitRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IInventoryTransactionRepository _inventoryTransactionRepository;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IBrandRepository brandRepository,
        IUnitRepository unitRepository,
        IUnitOfWork unitOfWork,
        IInventoryTransactionRepository inventoryTransactionRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _brandRepository = brandRepository;
        _unitRepository = unitRepository;
        _unitOfWork = unitOfWork;
        _inventoryTransactionRepository = inventoryTransactionRepository;
    }

    public async Task<Result<List<ProductDto>>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();

        return Result<List<ProductDto>>.Ok(
            products.Select(MapToDto).ToList());
    }

    public async Task<Result<List<ProductDto>>> GetActiveAsync()
    {
        var products = await _productRepository.GetActiveAsync();

        return Result<List<ProductDto>>.Ok(
            products.Select(MapToDto).ToList());
    }

    public async Task<Result<ProductDto>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return Result<ProductDto>.Fail("Invalid product ID.");

        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return Result<ProductDto>.Fail("Product not found.");

        return Result<ProductDto>.Ok(MapToDto(product));
    }

    public async Task<Result<ProductDto>> GetByBarcodeAsync(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return Result<ProductDto>.Fail("Barcode is required.");

        var product = await _productRepository.GetByBarcodeAsync(barcode.Trim());

        if (product == null)
            return Result<ProductDto>.Fail(
                "Product with the specified barcode was not found.");

        return Result<ProductDto>.Ok(MapToDto(product));
    }

    public async Task<Result<ProductDto>> GetBySkuAsync(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return Result<ProductDto>.Fail("SKU is required.");

        var product = await _productRepository.GetBySkuAsync(sku.Trim());

        if (product == null)
            return Result<ProductDto>.Fail(
                "Product with the specified SKU was not found.");

        return Result<ProductDto>.Ok(MapToDto(product));
    }

    public async Task<Result<ProductDto>> CreateAsync(CreateProductDto dto)
    {
        if (dto == null)
            return Result<ProductDto>.Fail("Product data is required.");

        if (string.IsNullOrWhiteSpace(dto.SKU))
            return Result<ProductDto>.Fail("SKU is required.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result<ProductDto>.Fail("Product name is required.");

        var sku = dto.SKU.Trim();

        var barcode = string.IsNullOrWhiteSpace(dto.Barcode)
            ? null
            : dto.Barcode.Trim();

        var name = dto.Name.Trim();

        if (sku.Length > MaxSkuLength)
            return Result<ProductDto>.Fail(
                $"SKU cannot exceed {MaxSkuLength} characters.");

        if (barcode?.Length > MaxBarcodeLength)
            return Result<ProductDto>.Fail(
                $"Barcode cannot exceed {MaxBarcodeLength} characters.");

        if (name.Length > MaxNameLength)
            return Result<ProductDto>.Fail(
                $"Product name cannot exceed {MaxNameLength} characters.");

        if (dto.Description?.Length > MaxDescriptionLength)
            return Result<ProductDto>.Fail(
                $"Description cannot exceed {MaxDescriptionLength} characters.");

        if (dto.CategoryId <= 0 || dto.BrandId <= 0 || dto.UnitId <= 0)
            return Result<ProductDto>.Fail(
                "Valid category, brand and unit are required.");

        if (dto.PurchasePrice < 0 ||
            dto.SellingPrice < 0 ||
            dto.TaxRate < 0 ||
            dto.TaxRate > 100 ||
            dto.MinimumStockLevel < 0)
        {
            return Result<ProductDto>.Fail(
                "Invalid product numeric values. Tax rate must be between 0 and 100, and other values cannot be negative.");
        }

        if (await _productRepository.ExistsBySkuAsync(sku))
            return Result<ProductDto>.Fail(
                "A product with this SKU already exists.");

        if (barcode != null &&
            await _productRepository.ExistsByBarcodeAsync(barcode))
        {
            return Result<ProductDto>.Fail(
                "A product with this barcode already exists.");
        }

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

        if (category == null)
            return Result<ProductDto>.Fail("Selected category does not exist.");

        var brand = await _brandRepository.GetByIdAsync(dto.BrandId);

        if (brand == null)
            return Result<ProductDto>.Fail("Selected brand does not exist.");

        var unit = await _unitRepository.GetByIdAsync(dto.UnitId);

        if (unit == null)
            return Result<ProductDto>.Fail("Selected unit does not exist.");

        var product = new Product
        {
            SKU = sku,
            Barcode = barcode,
            Name = name,
            CategoryId = dto.CategoryId,
            BrandId = dto.BrandId,
            UnitId = dto.UnitId,
            Description = string.IsNullOrWhiteSpace(dto.Description)
                ? null
                : dto.Description.Trim(),
            PurchasePrice = dto.PurchasePrice,
            SellingPrice = dto.SellingPrice,
            TaxRate = dto.TaxRate,
            MinimumStockLevel = dto.MinimumStockLevel,
            CurrentStock = 0,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        var createdProduct = await _productRepository.GetByIdAsync(product.Id);

        if (createdProduct == null)
            return Result<ProductDto>.Fail(
                "Product was created but could not be retrieved.");

        return Result<ProductDto>.Ok(
            MapToDto(createdProduct),
            "Product created successfully.");
    }

    public async Task<Result<ProductDto>> UpdateAsync(UpdateProductDto dto)
    {
        if (dto == null)
            return Result<ProductDto>.Fail("Product data is required.");

        if (dto.Id <= 0)
            return Result<ProductDto>.Fail("Valid product ID is required.");

        var product = await _productRepository.GetByIdAsync(dto.Id);

        if (product == null)
            return Result<ProductDto>.Fail("Product not found.");

        if (string.IsNullOrWhiteSpace(dto.SKU))
            return Result<ProductDto>.Fail("SKU is required.");

        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result<ProductDto>.Fail("Product name is required.");

        var sku = dto.SKU.Trim();

        var barcode = string.IsNullOrWhiteSpace(dto.Barcode)
            ? null
            : dto.Barcode.Trim();

        var name = dto.Name.Trim();

        if (sku.Length > MaxSkuLength)
            return Result<ProductDto>.Fail(
                $"SKU cannot exceed {MaxSkuLength} characters.");

        if (barcode?.Length > MaxBarcodeLength)
            return Result<ProductDto>.Fail(
                $"Barcode cannot exceed {MaxBarcodeLength} characters.");

        if (name.Length > MaxNameLength)
            return Result<ProductDto>.Fail(
                $"Product name cannot exceed {MaxNameLength} characters.");

        if (dto.Description?.Length > MaxDescriptionLength)
            return Result<ProductDto>.Fail(
                $"Description cannot exceed {MaxDescriptionLength} characters.");

        if (dto.CategoryId <= 0 || dto.BrandId <= 0 || dto.UnitId <= 0)
            return Result<ProductDto>.Fail(
                "Valid category, brand and unit are required.");

        if (dto.PurchasePrice < 0 ||
            dto.SellingPrice < 0 ||
            dto.TaxRate < 0 ||
            dto.TaxRate > 100 ||
            dto.MinimumStockLevel < 0)
        {
            return Result<ProductDto>.Fail(
                "Invalid product numeric values. Tax rate must be between 0 and 100, and other values cannot be negative.");
        }

        var existingSku = await _productRepository.GetBySkuAsync(sku);

        if (existingSku != null && existingSku.Id != dto.Id)
            return Result<ProductDto>.Fail(
                "A product with this SKU already exists.");

        if (barcode != null)
        {
            var existingBarcode =
                await _productRepository.GetByBarcodeAsync(barcode);

            if (existingBarcode != null && existingBarcode.Id != dto.Id)
                return Result<ProductDto>.Fail(
                    "A product with this barcode already exists.");
        }

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

        if (category == null)
            return Result<ProductDto>.Fail("Selected category does not exist.");

        var brand = await _brandRepository.GetByIdAsync(dto.BrandId);

        if (brand == null)
            return Result<ProductDto>.Fail("Selected brand does not exist.");

        var unit = await _unitRepository.GetByIdAsync(dto.UnitId);

        if (unit == null)
            return Result<ProductDto>.Fail("Selected unit does not exist.");

        product.SKU = sku;
        product.Barcode = barcode;
        product.Name = name;
        product.CategoryId = dto.CategoryId;
        product.BrandId = dto.BrandId;
        product.UnitId = dto.UnitId;
        product.Description = string.IsNullOrWhiteSpace(dto.Description)
            ? null
            : dto.Description.Trim();
        product.PurchasePrice = dto.PurchasePrice;
        product.SellingPrice = dto.SellingPrice;
        product.TaxRate = dto.TaxRate;
        product.MinimumStockLevel = dto.MinimumStockLevel;
        product.IsActive = dto.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _productRepository.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (ConcurrencyException)
        {
            return Result<ProductDto>.Fail(
                "This product was modified by another operation. Please reload it and try again.");
        }

        var updatedProduct = await _productRepository.GetByIdAsync(product.Id);

        if (updatedProduct == null)
            return Result<ProductDto>.Fail(
                "Product was updated but could not be retrieved.");

        return Result<ProductDto>.Ok(
            MapToDto(updatedProduct),
            "Product updated successfully.");
    }

    public async Task<Result> DeleteAsync(int id)
    {
        if (id <= 0)
            return Result.Fail("Invalid product ID.");

        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return Result.Fail("Product not found.");

        if (!product.IsActive)
            return Result.Fail("Product is already inactive.");

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _productRepository.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (ConcurrencyException)
        {
            return Result.Fail(
                "This product was modified by another operation. Please reload it and try again.");
        }

        return Result.Ok("Product deactivated successfully.");
    }

    public async Task<Result<ProductDto>> StockInAsync(
        int productId,
        decimal quantity,
        string? referenceNumber,
        string? notes)
    {
        if (quantity <= 0)
            return Result<ProductDto>.Fail(
                "Quantity must be greater than zero.");

        var validation = ValidateStockText(referenceNumber, notes);

        if (validation != null)
            return Result<ProductDto>.Fail(validation);

        return await ChangeStockAsync(
            productId, quantity, true, "Stock In", referenceNumber, notes);
    }

    public async Task<Result<ProductDto>> StockOutAsync(
        int productId,
        decimal quantity,
        string? referenceNumber,
        string? notes)
    {
        if (quantity <= 0)
            return Result<ProductDto>.Fail(
                "Quantity must be greater than zero.");

        var validation = ValidateStockText(referenceNumber, notes);

        if (validation != null)
            return Result<ProductDto>.Fail(validation);

        return await ChangeStockAsync(
            productId, quantity, false, "Stock Out", referenceNumber, notes);
    }

    public async Task<Result<ProductDto>> AdjustStockAsync(
        int productId,
        decimal actualStock,
        string? notes)
    {
        if (productId <= 0)
            return Result<ProductDto>.Fail("Invalid product ID.");

        if (actualStock < 0)
            return Result<ProductDto>.Fail(
                "Actual stock cannot be negative.");

        var validation = ValidateStockText(null, notes);

        if (validation != null)
            return Result<ProductDto>.Fail(validation);

        var product = await _productRepository.GetByIdAsync(productId);

        if (product == null)
            return Result<ProductDto>.Fail("Product not found.");

        if (!product.IsActive)
            return Result<ProductDto>.Fail(
                "Cannot adjust stock for an inactive product.");

        if (product.CurrentStock == actualStock)
            return Result<ProductDto>.Fail(
                "Stock is already equal to the actual quantity.");

        var quantity = Math.Abs(actualStock - product.CurrentStock);

        return await SaveStockChangeAsync(
            product, actualStock, quantity,
            "Stock Adjustment", null, notes);
    }

    private async Task<Result<ProductDto>> ChangeStockAsync(
        int productId,
        decimal quantity,
        bool isStockIn,
        string transactionType,
        string? referenceNumber,
        string? notes)
    {
        if (productId <= 0)
            return Result<ProductDto>.Fail("Invalid product ID.");

        var product = await _productRepository.GetByIdAsync(productId);

        if (product == null)
            return Result<ProductDto>.Fail("Product not found.");

        if (!product.IsActive)
            return Result<ProductDto>.Fail(
                "Cannot change stock for an inactive product.");

        if (!isStockIn && product.CurrentStock < quantity)
            return Result<ProductDto>.Fail("Insufficient stock.");

        var newStock = isStockIn
            ? product.CurrentStock + quantity
            : product.CurrentStock - quantity;

        return await SaveStockChangeAsync(
            product, newStock, quantity,
            transactionType, referenceNumber, notes);
    }

    private async Task<Result<ProductDto>> SaveStockChangeAsync(
        Product product,
        decimal newStock,
        decimal quantity,
        string transactionType,
        string? referenceNumber,
        string? notes)
    {
        var stockBefore = product.CurrentStock;
        var transactionStarted = false;

        try
        {
            await _unitOfWork.BeginTransactionAsync();
            transactionStarted = true;

            product.CurrentStock = newStock;
            product.UpdatedAt = DateTime.UtcNow;

            var transaction = new InventoryTransaction
            {
                ProductId = product.Id,
                TransactionDate = DateTime.UtcNow,
                TransactionType = transactionType,
                Quantity = quantity,
                StockBefore = stockBefore,
                StockAfter = newStock,
                ReferenceNumber = string.IsNullOrWhiteSpace(referenceNumber)
                    ? null
                    : referenceNumber.Trim(),
                Notes = string.IsNullOrWhiteSpace(notes)
                    ? null
                    : notes.Trim()
            };

            await _productRepository.UpdateAsync(product);
            await _inventoryTransactionRepository.AddAsync(transaction);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return Result<ProductDto>.Ok(
                MapToDto(product),
                $"{transactionType} completed successfully.");
        }
        catch (ConcurrencyException)
        {
            if (transactionStarted)
            {
                try
                {
                    await _unitOfWork.RollbackTransactionAsync();
                }
                catch
                {
                    // Preserve the original operation failure.
                }
            }

            return Result<ProductDto>.Fail(
                "Stock was modified by another operation. Please refresh the product and try again.");
        }
        catch
        {
            if (transactionStarted)
            {
                try
                {
                    await _unitOfWork.RollbackTransactionAsync();
                }
                catch
                {
                    // Preserve the original operation failure.
                }
            }

            return Result<ProductDto>.Fail(
                "Stock operation failed. Please check the database connection and try again.");
        }
    }

    private static string? ValidateStockText(
        string? referenceNumber,
        string? notes)
    {
        if (referenceNumber?.Trim().Length > MaxReferenceLength)
            return $"Reference number cannot exceed {MaxReferenceLength} characters.";

        if (notes?.Trim().Length > MaxNotesLength)
            return $"Notes cannot exceed {MaxNotesLength} characters.";

        return null;
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            SKU = product.SKU,
            Barcode = product.Barcode,
            Name = product.Name,

            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name ?? string.Empty,

            BrandId = product.BrandId,
            BrandName = product.Brand?.Name ?? string.Empty,

            UnitId = product.UnitId,
            UnitName = product.Unit?.Name ?? string.Empty,
            UnitSymbol = product.Unit?.Symbol ?? string.Empty,

            Description = product.Description,

            PurchasePrice = product.PurchasePrice,
            SellingPrice = product.SellingPrice,
            TaxRate = product.TaxRate,

            MinimumStockLevel = product.MinimumStockLevel,
            CurrentStock = product.CurrentStock,

            IsActive = product.IsActive,

            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
