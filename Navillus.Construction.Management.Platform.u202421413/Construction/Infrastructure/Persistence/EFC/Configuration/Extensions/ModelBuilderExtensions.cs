using Microsoft.EntityFrameworkCore;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.Aggregates;

namespace Navillus.Construction.Management.Platform.u202421413.Construction.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
/// Fluent API entity mapping configuration for the Construction bounded context.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public static class ModelBuilderExtensions
{
    public static void ApplyConstructionConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Project>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(p => p.Code).IsRequired().HasMaxLength(50);
            entity.HasIndex(p => p.Code).IsUnique();
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.LastInspectionId).IsRequired(false);
            entity.Ignore(p => p.LastInspectionStatus);
            entity.Ignore(p => p.ProjectStatus);

            entity.OwnsOne(p => p.ActivePeriod, period =>
            {
                period.WithOwner().HasForeignKey("Id");
                period.Property(ap => ap.StartDate).HasColumnName("start_date").IsRequired();
                period.Property(ap => ap.EndDate).HasColumnName("end_date").IsRequired();
            });
        });
    }
}
