using Microsoft.EntityFrameworkCore;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Aggregates;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Repositories;
using Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Entity Framework Core repository implementation for SiteInspection aggregate.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class SiteInspectionRepository(DbContext context)
    : BaseRepository<SiteInspection>(context), ISiteInspectionRepository
{
}
