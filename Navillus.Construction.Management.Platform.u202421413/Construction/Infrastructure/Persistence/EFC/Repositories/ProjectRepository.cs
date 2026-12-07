using Microsoft.EntityFrameworkCore;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.Aggregates;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Repositories;
using Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Navillus.Construction.Management.Platform.u202421413.Construction.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Entity Framework Core repository implementation for Project aggregate.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class ProjectRepository(DbContext context) : BaseRepository<Project>(context), IProjectRepository
{
    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await Context.Set<Project>().AnyAsync(p => p.Id == id);
    }
}
