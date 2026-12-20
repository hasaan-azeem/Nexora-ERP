
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs.SaleReturns;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Services;

public class SaleReturnService : ISaleReturnService
{
    private readonly ISaleReturnRepository _saleReturnRepository;
    private readonly IProductRepository _productRepository;
    private readonly IInventoryTransactionRepository _inventoryTransactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICustomerRepository _customerRepository;
    private readonly ICustomerTransactionRepository _customerTransactionRepository;

    public SaleReturnService(
        ISaleReturnRepository saleReturnRepository,
        IProductRepository productRepository,
        IInventoryTransactionRepository inventoryTransactionRepository,
        IUnitOfWork unitOfWork,
        ICustomerRepository customerRepository,
        ICustomerTransactionRepository customerTransactionRepository)
    {
        _saleReturnRepository = saleReturnRepository;
        _productRepository = productRepository;
        _inventoryTransactionRepository = inventoryTransactionRepository;
        _unitOfWork = unitOfWork;
        _customerRepository = customerRepository;
        _customerTransactionRepository = customerTransactionRepository;
    }

    public async Task<Result<List<SaleReturnDto>>> GetAllAsync()
    {
        var returns = await _saleReturnRepository.GetAllAsync();

        return Result<List<SaleReturnDto>>.Ok(
            returns.Select(MapToDto).ToList());
    }

    public async Task<Result<SaleReturnDto>> GetByIdAsync(int id)
    {
        if (id <= 0)
        {
            return Result<SaleReturnDto>.Fail(
                "Invalid sales return ID.");
        }

        var saleReturn = await _saleReturnRepository.GetByIdAsync(id);

        if (saleReturn == null)
        {
            return Result<SaleReturnDto>.Fail(
                "Sales return not found.");
        }

        return Result<SaleReturnDto>.Ok(MapToDto(saleReturn));
    }

    public async Task<Result<List<SaleReturnDto>>> GetBySaleIdAsync(
        int saleId)
    {
        if (saleId <= 0)
        {
            return Result<List<SaleReturnDto>>.Fail(
                "Invalid sale ID.");
        }

        var returns =
            await _saleReturnRepository.GetBySaleIdAsync(saleId);

        return Result<List<SaleReturnDto>>.Ok(
            returns.Select(MapToDto).ToList());
    }

    public async Task<Result<SaleReturnDto>> CreateAsync(
        CreateSaleReturnDto dto)
    {
        if (dto == null)
        {
            return Result<SaleReturnDto>.Fail(
                "Invalid sales return request.");
        }

        if (dto.SaleId <= 0)
        {
            return Result<SaleReturnDto>.Fail(
                "Invalid sale ID.");
        }

        if (string.IsNullOrWhiteSpace(dto.Reason))
        {
            return Result<SaleReturnDto>.Fail(
                "Return reason is required.");
        }

        if (dto.Items == null || dto.Items.Count == 0)
        {
            return Result<SaleReturnDto>.Fail(
                "At least one return item is required.");
        }

        if (dto.Items.Any(x =>
                x == null ||
                x.SaleItemId <= 0 ||
                x.Quantity <= 0))
        {
            return Result<SaleReturnDto>.Fail(
                "Each return item must have a valid sale item ID and quantity.");
        }

        // Combine duplicate sale item entries.
        var requestedItems = dto.Items
            .GroupBy(x => x.SaleItemId)
            .ToDictionary(
                x => x.Key,
                x => x.Sum(item => item.Quantity));

        if (requestedItems.Any(x => x.Value <= 0))
        {
            return Result<SaleReturnDto>.Fail(
                "Return quantities must be greater than zero.");
        }

        // Retrieve the original sale and its items.
        var sale = await _saleReturnRepository.GetSaleWithItemsAsync(
            dto.SaleId);

        if (sale == null)
        {
            return Result<SaleReturnDto>.Fail(
                "Original sale not found.");
        }

        if (!string.Equals(
                sale.Status,
                "Completed",
                StringComparison.OrdinalIgnoreCase))
        {
            return Result<SaleReturnDto>.Fail(
                "Only completed sales can be returned.");
        }

        if (sale.DueAmount < 0)
        {
            return Result<SaleReturnDto>.Fail(
                "The original sale has an invalid outstanding balance.");
        }

        if (sale.Items == null || sale.Items.Count == 0)
        {
            return Result<SaleReturnDto>.Fail(
                "The original sale does not contain any items.");
        }

        // Load the customer associated with the original sale.
        Customer? customer = null;

        if (sale.CustomerId.HasValue)
        {
            customer = await _customerRepository.GetByIdAsync(
                sale.CustomerId.Value);

            if (customer == null)
            {
                return Result<SaleReturnDto>.Fail(
                    "The customer associated with this sale was not found.");
            }

            if (customer.CurrentBalance < 0)
            {
                return Result<SaleReturnDto>.Fail(
                    "The customer's current balance is invalid.");
            }
        }

        var saleItems = sale.Items.ToDictionary(x => x.Id);

        // Make sure every requested item belongs to this sale.
        foreach (var requestedItem in requestedItems)
        {
            if (!saleItems.ContainsKey(requestedItem.Key))
            {
                return Result<SaleReturnDto>.Fail(
                    $"Sale item {requestedItem.Key} does not belong to this sale.");
            }
        }

        // Retrieve previous returns to prevent returning
        // more quantity than originally purchased.
        var previousReturns =
            await _saleReturnRepository.GetBySaleIdAsync(dto.SaleId);

        var validPreviousReturns = previousReturns
            .Where(x => !string.Equals(
                x.Status,
                "Cancelled",
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        var previousReturnItems = validPreviousReturns
            .SelectMany(x => x.Items)
            .ToList();

        // Track previously returned quantities.
        var previouslyReturnedQuantities = previousReturnItems
            .GroupBy(x => x.SaleItemId)
            .ToDictionary(
                x => x.Key,
                x => x.Sum(item => item.Quantity));

        // Track previously allocated discounts.
        // DiscountAmount includes item-level and sale-level discount.
        var previouslyReturnedDiscounts = previousReturnItems
            .GroupBy(x => x.SaleItemId)
            .ToDictionary(
                x => x.Key,
                x => x.Sum(item => item.DiscountAmount));

        // Track previously allocated taxes.
        var previouslyReturnedTaxes = previousReturnItems
            .GroupBy(x => x.SaleItemId)
            .ToDictionary(
                x => x.Key,
                x => x.Sum(item => item.TaxAmount));

        // Track the gross amounts recorded by previous returns.
        var previouslyReturnedGrossAmounts = previousReturnItems
            .GroupBy(x => x.SaleItemId)
            .ToDictionary(
                x => x.Key,
                x => x.Sum(item => Math.Round(
                    item.Quantity * item.UnitPrice,
                    2,
                    MidpointRounding.AwayFromZero)));

        // Validate requested quantities.
        foreach (var requestedItem in requestedItems)
        {
            var originalItem = saleItems[requestedItem.Key];

            if (originalItem.Quantity <= 0 ||
                originalItem.UnitPrice < 0 ||
                originalItem.DiscountAmount < 0 ||
                originalItem.TaxAmount < 0)
            {
                return Result<SaleReturnDto>.Fail(
                    $"Sale item {requestedItem.Key} contains invalid financial information.");
            }

            previouslyReturnedQuantities.TryGetValue(
                requestedItem.Key,
                out var alreadyReturned);

            var remainingQuantity =
                originalItem.Quantity - alreadyReturned;

            if (remainingQuantity < 0)
            {
                return Result<SaleReturnDto>.Fail(
                    $"Existing return quantities exceed the original quantity for sale item {requestedItem.Key}.");
            }

            if (requestedItem.Value > remainingQuantity)
            {
                return Result<SaleReturnDto>.Fail(
                    $"Return quantity exceeds the remaining quantity for sale item {requestedItem.Key}. Remaining quantity: {remainingQuantity}.");
            }
        }

        // Calculate the sale-level discount.
        // Sale.DiscountAmount includes item discounts
        // and the additional sale-level discount.
        var totalItemDiscount = sale.Items.Sum(
            x => x.DiscountAmount);

        var saleLevelDiscount =
            sale.DiscountAmount - totalItemDiscount;

        if (saleLevelDiscount < 0)
        {
            return Result<SaleReturnDto>.Fail(
                "The original sale has invalid discount information.");
        }

        // Allocate the sale-level discount proportionally
        // according to each item's value after item discount.
        var lineNetAmounts = sale.Items.ToDictionary(
            x => x.Id,
            x => Math.Max(
                0,
                (x.Quantity * x.UnitPrice) - x.DiscountAmount));

        var totalNetAmount = lineNetAmounts.Values.Sum();

        if (saleLevelDiscount > 0 && totalNetAmount <= 0)
        {
            return Result<SaleReturnDto>.Fail(
                "Unable to calculate the original sale discount.");
        }

        var saleReturn = new SaleReturn
        {
            ReturnNumber = $"RET-{Guid.NewGuid():N}",
            SaleId = sale.Id,
            ReturnDate = DateTime.UtcNow,
            Reason = dto.Reason.Trim(),
            Status = "Completed"
        };

        var inventoryTransactions = new List<InventoryTransaction>();

        var products = new Dictionary<int, Product>();

        decimal subTotal = 0;
        decimal discountTotal = 0;
        decimal taxTotal = 0;
        decimal refundTotal = 0;

        // Calculate return amounts and prepare return items.
        foreach (var requestedItem in requestedItems)
        {
            var originalItem = saleItems[requestedItem.Key];
            var returnQuantity = requestedItem.Value;

            var product = await _productRepository.GetByIdAsync(
                originalItem.ProductId);

            if (product == null)
            {
                return Result<SaleReturnDto>.Fail(
                    $"Product {originalItem.ProductId} was not found.");
            }

            products[product.Id] = product;

            // Retrieve previous allocations for this sale item.
            previouslyReturnedQuantities.TryGetValue(
                originalItem.Id,
                out var previouslyReturnedQuantity);

            previouslyReturnedDiscounts.TryGetValue(
                originalItem.Id,
                out var previouslyReturnedDiscount);

            previouslyReturnedTaxes.TryGetValue(
                originalItem.Id,
                out var previouslyReturnedTax);

            previouslyReturnedGrossAmounts.TryGetValue(
                originalItem.Id,
                out var previouslyReturnedGross);

            // Calculate cumulative returned quantity.
            var cumulativeReturnedQuantity =
                previouslyReturnedQuantity + returnQuantity;

            if (cumulativeReturnedQuantity > originalItem.Quantity)
            {
                return Result<SaleReturnDto>.Fail(
                    $"Return quantity exceeds the original quantity for sale item {originalItem.Id}.");
            }

            var cumulativeRatio =
                cumulativeReturnedQuantity / originalItem.Quantity;

            // Calculate cumulative gross amount.
            var cumulativeGrossAmount = Math.Round(
                cumulativeReturnedQuantity * originalItem.UnitPrice,
                2,
                MidpointRounding.AwayFromZero);

            var grossAmount = Math.Round(
                cumulativeGrossAmount - previouslyReturnedGross,
                2,
                MidpointRounding.AwayFromZero);

            if (grossAmount < 0)
            {
                return Result<SaleReturnDto>.Fail(
                    "The calculated return gross amount is invalid.");
            }

            // Calculate cumulative item-level discount.
            var cumulativeItemDiscount = Math.Round(
                originalItem.DiscountAmount * cumulativeRatio,
                2,
                MidpointRounding.AwayFromZero);

            // Calculate cumulative allocated sale-level discount.
            decimal cumulativeAllocatedSaleDiscount = 0;

            if (saleLevelDiscount > 0)
            {
                var lineNetAmount = lineNetAmounts[originalItem.Id];

                cumulativeAllocatedSaleDiscount = Math.Round(
                    saleLevelDiscount
                    * (lineNetAmount / totalNetAmount)
                    * cumulativeRatio,
                    2,
                    MidpointRounding.AwayFromZero);
            }

            // Calculate the cumulative discount allocation.
            var cumulativeDiscountTotal =
                cumulativeItemDiscount +
                cumulativeAllocatedSaleDiscount;

            // Subtract the discount already allocated by previous returns.
            var totalItemDiscountAmount = Math.Round(
                cumulativeDiscountTotal - previouslyReturnedDiscount,
                2,
                MidpointRounding.AwayFromZero);

            // Calculate cumulative tax allocation.
            var cumulativeTax = Math.Round(
                originalItem.TaxAmount * cumulativeRatio,
                2,
                MidpointRounding.AwayFromZero);

            // Subtract tax already allocated by previous returns.
            var itemTax = Math.Round(
                cumulativeTax - previouslyReturnedTax,
                2,
                MidpointRounding.AwayFromZero);

            if (totalItemDiscountAmount < 0 || itemTax < 0)
            {
                return Result<SaleReturnDto>.Fail(
                    "Previously returned discount or tax allocations exceed the original sale amounts.");
            }

            // Ensure the current return does not exceed the remaining
            // original item and allocated sale-level discount.
            var maximumDiscount =
                originalItem.DiscountAmount +
                cumulativeAllocatedSaleDiscount -
                previouslyReturnedDiscount;

            if (totalItemDiscountAmount > maximumDiscount)
            {
                return Result<SaleReturnDto>.Fail(
                    "The calculated return discount exceeds the remaining discount amount.");
            }

            // Calculate the return value.
            var itemRefund = Math.Round(
                grossAmount - totalItemDiscountAmount + itemTax,
                2,
                MidpointRounding.AwayFromZero);

            if (itemRefund < 0)
            {
                return Result<SaleReturnDto>.Fail(
                    "The calculated refund amount cannot be negative.");
            }

            saleReturn.Items.Add(new SaleReturnItem
            {
                SaleItemId = originalItem.Id,
                SaleItem = originalItem,
                ProductId = product.Id,
                Product = product,
                Quantity = returnQuantity,
                UnitPrice = originalItem.UnitPrice,
                DiscountAmount = totalItemDiscountAmount,
                TaxAmount = itemTax,
                TotalAmount = itemRefund
            });

            subTotal += grossAmount;
            discountTotal += totalItemDiscountAmount;
            taxTotal += itemTax;
            refundTotal += itemRefund;
        }

        // Set final return totals.
        saleReturn.SubTotal = Math.Round(
            subTotal,
            2,
            MidpointRounding.AwayFromZero);

        saleReturn.DiscountAmount = Math.Round(
            discountTotal,
            2,
            MidpointRounding.AwayFromZero);

        saleReturn.TaxAmount = Math.Round(
            taxTotal,
            2,
            MidpointRounding.AwayFromZero);

        saleReturn.TotalAmount = Math.Round(
            refundTotal,
            2,
            MidpointRounding.AwayFromZero);

        // Apply the return against the outstanding customer balance.
        // Any excess amount must be handled by a separate refund process.
        decimal customerBalanceAdjustment = 0;

        if (customer != null)
        {
            customerBalanceAdjustment = Math.Min(
                sale.DueAmount,
                saleReturn.TotalAmount);

            if (customer.CurrentBalance < customerBalanceAdjustment)
            {
                return Result<SaleReturnDto>.Fail(
                    "The customer's current balance is insufficient to apply this return.");
            }
        }

        // Restore stock and prepare inventory transactions.
        var transactionDate = DateTime.UtcNow;

        foreach (var returnItem in saleReturn.Items)
        {
            var product = products[returnItem.ProductId];

            var stockBefore = product.CurrentStock;
            var stockAfter = stockBefore + returnItem.Quantity;

            if (stockAfter < 0)
            {
                return Result<SaleReturnDto>.Fail(
                    "The calculated product stock is invalid.");
            }

            product.CurrentStock = stockAfter;
            product.UpdatedAt = transactionDate;

            await _productRepository.UpdateAsync(product);

            inventoryTransactions.Add(new InventoryTransaction
            {
                ProductId = product.Id,
                Product = product,
                TransactionDate = transactionDate,
                TransactionType = "Sale Return",
                Quantity = returnItem.Quantity,
                StockBefore = stockBefore,
                StockAfter = stockAfter,
                ReferenceNumber = saleReturn.ReturnNumber,
                Notes =
                    $"Sales return for invoice {sale.InvoiceNumber}. " +
                    $"Reason: {saleReturn.Reason}"
            });
        }

        // Save return, stock changes, customer balance changes,
        // and transaction records atomically.
        var transactionStarted = false;

        try
        {
            await _unitOfWork.BeginTransactionAsync();
            transactionStarted = true;

            await _saleReturnRepository.AddAsync(saleReturn);

            await _inventoryTransactionRepository.AddRangeAsync(
                inventoryTransactions);

            // Update customer account and record the return credit.
            if (customer != null && customerBalanceAdjustment > 0)
            {
                decimal balanceBefore = customer.CurrentBalance;

                customer.CurrentBalance = Math.Round(
                    balanceBefore - customerBalanceAdjustment,
                    2,
                    MidpointRounding.AwayFromZero);

                customer.UpdatedAt = transactionDate;

                // Reduce the original sale's outstanding amount.
                sale.DueAmount = Math.Max(
                    0,
                    Math.Round(
                        sale.DueAmount - customerBalanceAdjustment,
                        2,
                        MidpointRounding.AwayFromZero));

                // Recalculate payment status using existing statuses.
                sale.PaymentStatus = sale.DueAmount == 0
                    ? "Paid"
                    : sale.PaidAmount > 0
                        ? "PartiallyPaid"
                        : "Unpaid";

                await _customerRepository.UpdateAsync(customer);

                await _customerTransactionRepository.AddAsync(
                    new CustomerTransaction
                    {
                        CustomerId = customer.Id,
                        TransactionDate = transactionDate,
                        TransactionType = "Sale Return",
                        ReferenceNumber = saleReturn.ReturnNumber,
                        DebitAmount = 0,
                        CreditAmount = customerBalanceAdjustment,
                        BalanceAfterTransaction = customer.CurrentBalance,
                        Description =
                            $"Sale return {saleReturn.ReturnNumber} applied " +
                            $"against invoice {sale.InvoiceNumber}."
                    });
            }

            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.CommitTransactionAsync();
            transactionStarted = false;

            return Result<SaleReturnDto>.Ok(
                MapToDto(saleReturn));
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
                    // Preserve the original failure.
                }
            }

            return Result<SaleReturnDto>.Fail(
                "Unable to process the sales return. No changes were committed.");
        }
    }

    private static SaleReturnDto MapToDto(
        SaleReturn saleReturn)
    {
        return new SaleReturnDto
        {
            Id = saleReturn.Id,
            ReturnNumber = saleReturn.ReturnNumber,
            SaleId = saleReturn.SaleId,
            ReturnDate = saleReturn.ReturnDate,
            SubTotal = saleReturn.SubTotal,
            DiscountAmount = saleReturn.DiscountAmount,
            TaxAmount = saleReturn.TaxAmount,
            TotalAmount = saleReturn.TotalAmount,
            Reason = saleReturn.Reason,
            Status = saleReturn.Status,
            Items = saleReturn.Items.Select(item => new SaleReturnItemDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product?.Name ?? string.Empty,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                DiscountAmount = item.DiscountAmount,
                TaxAmount = item.TaxAmount,
                TotalAmount = item.TotalAmount
            }).ToList()
        };
    }
}
