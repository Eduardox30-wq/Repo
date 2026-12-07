using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.Aggregates;

namespace Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Services;

/// <summary>
/// Query service contract for retrieving construction projects.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public interface IProjectQueryService
{
    Task<IEnumerable<Project>> HandleGetAllProjectsAsync();
    Task<Project?> HandleGetProjectByIdAsync(int projectId);
}
