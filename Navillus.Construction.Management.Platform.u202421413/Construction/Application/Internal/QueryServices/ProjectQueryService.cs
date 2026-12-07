using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.Aggregates;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Repositories;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Services;

namespace Navillus.Construction.Management.Platform.u202421413.Construction.Application.Internal.QueryServices;

/// <summary>
/// Application query service for Project read operations.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class ProjectQueryService(IProjectRepository projectRepository) : IProjectQueryService
{
    public async Task<IEnumerable<Project>> HandleGetAllProjectsAsync()
    {
        return await projectRepository.ListAsync();
    }

    public async Task<Project?> HandleGetProjectByIdAsync(int projectId)
    {
        return await projectRepository.FindByIdAsync(projectId);
    }
}
