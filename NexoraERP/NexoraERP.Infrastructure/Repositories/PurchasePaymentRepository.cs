using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class PurchasePaymentRepository : IPurchasePaymentRepository
{
    private readonly NexoraDbContext _context;

    public PurchasePaymentRepository(NexoraDbContext context)
    {
        _context = context;
    }

    public async Task<List<PurchasePayment>> GetByPurchaseIdAsync(
        int purchaseId)
    {
        return await _context.PurchasePayments
            .Where(p => p.PurchaseId == purchaseId)
            .OrderBy(p => p.PaymentDate)
            .ToListAsync();
    }

    public async Task AddAsync(PurchasePayment payment)
    {
        await _context.PurchasePayments.AddAsync(payment);
    }

    public async Task AddRangeAsync(List<PurchasePayment> payments)
    {
        await _context.PurchasePayments.AddRangeAsync(payments);
    }

    public async Task DeleteAsync(PurchasePayment payment)
    {
        _context.PurchasePayments.Remove(payment);
        await Task.CompletedTask;
    }
}