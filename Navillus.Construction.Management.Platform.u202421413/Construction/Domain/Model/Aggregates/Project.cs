using System.ComponentModel.DataAnnotations.Schema;
using EntityFrameworkCore.CreatedUpdatedDate.Contracts;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.ValueObjects;

namespace Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.Aggregates;

/// <summary>
/// Aggregate Root representing a construction project in Navillus Contracting.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class Project : IEntityWithCreatedUpdatedDate
{
    public int Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public Period ActivePeriod { get; private set; } = new();
    public int? LastInspectionId { get; private set; }
    public int? LastInspectionStatus { get; private set; }

    [Column("created_at")]
    public DateTimeOffset? CreatedDate { get; set; }

    [Column("updated_at")]
    public DateTimeOffset? UpdatedDate { get; set; }

    /// <summary>
    /// Computed runtime domain invariant indicating whether the project is currently operational.
    /// </summary>
    [NotMapped]
    public EProjectStatus ProjectStatus =>
        ActivePeriod.IsWithinPeriod(DateTime.UtcNow)
            ? EProjectStatus.Operational
            : EProjectStatus.OutOfService;

    protected Project() { }

    public Project(string code, string name, Period activePeriod)
    {
        Code = code;
        Name = name;
        ActivePeriod = activePeriod;
        LastInspectionId = null;
    }

    public Project(int id, string code, string name, DateTime startDate, DateTime endDate)
    {
        Id = id;
        Code = code;
        Name = name;
        ActivePeriod = new Period(startDate, endDate);
        LastInspectionId = null;
    }

    /// <summary>
    /// Registers the latest processed site inspection identifier on the project.
    /// </summary>
    /// <param name="inspectionId">Processed inspection identifier.</param>
    public void AssignLastInspection(int inspectionId)
    {
        LastInspectionId = inspectionId;
    }

    /// <summary>
    /// Determines whether the project is ready for field work operations.
    /// </summary>
    /// <returns>True only when within active period and last inspection is PASSED; otherwise false.</returns>
    public bool IsReadyForWork()
    {
        if (LastInspectionId is null) return false;
        if (ProjectStatus != EProjectStatus.Operational) return false;
        return LastInspectionStatus == 0;
    }
}
