using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;

namespace NexoraERP.Application.Interfaces;

public interface ICustomerTransactionService
{
    Task<Result<List<CustomerTransactionDto>>> GetByCustomerIdAsync(int customerId);

    Task<Result<List<CustomerTransactionDto>>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate);
}