
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Services;

public class PurchaseService : IPurchaseService
{
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly IPurchaseItemRepository _purchaseItemRepository;
    private readonly IPurchasePaymentRepository _purchasePaymentRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IProductRepository _productRepository;
    private readonly IInventoryTransactionRepository _inventoryTransactionRepository;
    private readonly ISupplierTransactionRepository _supplierTransactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PurchaseService(
        IPurchaseRepository purchaseRepository,
        IPurchaseItemRepository purchaseItemRepository,
        IPurchasePaymentRepository purchasePaymentRepository,
        ISupplierRepository supplierRepository,
        IProductRepository productRepository,
        IInventoryTransactionRepository inventoryTransactionRepository,
        ISupplierTransactionRepository supplierTransactionRepository,
        IUnitOfWork unitOfWork)
    {
        _purchaseRepository = purchaseRepository;
        _purchaseItemRepository = purchaseItemRepository;
        _purchasePaymentRepository = purchasePaymentRepository;
        _supplierRepository = supplierRepository;
        _productRepository = productRepository;
        _inventoryTransactionRepository = inventoryTransactionRepository;
        _supplierTransactionRepository = supplierTransactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<PurchaseDto>>> GetAllAsync()
    {
        var purchases = await _purchaseRepository.GetAllAsync();

        return Result<List<PurchaseDto>>.Ok(
            purchases.Select(MapToDto).ToList());
    }

    public async Task<Result<PurchaseDto>> GetByIdAsync(int id)
    {
        if (id <= 0)
            return Result<PurchaseDto>.Fail("Invalid purchase ID.");

        var purchase = await _purchaseRepository.GetByIdAsync(id);

        if (purchase == null)
            return Result<PurchaseDto>.Fail("Purchase not found.");

        return Result<PurchaseDto>.Ok(MapToDto(purchase));
    }

    public async Task<Result<PurchaseDto>> GetByPurchaseNumberAsync(
        string purchaseNumber)
    {
        if (string.IsNullOrWhiteSpace(purchaseNumber))
            return Result<PurchaseDto>.Fail("Purchase number is required.");

        var purchase = await _purchaseRepository.GetByPurchaseNumberAsync(
            purchaseNumber.Trim());

        if (purchase == null)
            return Result<PurchaseDto>.Fail("Purchase not found.");

        return Result<PurchaseDto>.Ok(MapToDto(purchase));
    }

    public async Task<Result<List<PurchaseDto>>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        if (fromDate > toDate)
            return Result<List<PurchaseDto>>.Fail(
                "Start date cannot be later than end date.");

        var purchases = await _purchaseRepository.GetByDateRangeAsync(
            fromDate, toDate);

        return Result<List<PurchaseDto>>.Ok(
            purchases.Select(MapToDto).ToList());
    }

    public async Task<Result<PurchaseDto>> CreateAsync(CreatePurchaseDto dto)
    {
        if (dto == null)
            return Result<PurchaseDto>.Fail("Purchase data is required.");

        if (dto.SupplierId <= 0)
            return Result<PurchaseDto>.Fail("A valid supplier is required.");

        if (dto.Items == null || dto.Items.Count == 0)
            return Result<PurchaseDto>.Fail(
                "A purchase must contain at least one item.");

        if (dto.Payments == null)
            return Result<PurchaseDto>.Fail("Payment data is invalid.");

        if (dto.DiscountAmount < 0)
            return Result<PurchaseDto>.Fail(
                "Purchase discount cannot be negative.");

        if (dto.Notes?.Length > 500)
            return Result<PurchaseDto>.Fail(
                "Purchase notes cannot exceed 500 characters.");

        var supplier = await _supplierRepository.GetByIdAsync(dto.SupplierId);

        if (supplier == null)
            return Result<PurchaseDto>.Fail("Supplier not found.");

        if (!supplier.IsActive)
            return Result<PurchaseDto>.Fail("The selected supplier is inactive.");

        var products = new Dictionary<int, Product>();
        var quantities = new Dictionary<int, decimal>();
        var purchaseItems = new List<PurchaseItem>();

        decimal subTotal = 0;
        decimal itemDiscountTotal = 0;
        decimal taxTotal = 0;

        foreach (var itemDto in dto.Items)
        {
            if (itemDto == null)
                return Result<PurchaseDto>.Fail("Invalid purchase item.");

            if (itemDto.ProductId <= 0 || itemDto.Quantity <= 0)
                return Result<PurchaseDto>.Fail(
                    "Each item must have a valid product and positive quantity.");

            if (itemDto.DiscountAmount < 0)
                return Result<PurchaseDto>.Fail(
                    "Item discount cannot be negative.");

            if (itemDto.BatchNumber?.Length > 100)
                return Result<PurchaseDto>.Fail(
                    "Batch number cannot exceed 100 characters.");

            if (!products.TryGetValue(itemDto.ProductId, out var product))
            {
                product = await _productRepository.GetByIdAsync(
                    itemDto.ProductId);

                if (product == null)
                    return Result<PurchaseDto>.Fail(
                        $"Product ID {itemDto.ProductId} was not found.");

                if (!product.IsActive)
                    return Result<PurchaseDto>.Fail(
                        $"Product '{product.Name}' is inactive.");

                products.Add(product.Id, product);
                quantities.Add(product.Id, 0);
            }

            decimal unitCost = product.PurchasePrice;
            decimal grossAmount = Math.Round(
                itemDto.Quantity * unitCost, 2,
                MidpointRounding.AwayFromZero);

            if (itemDto.DiscountAmount > grossAmount)
                return Result<PurchaseDto>.Fail(
                    $"Item discount exceeds the amount for '{product.Name}'.");

            decimal lineTax = Math.Round(
                (grossAmount - itemDto.DiscountAmount) *
                product.TaxRate / 100m,
                2, MidpointRounding.AwayFromZero);

            decimal lineTotal = grossAmount -
                                itemDto.DiscountAmount + lineTax;

            purchaseItems.Add(new PurchaseItem
            {
                ProductId = product.Id,
                Quantity = itemDto.Quantity,
                UnitCost = unitCost,
                DiscountAmount = itemDto.DiscountAmount,
                TaxAmount = lineTax,
                TotalAmount = lineTotal,
                BatchNumber = itemDto.BatchNumber,
                ExpiryDate = itemDto.ExpiryDate
            });

            quantities[product.Id] += itemDto.Quantity;
            subTotal += grossAmount;
            itemDiscountTotal += itemDto.DiscountAmount;
            taxTotal += lineTax;
        }

        subTotal = Math.Round(
            subTotal, 2, MidpointRounding.AwayFromZero);
        itemDiscountTotal = Math.Round(
            itemDiscountTotal, 2, MidpointRounding.AwayFromZero);
        taxTotal = Math.Round(
            taxTotal, 2, MidpointRounding.AwayFromZero);

        if (dto.DiscountAmount > subTotal - itemDiscountTotal)
            return Result<PurchaseDto>.Fail(
                "Purchase discount exceeds the remaining subtotal.");

        decimal totalDiscount = itemDiscountTotal + dto.DiscountAmount;

        decimal totalAmount = Math.Round(
            subTotal - totalDiscount + taxTotal,
            2, MidpointRounding.AwayFromZero);

        if (totalAmount <= 0)
            return Result<PurchaseDto>.Fail(
                "Purchase total must be greater than zero.");

        var payments = new List<PurchasePayment>();
        decimal paidAmount = 0;

        foreach (var paymentDto in dto.Payments)
        {
            if (paymentDto == null)
                return Result<PurchaseDto>.Fail("Invalid payment.");

            if (string.IsNullOrWhiteSpace(paymentDto.PaymentMethod) ||
                paymentDto.PaymentMethod.Trim().Length > 30)
                return Result<PurchaseDto>.Fail(
                    "A valid payment method of at most 30 characters is required.");

            if (paymentDto.Amount <= 0)
                return Result<PurchaseDto>.Fail(
                    "Payment amount must be greater than zero.");

            if (paymentDto.ReferenceNumber?.Length > 100)
                return Result<PurchaseDto>.Fail(
                    "Payment reference cannot exceed 100 characters.");

            if (paymentDto.Notes?.Length > 300)
                return Result<PurchaseDto>.Fail(
                    "Payment notes cannot exceed 300 characters.");

            decimal amount = Math.Round(
                paymentDto.Amount, 2, MidpointRounding.AwayFromZero);

            payments.Add(new PurchasePayment
            {
                PaymentMethod = paymentDto.PaymentMethod.Trim(),
                Amount = amount,
                PaymentDate = paymentDto.PaymentDate == default
                    ? DateTime.UtcNow
                    : paymentDto.PaymentDate,
                ReferenceNumber = paymentDto.ReferenceNumber,
                Notes = paymentDto.Notes
            });

            paidAmount += amount;
        }

        paidAmount = Math.Round(
            paidAmount, 2, MidpointRounding.AwayFromZero);

        if (paidAmount > totalAmount)
            return Result<PurchaseDto>.Fail(
                "Total payments cannot exceed the purchase amount.");

        decimal dueAmount = Math.Round(
            totalAmount - paidAmount, 2,
            MidpointRounding.AwayFromZero);

        if (supplier.CurrentBalance + dueAmount > supplier.CreditLimit)
            return Result<PurchaseDto>.Fail(
                "Purchase exceeds the supplier's available credit limit.");

        string paymentStatus = dueAmount == 0
            ? "Paid"
            : paidAmount > 0
                ? "PartiallyPaid"
                : "Unpaid";

        DateTime now = DateTime.UtcNow;

        string purchaseNumber =
            $"PUR-{now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        if (await _purchaseRepository.ExistsByPurchaseNumberAsync(
                purchaseNumber))
            return Result<PurchaseDto>.Fail(
                "Could not generate a unique purchase number. Please retry.");

        var purchase = new Purchase
        {
            PurchaseNumber = purchaseNumber,
            SupplierId = supplier.Id,
            Supplier = supplier,
            PurchaseDate = dto.PurchaseDate == default
                ? now
                : dto.PurchaseDate,
            SubTotal = subTotal,
            DiscountAmount = totalDiscount,
            TaxAmount = taxTotal,
            TotalAmount = totalAmount,
            PaidAmount = paidAmount,
            DueAmount = dueAmount,
            PaymentStatus = paymentStatus,
            Status = "Received",
            Notes = string.IsNullOrWhiteSpace(dto.Notes)
                ? null
                : dto.Notes.Trim()
        };

        try
        {
            await _unitOfWork.BeginTransactionAsync();

            await _purchaseRepository.AddAsync(purchase);
            await _unitOfWork.SaveChangesAsync();

            foreach (var item in purchaseItems)
                item.PurchaseId = purchase.Id;

            foreach (var payment in payments)
                payment.PurchaseId = purchase.Id;

            await _purchaseItemRepository.AddRangeAsync(purchaseItems);

            if (payments.Count > 0)
                await _purchasePaymentRepository.AddRangeAsync(payments);

            var inventoryTransactions = new List<InventoryTransaction>();

            foreach (var entry in quantities)
            {
                var product = products[entry.Key];
                decimal stockBefore = product.CurrentStock;
                decimal stockAfter = stockBefore + entry.Value;

                product.CurrentStock = stockAfter;
                product.PurchasePrice = purchaseItems
                    .Where(i => i.ProductId == product.Id)
                    .Last().UnitCost;
                product.UpdatedAt = now;

                await _productRepository.UpdateAsync(product);

                inventoryTransactions.Add(new InventoryTransaction
                {
                    ProductId = product.Id,
                    TransactionDate = now,
                    TransactionType = "Purchase",
                    Quantity = entry.Value,
                    StockBefore = stockBefore,
                    StockAfter = stockAfter,
                    ReferenceNumber = purchaseNumber,
                    Notes = $"Stock received for purchase {purchaseNumber}."
                });
            }

            await _inventoryTransactionRepository.AddRangeAsync(
                inventoryTransactions);

            decimal balanceBefore = supplier.CurrentBalance;

            var supplierTransactions = new List<SupplierTransaction>
            {
                new SupplierTransaction
                {
                    SupplierId = supplier.Id,
                    TransactionDate = now,
                    TransactionType = "Purchase",
                    ReferenceNumber = purchaseNumber,
                    DebitAmount = totalAmount,
                    CreditAmount = 0,
                    BalanceAfterTransaction = balanceBefore + totalAmount,
                    Description = $"Purchase {purchaseNumber}."
                }
            };

            if (paidAmount > 0)
            {
                supplierTransactions.Add(new SupplierTransaction
                {
                    SupplierId = supplier.Id,
                    TransactionDate = now,
                    TransactionType = "Payment",
                    ReferenceNumber = purchaseNumber,
                    DebitAmount = 0,
                    CreditAmount = paidAmount,
                    BalanceAfterTransaction = balanceBefore + dueAmount,
                    Description = $"Payment for purchase {purchaseNumber}."
                });
            }

            supplier.CurrentBalance = balanceBefore + dueAmount;
            supplier.UpdatedAt = now;

            await _supplierRepository.UpdateAsync(supplier);
            await _supplierTransactionRepository.AddRangeAsync(
                supplierTransactions);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return Result<PurchaseDto>.Ok(
                MapToDto(purchase), "Purchase created successfully.");
        }
        catch
        {
            try
            {
                await _unitOfWork.RollbackTransactionAsync();
            }
            catch
            {
                // Preserve the original operation failure.
            }

            return Result<PurchaseDto>.Fail(
                "Purchase creation failed. Check the application logs for details.");
        }
    }

    private static PurchaseDto MapToDto(Purchase purchase)
    {
        return new PurchaseDto
        {
            Id = purchase.Id,
            PurchaseNumber = purchase.PurchaseNumber,
            SupplierId = purchase.SupplierId,
            SupplierName = purchase.Supplier?.Name ?? string.Empty,
            PurchaseDate = purchase.PurchaseDate,
            SubTotal = purchase.SubTotal,
            DiscountAmount = purchase.DiscountAmount,
            TaxAmount = purchase.TaxAmount,
            TotalAmount = purchase.TotalAmount,
            PaidAmount = purchase.PaidAmount,
            DueAmount = purchase.DueAmount,
            PaymentStatus = purchase.PaymentStatus,
            Status = purchase.Status,
            Notes = purchase.Notes
        };
    }
}
