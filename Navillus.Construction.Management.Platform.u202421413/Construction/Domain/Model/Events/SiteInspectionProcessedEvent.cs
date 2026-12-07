using Navillus.Construction.Management.Platform.u202421413.Shared.Domain.Model.Events;

namespace Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.Events;

/// <summary>
/// Integration event emitted when a site inspection is successfully persisted.
/// </summary>
/// <param name="ProjectId">Target construction project identifier.</param>
/// <param name="InspectionId">Generated site inspection identifier.</param>
/// <param name="InspectedAt">UTC timestamp when the inspection occurred.</param>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public record SiteInspectionProcessedEvent(int ProjectId, int InspectionId, DateTime InspectedAt) : IEvent;
