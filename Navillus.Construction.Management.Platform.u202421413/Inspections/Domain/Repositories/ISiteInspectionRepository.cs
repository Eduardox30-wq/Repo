using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Aggregates;
using Navillus.Construction.Management.Platform.u202421413.Shared.Domain.Repositories;

namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Repositories;

/// <summary>
/// Repository contract for SiteInspection aggregate persistence.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public interface ISiteInspectionRepository : IBaseRepository<SiteInspection>
{
}
