namespace Navillus.Construction.Management.Platform.u202421413.Shared.Domain.Repositories;

/// <summary>
/// Unit of Work contract for atomic database transactions.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public interface IUnitOfWork
{
    Task CompleteAsync();
    Task ExecuteInTransactionAsync(Func<Task> action);
}
