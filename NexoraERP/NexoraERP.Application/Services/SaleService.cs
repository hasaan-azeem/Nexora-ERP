
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Services;

public class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ISaleItemRepository _saleItemRepository;
    private readonly ISalePaymentRepository _salePaymentRepository;
    private readonly IInventoryTransactionRepository _inventoryTransactionRepository;
    private readonly ICustomerTransactionRepository _customerTransactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SaleService(
        ISaleRepository saleRepository,
        IProductRepository productRepository,
        ICustomerRepository customerRepository,
        ISaleItemRepository saleItemRepository,
        ISalePaymentRepository salePaymentRepository,
        IInventoryTransactionRepository inventoryTransactionRepository,
        ICustomerTransactionRepository customerTransactionRepository,
        IUnitOfWork unitOfWork)
    {
        _saleRepository = saleRepository;
        _productRepository = productRepository;
        _customerRepository = customerRepository;
        _saleItemRepository = saleItemRepository;
        _salePaymentRepository = salePaymentRepository;
        _inventoryTransactionRepository = inventoryTransactionRepository;
        _customerTransactionRepository = customerTransactionRepository;
        _unitOfWork = unitOfWork;
    }

    // GET ALL SALES
    public async Task<Result<List<SaleDto>>> GetAllAsync()
    {
        var sales = await _saleRepository.GetAllAsync();

        var result = sales.Select(MapToDto).ToList();

        return Result<List<SaleDto>>.Ok(result);
    }

    // GET SALE BY ID
    public async Task<Result<SaleDto>> GetByIdAsync(int id)
    {
        if (id <= 0)
        {
            return Result<SaleDto>.Fail("Invalid sale ID.");
        }

        var sale = await _saleRepository.GetByIdAsync(id);

        if (sale == null)
        {
            return Result<SaleDto>.Fail("Sale not found.");
        }

        return Result<SaleDto>.Ok(MapToDto(sale));
    }

    // GET SALE BY INVOICE NUMBER
    public async Task<Result<SaleDto>> GetByInvoiceNumberAsync(
        string invoiceNumber)
    {
        if (string.IsNullOrWhiteSpace(invoiceNumber))
        {
            return Result<SaleDto>.Fail(
                "Invoice number is required.");
        }

        var sale = await _saleRepository.GetByInvoiceNumberAsync(
            invoiceNumber.Trim());

        if (sale == null)
        {
            return Result<SaleDto>.Fail("Sale not found.");
        }

        return Result<SaleDto>.Ok(MapToDto(sale));
    }

    // GET SALES BY DATE RANGE
    public async Task<Result<List<SaleDto>>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        if (fromDate > toDate)
        {
            return Result<List<SaleDto>>.Fail(
                "Start date cannot be later than end date.");
        }

        var sales = await _saleRepository.GetByDateRangeAsync(
            fromDate,
            toDate);

        var result = sales.Select(MapToDto).ToList();

        return Result<List<SaleDto>>.Ok(result);
    }

    // CREATE SALE
    public async Task<Result<SaleDto>> CreateAsync(CreateSaleDto dto)
    {
        if (dto == null)
        {
            return Result<SaleDto>.Fail(
                "Sale data is required.");
        }

        if (dto.Items == null || dto.Items.Count == 0)
        {
            return Result<SaleDto>.Fail(
                "A sale must contain at least one item.");
        }

        if (dto.Payments == null)
        {
            return Result<SaleDto>.Fail(
                "Payment data is invalid.");
        }

        if (dto.DiscountAmount < 0)
        {
            return Result<SaleDto>.Fail(
                "Sale discount cannot be negative.");
        }

        if (dto.Notes?.Length > 500)
        {
            return Result<SaleDto>.Fail(
                "Sale notes cannot exceed 500 characters.");
        }

        // Validate customer
        Customer? customer = null;

        if (dto.CustomerId.HasValue)
        {
            if (dto.CustomerId.Value <= 0)
            {
                return Result<SaleDto>.Fail(
                    "Invalid customer ID.");
            }

            customer = await _customerRepository.GetByIdAsync(
                dto.CustomerId.Value);

            if (customer == null)
            {
                return Result<SaleDto>.Fail(
                    "Customer not found.");
            }

            if (!customer.IsActive)
            {
                return Result<SaleDto>.Fail(
                    "The selected customer is inactive.");
            }
        }

        // Prepare sale items and load products
        var saleItems = new List<SaleItem>();
        var products = new Dictionary<int, Product>();
        var requestedQuantities = new Dictionary<int, decimal>();

        decimal subTotal = 0;
        decimal itemDiscountTotal = 0;
        decimal taxTotal = 0;

        foreach (var itemDto in dto.Items)
        {
            if (itemDto == null)
            {
                return Result<SaleDto>.Fail(
                    "Sale contains an invalid item.");
            }

            if (itemDto.ProductId <= 0)
            {
                return Result<SaleDto>.Fail(
                    "Every sale item must have a valid product ID.");
            }

            if (itemDto.Quantity <= 0)
            {
                return Result<SaleDto>.Fail(
                    "Product quantity must be greater than zero.");
            }

            if (itemDto.DiscountAmount < 0)
            {
                return Result<SaleDto>.Fail(
                    "Item discount cannot be negative.");
            }

            // Load each product only once.
            if (!products.TryGetValue(
                    itemDto.ProductId, out var product))
            {
                product = await _productRepository.GetByIdAsync(
                    itemDto.ProductId);

                if (product == null)
                {
                    return Result<SaleDto>.Fail(
                        $"Product ID {itemDto.ProductId} was not found.");
                }

                if (!product.IsActive)
                {
                    return Result<SaleDto>.Fail(
                        $"Product '{product.Name}' is inactive.");
                }

                products.Add(product.Id, product);
                requestedQuantities.Add(product.Id, 0);
            }

            // Use the database selling price rather than trusting
            // the price submitted by the client.
            decimal unitPrice = product.SellingPrice;

            decimal grossAmount = Math.Round(
                itemDto.Quantity * unitPrice,
                2,
                MidpointRounding.AwayFromZero);

            if (itemDto.DiscountAmount > grossAmount)
            {
                return Result<SaleDto>.Fail(
                    $"Discount exceeds the item amount for '{product.Name}'.");
            }

            decimal lineTax = Math.Round(
                (grossAmount - itemDto.DiscountAmount)
                * product.TaxRate / 100m,
                2,
                MidpointRounding.AwayFromZero);

            decimal lineTotal = grossAmount
                - itemDto.DiscountAmount
                + lineTax;

            saleItems.Add(new SaleItem
            {
                ProductId = product.Id,
                Quantity = itemDto.Quantity,
                UnitPrice = unitPrice,
                DiscountAmount = itemDto.DiscountAmount,
                TaxAmount = lineTax,
                TotalAmount = lineTotal
            });

            requestedQuantities[product.Id] += itemDto.Quantity;

            subTotal += grossAmount;
            itemDiscountTotal += itemDto.DiscountAmount;
            taxTotal += lineTax;
        }

        // Validate available stock, including duplicate product lines.
        foreach (var entry in requestedQuantities)
        {
            var product = products[entry.Key];

            if (product.CurrentStock < entry.Value)
            {
                return Result<SaleDto>.Fail(
                    $"Insufficient stock for '{product.Name}'. " +
                    $"Available: {product.CurrentStock}, " +
                    $"requested: {entry.Value}.");
            }
        }

        subTotal = Math.Round(
            subTotal, 2, MidpointRounding.AwayFromZero);

        itemDiscountTotal = Math.Round(
            itemDiscountTotal, 2, MidpointRounding.AwayFromZero);

        taxTotal = Math.Round(
            taxTotal, 2, MidpointRounding.AwayFromZero);

        if (dto.DiscountAmount > subTotal - itemDiscountTotal)
        {
            return Result<SaleDto>.Fail(
                "Sale discount exceeds the remaining subtotal.");
        }

        decimal totalDiscount = itemDiscountTotal
            + dto.DiscountAmount;

        decimal totalAmount = Math.Round(
            subTotal - totalDiscount + taxTotal,
            2,
            MidpointRounding.AwayFromZero);

        if (totalAmount < 0)
        {
            return Result<SaleDto>.Fail(
                "Sale total cannot be negative.");
        }

        // Validate and prepare payments.
        var payments = new List<SalePayment>();
        decimal paidAmount = 0;

        foreach (var paymentDto in dto.Payments)
        {
            if (paymentDto == null)
            {
                return Result<SaleDto>.Fail(
                    "Sale contains an invalid payment.");
            }

            if (string.IsNullOrWhiteSpace(paymentDto.PaymentMethod))
            {
                return Result<SaleDto>.Fail(
                    "Payment method is required.");
            }

            if (paymentDto.PaymentMethod.Trim().Length > 30)
            {
                return Result<SaleDto>.Fail(
                    "Payment method cannot exceed 30 characters.");
            }

            if (paymentDto.Amount <= 0)
            {
                return Result<SaleDto>.Fail(
                    "Payment amount must be greater than zero.");
            }

            if (paymentDto.ReferenceNumber?.Length > 100)
            {
                return Result<SaleDto>.Fail(
                    "Payment reference cannot exceed 100 characters.");
            }

            if (paymentDto.Notes?.Length > 300)
            {
                return Result<SaleDto>.Fail(
                    "Payment notes cannot exceed 300 characters.");
            }

            payments.Add(new SalePayment
            {
                PaymentMethod = paymentDto.PaymentMethod.Trim(),
                Amount = Math.Round(
                    paymentDto.Amount,
                    2,
                    MidpointRounding.AwayFromZero),
                PaymentDate = paymentDto.PaymentDate == default
                    ? DateTime.UtcNow
                    : paymentDto.PaymentDate,
                ReferenceNumber = paymentDto.ReferenceNumber,
                Notes = paymentDto.Notes
            });

            paidAmount += paymentDto.Amount;
        }

        paidAmount = Math.Round(
            paidAmount, 2, MidpointRounding.AwayFromZero);

        if (paidAmount > totalAmount)
        {
            return Result<SaleDto>.Fail(
                "Total payments cannot exceed the sale amount.");
        }

        decimal dueAmount = Math.Round(
            totalAmount - paidAmount,
            2,
            MidpointRounding.AwayFromZero);

        // Walk-in sales cannot create an untracked customer debt.
        if (customer == null && dueAmount > 0)
        {
            return Result<SaleDto>.Fail(
                "Walk-in sales must be fully paid.");
        }

        // Enforce the customer's credit limit.
        if (customer != null &&
            customer.CurrentBalance + dueAmount > customer.CreditLimit)
        {
            return Result<SaleDto>.Fail(
                "Sale exceeds the customer's available credit limit.");
        }

        string paymentStatus = dueAmount == 0
            ? "Paid"
            : paidAmount > 0
                ? "PartiallyPaid"
                : "Unpaid";

        DateTime now = DateTime.UtcNow;

        string invoiceNumber =
            $"SAL-{now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        if (await _saleRepository.ExistsByInvoiceNumberAsync(
                invoiceNumber))
        {
            return Result<SaleDto>.Fail(
                "Could not generate a unique invoice number. Please retry.");
        }

        var sale = new Sale
        {
            InvoiceNumber = invoiceNumber,
            CustomerId = customer?.Id,
            Customer = customer,
            SaleDate = dto.SaleDate == default
                ? now
                : dto.SaleDate,
            SubTotal = subTotal,
            DiscountAmount = totalDiscount,
            TaxAmount = taxTotal,
            TotalAmount = totalAmount,
            PaidAmount = paidAmount,
            DueAmount = dueAmount,
            PaymentStatus = paymentStatus,
            Status = "Completed",
            Notes = string.IsNullOrWhiteSpace(dto.Notes)
                ? null
                : dto.Notes.Trim()
        };

        // All database writes must succeed together.
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            await _saleRepository.AddAsync(sale);
            await _unitOfWork.SaveChangesAsync();

            // Attach sale IDs to detail records.
            foreach (var item in saleItems)
            {
                item.SaleId = sale.Id;
            }

            foreach (var payment in payments)
            {
                payment.SaleId = sale.Id;
            }

            await _saleItemRepository.AddRangeAsync(saleItems);

            if (payments.Count > 0)
            {
                await _salePaymentRepository.AddRangeAsync(payments);
            }

            // Reduce stock and record each inventory movement.
            var inventoryTransactions =
                new List<InventoryTransaction>();

            foreach (var entry in requestedQuantities)
            {
                var product = products[entry.Key];

                decimal stockBefore = product.CurrentStock;
                decimal quantitySold = entry.Value;
                decimal stockAfter = stockBefore - quantitySold;

                product.CurrentStock = stockAfter;
                product.UpdatedAt = now;

                await _productRepository.UpdateAsync(product);

                inventoryTransactions.Add(new InventoryTransaction
                {
                    ProductId = product.Id,
                    TransactionDate = now,
                    TransactionType = "Sale",
                    Quantity = quantitySold,
                    StockBefore = stockBefore,
                    StockAfter = stockAfter,
                    ReferenceNumber = invoiceNumber,
                    Notes = $"Stock issued for sale invoice {invoiceNumber}."
                });
            }

            await _inventoryTransactionRepository.AddRangeAsync(
                inventoryTransactions);

            // Update customer balance and ledger.
            if (customer != null)
            {
                decimal balanceBefore = customer.CurrentBalance;

                var customerTransactions =
                    new List<CustomerTransaction>
                    {
                        new CustomerTransaction
                        {
                            CustomerId = customer.Id,
                            TransactionDate = now,
                            TransactionType = "Sale",
                            ReferenceNumber = invoiceNumber,
                            DebitAmount = totalAmount,
                            CreditAmount = 0,
                            BalanceAfterTransaction =
                                balanceBefore + totalAmount,
                            Description =
                                $"Sale invoice {invoiceNumber}."
                        }
                    };

                if (paidAmount > 0)
                {
                    customerTransactions.Add(
                        new CustomerTransaction
                        {
                            CustomerId = customer.Id,
                            TransactionDate = now,
                            TransactionType = "Payment",
                            ReferenceNumber = invoiceNumber,
                            DebitAmount = 0,
                            CreditAmount = paidAmount,
                            BalanceAfterTransaction =
                                balanceBefore + dueAmount,
                            Description =
                                $"Payment received for invoice {invoiceNumber}."
                        });
                }

                customer.CurrentBalance =
                    balanceBefore + dueAmount;

                customer.UpdatedAt = now;

                await _customerRepository.UpdateAsync(customer);

                await _customerTransactionRepository.AddRangeAsync(
                    customerTransactions);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return Result<SaleDto>.Ok(
                MapToDto(sale),
                "Sale created successfully.");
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

            return Result<SaleDto>.Fail(
                "Sale creation failed. No sale should be considered completed.");
        }
    }

    // MAP ENTITY TO DTO
    private static SaleDto MapToDto(Sale sale)
    {
        return new SaleDto
        {
            Id = sale.Id,
            InvoiceNumber = sale.InvoiceNumber,
            CustomerId = sale.CustomerId,
            CustomerName = sale.Customer?.Name,
            SaleDate = sale.SaleDate,
            SubTotal = sale.SubTotal,
            DiscountAmount = sale.DiscountAmount,
            TaxAmount = sale.TaxAmount,
            TotalAmount = sale.TotalAmount,
            PaidAmount = sale.PaidAmount,
            DueAmount = sale.DueAmount,
            PaymentStatus = sale.PaymentStatus,
            Status = sale.Status,
            Notes = sale.Notes
        };
    }
}
