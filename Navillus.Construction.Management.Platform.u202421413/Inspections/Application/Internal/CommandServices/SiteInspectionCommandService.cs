using Cortex.Mediator;
using Microsoft.Extensions.Localization;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.Events;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Application.Internal.OutboundServices.ACL;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Aggregates;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Commands;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Repositories;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Services;
using Navillus.Construction.Management.Platform.u202421413.Shared.Domain.Repositories;
using Navillus.Construction.Management.Platform.u202421413.Shared.Resources;

namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Application.Internal.CommandServices;

/// <summary>
/// Application command service orchestrating validation, ACL checks, persistence, and event publishing.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class SiteInspectionCommandService(
    ISiteInspectionRepository siteInspectionRepository,
    IExternalConstructionService externalConstructionService,
    IUnitOfWork unitOfWork,
    IMediator mediator,
    IStringLocalizer<SharedResource> localizer) : ISiteInspectionCommandService
{
    public async Task<SiteInspection> Handle(CreateSiteInspectionCommand command)
    {
        if (command.InspectedAt > DateTime.UtcNow)
            throw new ArgumentException(localizer["InspectedAtFuture"].Value);

        var (exists, isOperational) = await externalConstructionService.CheckProjectOperationalStatusAsync(command.ProjectId);
        if (!exists)
            throw new KeyNotFoundException(localizer["ProjectNotFound"].Value);

        if (!isOperational)
            throw new InvalidOperationException(localizer["ProjectOutOfService"].Value);

        var inspection = new SiteInspection(command);
        await siteInspectionRepository.AddAsync(inspection);
        await unitOfWork.CompleteAsync();

        await mediator.PublishAsync(new SiteInspectionProcessedEvent(
            inspection.ProjectId,
            inspection.Id,
            inspection.InspectedAt));

        return inspection;
    }
}
