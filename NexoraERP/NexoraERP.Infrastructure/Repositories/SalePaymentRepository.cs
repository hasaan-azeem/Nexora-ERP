using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class SalePaymentRepository : ISalePaymentRepository
{
    private readonly NexoraDbContext _context;

    public SalePaymentRepository(NexoraDbContext context)
    {
        _context = context;
    }

    public async Task<List<SalePayment>> GetBySaleIdAsync(int saleId)
    {
        return await _context.SalePayments
            .Where(p => p.SaleId == saleId)
            .OrderBy(p => p.PaymentDate)
            .ToListAsync();
    }

    public async Task AddAsync(SalePayment payment)
    {
        await _context.SalePayments.AddAsync(payment);
    }

    public async Task AddRangeAsync(List<SalePayment> payments)
    {
        await _context.SalePayments.AddRangeAsync(payments);
    }

    public async Task DeleteAsync(SalePayment payment)
    {
        _context.SalePayments.Remove(payment);
        await Task.CompletedTask;
    }
}