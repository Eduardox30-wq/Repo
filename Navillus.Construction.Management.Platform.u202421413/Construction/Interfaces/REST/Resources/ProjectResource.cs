namespace Navillus.Construction.Management.Platform.u202421413.Construction.Interfaces.REST.Resources;

/// <summary>
/// REST response resource representing a construction project without audit fields.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public record ProjectResource(
    int Id,
    string Code,
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    string ProjectStatus,
    int? LastInspectionId,
    bool IsReadyForWork);
