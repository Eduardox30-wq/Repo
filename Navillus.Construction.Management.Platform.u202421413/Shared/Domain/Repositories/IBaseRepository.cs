namespace Navillus.Construction.Management.Platform.u202421413.Shared.Domain.Repositories;

/// <summary>
/// Generic base repository contract for aggregate root persistence operations.
/// </summary>
/// <typeparam name="TEntity">Aggregate root entity type.</typeparam>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public interface IBaseRepository<TEntity>
{
    Task AddAsync(TEntity entity);
    Task<TEntity?> FindByIdAsync(int id);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<IEnumerable<TEntity>> ListAsync();
}
