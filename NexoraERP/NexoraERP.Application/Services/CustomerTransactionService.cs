
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Services;

public class CustomerTransactionService : ICustomerTransactionService
{
    private readonly ICustomerTransactionRepository _repository;

    public CustomerTransactionService(
        ICustomerTransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<CustomerTransactionDto>>> GetByCustomerIdAsync(
        int customerId)
    {
        if (customerId <= 0)
            return Result<List<CustomerTransactionDto>>.Fail(
                "Invalid customer ID.");

        var transactions = await _repository.GetByCustomerIdAsync(customerId);

        return Result<List<CustomerTransactionDto>>.Ok(
            transactions.Select(MapToDto).ToList());
    }

    public async Task<Result<List<CustomerTransactionDto>>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        if (fromDate > toDate)
            return Result<List<CustomerTransactionDto>>.Fail(
                "Start date cannot be later than end date.");

        var startDate = fromDate.Date;
        var endDateExclusive = toDate.Date.AddDays(1);

        var transactions = await _repository.GetByDateRangeAsync(
            startDate,
            endDateExclusive);

        return Result<List<CustomerTransactionDto>>.Ok(
            transactions.Select(MapToDto).ToList());
    }

    private static CustomerTransactionDto MapToDto(
        CustomerTransaction transaction)
    {
        return new CustomerTransactionDto
        {
            Id = transaction.Id,
            CustomerId = transaction.CustomerId,
            CustomerName = transaction.Customer?.Name ?? string.Empty,
            TransactionDate = transaction.TransactionDate,
            TransactionType = transaction.TransactionType,
            ReferenceNumber = transaction.ReferenceNumber,
            DebitAmount = transaction.DebitAmount,
            CreditAmount = transaction.CreditAmount,
            BalanceAfterTransaction = transaction.BalanceAfterTransaction,
            Description = transaction.Description
        };
    }
}
