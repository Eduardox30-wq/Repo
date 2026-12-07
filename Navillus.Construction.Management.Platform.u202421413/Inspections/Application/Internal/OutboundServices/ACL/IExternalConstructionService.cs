namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Application.Internal.OutboundServices.ACL;

/// <summary>
/// Anti-Corruption Layer (ACL) interface decoupling Inspections from Construction bounded context.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public interface IExternalConstructionService
{
    Task<(bool Exists, bool IsOperational)> CheckProjectOperationalStatusAsync(int projectId);
}
