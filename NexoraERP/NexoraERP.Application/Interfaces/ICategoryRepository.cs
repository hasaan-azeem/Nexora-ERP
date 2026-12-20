using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(int id);

    Task<List<Category>> GetAllAsync();

    Task<List<Category>> GetActiveAsync();

    Task AddAsync(Category category);

    Task UpdateAsync(Category category);

    Task DeleteAsync(Category category);

    Task<bool> ExistsByNameAsync(string name);
}