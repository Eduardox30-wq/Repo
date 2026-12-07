using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.Aggregates;
using Navillus.Construction.Management.Platform.u202421413.Shared.Domain.Repositories;

namespace Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Repositories;

/// <summary>
/// Repository contract for Project aggregate persistence.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public interface IProjectRepository : IBaseRepository<Project>
{
    Task<bool> ExistsByIdAsync(int id);
}
