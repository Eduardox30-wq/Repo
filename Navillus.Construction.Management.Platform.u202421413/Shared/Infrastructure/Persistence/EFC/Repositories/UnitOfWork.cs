using Microsoft.EntityFrameworkCore;
using Navillus.Construction.Management.Platform.u202421413.Shared.Domain.Repositories;

namespace Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Unit of Work implementation managing Entity Framework Core persistence and atomic transactions.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class UnitOfWork(DbContext context) : IUnitOfWork
{
    public async Task CompleteAsync() => await context.SaveChangesAsync();

    public async Task ExecuteInTransactionAsync(Func<Task> action)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            await action();
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
