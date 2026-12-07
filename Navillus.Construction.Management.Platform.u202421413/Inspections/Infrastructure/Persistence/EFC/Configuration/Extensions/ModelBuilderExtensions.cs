using Microsoft.EntityFrameworkCore;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Aggregates;

namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
/// Fluent API entity mapping configuration for the Inspections bounded context.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public static class ModelBuilderExtensions
{
    public static void ApplyInspectionsConfiguration(this ModelBuilder builder)
    {
        builder.Entity<SiteInspection>(entity =>
        {
            entity.HasKey(si => si.Id);
            entity.Property(si => si.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(si => si.ProjectId).IsRequired();
            entity.Property(si => si.InspectorCode).IsRequired().HasMaxLength(50);
            entity.Property(si => si.SafetyScore).IsRequired().HasPrecision(5, 2);
            entity.Property(si => si.InspectionStatus).IsRequired().HasConversion<string>().HasMaxLength(20);
            entity.Property(si => si.InspectedAt).IsRequired();
        });
    }
}
