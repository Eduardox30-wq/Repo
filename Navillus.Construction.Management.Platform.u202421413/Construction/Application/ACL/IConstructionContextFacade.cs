namespace Navillus.Construction.Management.Platform.u202421413.Construction.Application.ACL;

/// <summary>
/// Facade exposing Construction bounded context queries to external bounded contexts.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public interface IConstructionContextFacade
{
    Task<(bool Exists, bool IsOperational)> FetchProjectOperationalStateAsync(int projectId);
}
