
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Services;

public class InventoryTransactionService : IInventoryTransactionService
{
    private readonly IInventoryTransactionRepository _repository;

    public InventoryTransactionService(
        IInventoryTransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<InventoryTransactionDto>>> GetByProductIdAsync(
        int productId)
    {
        if (productId <= 0)
        {
            return Result<List<InventoryTransactionDto>>.Fail(
                "Invalid product ID.");
        }

        var transactions =
            await _repository.GetByProductIdAsync(productId);

        return Result<List<InventoryTransactionDto>>.Ok(
            transactions.Select(MapToDto).ToList());
    }

    public async Task<Result<List<InventoryTransactionDto>>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        if (fromDate > toDate)
        {
            return Result<List<InventoryTransactionDto>>.Fail(
                "Start date cannot be later than end date.");
        }

        // Normalize date-only selections to full calendar days.
        var startDate = fromDate.Date;
        var endDateExclusive = toDate.Date.AddDays(1);

        var transactions =
            await _repository.GetByDateRangeAsync(
                startDate,
                endDateExclusive);

        return Result<List<InventoryTransactionDto>>.Ok(
            transactions.Select(MapToDto).ToList());
    }

    private static InventoryTransactionDto MapToDto(
        InventoryTransaction transaction)
    {
        return new InventoryTransactionDto
        {
            Id = transaction.Id,
            ProductId = transaction.ProductId,
            ProductName = transaction.Product?.Name ?? string.Empty,
            TransactionDate = transaction.TransactionDate,
            TransactionType = transaction.TransactionType,
            Quantity = transaction.Quantity,
            StockBefore = transaction.StockBefore,
            StockAfter = transaction.StockAfter,
            ReferenceNumber = transaction.ReferenceNumber,
            Notes = transaction.Notes
        };
    }
}
