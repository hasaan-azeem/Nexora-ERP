
using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class UnitRepository : IUnitRepository
{
    private readonly NexoraDbContext _context;

    public UnitRepository(NexoraDbContext context)
    {
        _context = context;
    }

    // Tracking enabled for updates.
    public async Task<Unit?> GetByIdAsync(int id)
    {
        return await _context.Units
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    // Read-only query.
    public async Task<List<Unit>> GetAllAsync()
    {
        return await _context.Units
            .AsNoTracking()
            .OrderBy(u => u.Name)
            .ToListAsync();
    }

    // Read-only query.
    public async Task<List<Unit>> GetActiveAsync()
    {
        return await _context.Units
            .AsNoTracking()
            .Where(u => u.IsActive)
            .OrderBy(u => u.Name)
            .ToListAsync();
    }

    public async Task AddAsync(Unit unit)
    {
        await _context.Units.AddAsync(unit);
    }

    public Task UpdateAsync(Unit unit)
    {
        _context.Units.Update(unit);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Unit unit)
    {
        _context.Units.Remove(unit);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await _context.Units
            .AsNoTracking()
            .AnyAsync(u => u.Name == name);
    }

    public async Task<bool> ExistsBySymbolAsync(string symbol)
    {
        return await _context.Units
            .AsNoTracking()
            .AnyAsync(u => u.Symbol == symbol);
    }
}
