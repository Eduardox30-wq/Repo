using Microsoft.EntityFrameworkCore;
using Navillus.Construction.Management.Platform.u202421413.Shared.Domain.Repositories;

namespace Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Base Entity Framework Core repository implementation.
/// </summary>
/// <typeparam name="TEntity">Aggregate root entity type.</typeparam>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class BaseRepository<TEntity>(DbContext context) : IBaseRepository<TEntity> where TEntity : class
{
    protected readonly DbContext Context = context;

    public async Task AddAsync(TEntity entity) => await Context.Set<TEntity>().AddAsync(entity);

    public async Task<TEntity?> FindByIdAsync(int id) => await Context.Set<TEntity>().FindAsync(id);

    public void Update(TEntity entity) => Context.Set<TEntity>().Update(entity);

    public void Remove(TEntity entity) => Context.Set<TEntity>().Remove(entity);

    public async Task<IEnumerable<TEntity>> ListAsync() => await Context.Set<TEntity>().ToListAsync();
}
