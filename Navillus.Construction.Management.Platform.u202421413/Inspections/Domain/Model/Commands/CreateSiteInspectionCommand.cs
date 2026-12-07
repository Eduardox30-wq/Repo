using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.ValueObjects;

namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Commands;

/// <summary>
/// Command encapsulating validated data to register a new site inspection.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public record CreateSiteInspectionCommand(
    int ProjectId,
    string InspectorCode,
    decimal SafetyScore,
    EInspectionStatus InspectionStatus,
    DateTime InspectedAt);
