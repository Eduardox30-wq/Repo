namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Interfaces.REST.Resources;

/// <summary>
/// REST response resource representing a created site inspection without audit fields.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public record SiteInspectionResource(
    int Id,
    int ProjectId,
    string InspectorCode,
    decimal SafetyScore,
    string InspectionStatus,
    string InspectedAt);
