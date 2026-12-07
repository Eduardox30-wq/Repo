using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Aggregates;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Commands;

namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Services;

/// <summary>
/// Command service contract for registering site inspections.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public interface ISiteInspectionCommandService
{
    Task<SiteInspection> Handle(CreateSiteInspectionCommand command);
}
