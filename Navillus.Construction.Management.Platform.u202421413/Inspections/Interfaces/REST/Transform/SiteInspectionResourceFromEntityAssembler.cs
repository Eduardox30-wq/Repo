using System.Globalization;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Aggregates;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Interfaces.REST.Resources;

namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Interfaces.REST.Transform;

/// <summary>
/// Assembler transforming SiteInspection aggregate into SiteInspectionResource DTO.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public static class SiteInspectionResourceFromEntityAssembler
{
    public static SiteInspectionResource ToResourceFromEntity(SiteInspection entity)
    {
        return new SiteInspectionResource(
            entity.Id,
            entity.ProjectId,
            entity.InspectorCode,
            entity.SafetyScore,
            entity.InspectionStatus.ToString(),
            entity.InspectedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
    }
}
