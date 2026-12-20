using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface IBrandRepository
{
    Task<Brand?> GetByIdAsync(int id);

    Task<List<Brand>> GetAllAsync();

    Task<List<Brand>> GetActiveAsync();

    Task AddAsync(Brand brand);

    Task UpdateAsync(Brand brand);

    Task DeleteAsync(Brand brand);

    Task<bool> ExistsByNameAsync(string name);
}