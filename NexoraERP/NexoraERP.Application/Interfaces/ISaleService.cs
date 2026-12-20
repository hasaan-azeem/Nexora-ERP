
using NexoraERP.Application.Common;
using NexoraERP.Application.DTOs;

namespace NexoraERP.Application.Interfaces;

public interface ISaleService
{
    Task<Result<List<SaleDto>>> GetAllAsync();

    Task<Result<SaleDto>> GetByIdAsync(int id);

    Task<Result<SaleDto>> GetByInvoiceNumberAsync(string invoiceNumber);

    Task<Result<List<SaleDto>>> GetByDateRangeAsync(
        DateTime fromDate,
        DateTime toDate);

    Task<Result<SaleDto>> CreateAsync(CreateSaleDto dto);
}
