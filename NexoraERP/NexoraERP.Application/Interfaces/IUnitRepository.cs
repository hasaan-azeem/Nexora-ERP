using NexoraERP.Domain.Entities;

namespace NexoraERP.Application.Interfaces;

public interface IUnitRepository
{
    Task<Unit?> GetByIdAsync(int id);

    Task<List<Unit>> GetAllAsync();

    Task<List<Unit>> GetActiveAsync();

    Task AddAsync(Unit unit);

    Task UpdateAsync(Unit unit);

    Task DeleteAsync(Unit unit);

    Task<bool> ExistsByNameAsync(string name);

    Task<bool> ExistsBySymbolAsync(string symbol);
}