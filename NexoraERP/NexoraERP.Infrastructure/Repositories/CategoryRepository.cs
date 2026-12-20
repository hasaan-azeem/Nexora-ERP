
using Microsoft.EntityFrameworkCore;
using NexoraERP.Application.Interfaces;
using NexoraERP.Domain.Entities;
using NexoraERP.Infrastructure.Data;

namespace NexoraERP.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly NexoraDbContext _context;

    public CategoryRepository(NexoraDbContext context)
    {
        _context = context;
    }

    // Tracking enabled for updates.
    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    // Read-only query.
    public async Task<List<Category>> GetAllAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    // Read-only query.
    public async Task<List<Category>> GetActiveAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
    }

    public Task UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Category category)
    {
        _context.Categories.Remove(category);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await _context.Categories
            .AsNoTracking()
            .AnyAsync(c => c.Name == name);
    }
}
