using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.ValueObjects;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Repositories;

namespace Navillus.Construction.Management.Platform.u202421413.Construction.Application.ACL;

/// <summary>
/// Implementation of the Construction context facade.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class ConstructionContextFacade(IProjectRepository projectRepository) : IConstructionContextFacade
{
    public async Task<(bool Exists, bool IsOperational)> FetchProjectOperationalStateAsync(int projectId)
    {
        var project = await projectRepository.FindByIdAsync(projectId);
        if (project is null) return (false, false);
        return (true, project.ProjectStatus == EProjectStatus.Operational);
    }
}
