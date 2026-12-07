using System.ComponentModel.DataAnnotations.Schema;
using EntityFrameworkCore.CreatedUpdatedDate.Contracts;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Commands;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.ValueObjects;

namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Aggregates;

/// <summary>
/// Aggregate Root representing a field safety and quality site inspection.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class SiteInspection : IEntityWithCreatedUpdatedDate
{
    public int Id { get; private set; }
    public int ProjectId { get; private set; }
    public string InspectorCode { get; private set; } = string.Empty;
    public decimal SafetyScore { get; private set; }
    public EInspectionStatus InspectionStatus { get; private set; }
    public DateTime InspectedAt { get; private set; }

    [Column("created_at")]
    public DateTimeOffset? CreatedDate { get; set; }

    [Column("updated_at")]
    public DateTimeOffset? UpdatedDate { get; set; }

    protected SiteInspection() { }

    public SiteInspection(CreateSiteInspectionCommand command)
    {
        ProjectId = command.ProjectId;
        InspectorCode = command.InspectorCode;
        SafetyScore = command.SafetyScore;
        InspectionStatus = command.InspectionStatus;
        InspectedAt = command.InspectedAt;
    }
}
