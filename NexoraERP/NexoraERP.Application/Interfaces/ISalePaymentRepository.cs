using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface ISalePaymentRepository
{
    Task<List<SalePayment>> GetBySaleIdAsync(int saleId);

    Task AddAsync(SalePayment payment);

    Task AddRangeAsync(List<SalePayment> payments);

    Task DeleteAsync(SalePayment payment);
}