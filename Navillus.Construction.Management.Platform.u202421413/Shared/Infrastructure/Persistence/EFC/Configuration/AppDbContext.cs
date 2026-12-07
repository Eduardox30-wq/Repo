using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.Aggregates;
using Navillus.Construction.Management.Platform.u202421413.Construction.Infrastructure.Persistence.EFC.Configuration.Extensions;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Aggregates;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Infrastructure.Persistence.EFC.Configuration.Extensions;
using Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
/// Main Entity Framework Core database context for the navillus schema.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<SiteInspection> SiteInspections => Set<SiteInspection>();

    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(builder);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConstructionConfiguration();
        builder.ApplyInspectionsConfiguration();
        builder.UseSnakeCaseWithPluralizedTableNamingConvention();
    }
}
