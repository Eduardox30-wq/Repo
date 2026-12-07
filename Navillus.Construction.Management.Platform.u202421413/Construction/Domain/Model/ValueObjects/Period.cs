namespace Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.ValueObjects;

/// <summary>
/// Immutable Value Object representing an active date range for a construction project.
/// </summary>
/// <param name="StartDate">Inclusive start date/time in UTC.</param>
/// <param name="EndDate">Inclusive end date/time in UTC.</param>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public record Period(DateTime StartDate, DateTime EndDate)
{
    public Period() : this(DateTime.MinValue, DateTime.MinValue) { }

    public bool IsWithinPeriod(DateTime utcNow) => utcNow >= StartDate && utcNow <= EndDate;
}
