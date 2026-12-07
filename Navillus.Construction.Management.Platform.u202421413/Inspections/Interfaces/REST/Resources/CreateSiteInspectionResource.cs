using System.ComponentModel.DataAnnotations;

namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Interfaces.REST.Resources;

/// <summary>
/// REST request payload for registering a new site inspection.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public record CreateSiteInspectionResource(
    [Required] int ProjectId,
    [Required] string InspectorCode,
    [Required] decimal SafetyScore,
    [Required] string InspectionStatus,
    [Required] string InspectedAt);
