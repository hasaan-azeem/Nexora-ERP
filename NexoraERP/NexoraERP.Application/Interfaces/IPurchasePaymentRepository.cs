using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface IPurchasePaymentRepository
{
    Task<List<PurchasePayment>> GetByPurchaseIdAsync(int purchaseId);

    Task AddAsync(PurchasePayment payment);

    Task AddRangeAsync(List<PurchasePayment> payments);

    Task DeleteAsync(PurchasePayment payment);
}