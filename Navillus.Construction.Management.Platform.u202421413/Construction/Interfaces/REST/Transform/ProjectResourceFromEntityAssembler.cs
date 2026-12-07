using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.Aggregates;
using Navillus.Construction.Management.Platform.u202421413.Construction.Interfaces.REST.Resources;

namespace Navillus.Construction.Management.Platform.u202421413.Construction.Interfaces.REST.Transform;

/// <summary>
/// Assembler transforming Project domain aggregates into REST ProjectResource DTOs.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public static class ProjectResourceFromEntityAssembler
{
    public static ProjectResource ToResourceFromEntity(Project entity)
    {
        return new ProjectResource(
            entity.Id,
            entity.Code,
            entity.Name,
            entity.ActivePeriod.StartDate,
            entity.ActivePeriod.EndDate,
            entity.ProjectStatus.ToString(),
            entity.LastInspectionId,
            entity.IsReadyForWork());
    }
}
