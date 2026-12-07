using Navillus.Construction.Management.Platform.u202421413.Construction.Application.ACL;

namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Application.Internal.OutboundServices.ACL;

/// <summary>
/// Anti-Corruption Layer implementation querying Construction context facade.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class ExternalConstructionService(IConstructionContextFacade constructionContextFacade)
    : IExternalConstructionService
{
    public async Task<(bool Exists, bool IsOperational)> CheckProjectOperationalStatusAsync(int projectId)
    {
        return await constructionContextFacade.FetchProjectOperationalStateAsync(projectId);
    }
}
