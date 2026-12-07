using Cortex.Mediator.Notifications;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.Events;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Repositories;
using Navillus.Construction.Management.Platform.u202421413.Shared.Domain.Repositories;

namespace Navillus.Construction.Management.Platform.u202421413.Construction.Application.Internal.EventHandlers;

/// <summary>
/// Idempotent event handler updating Project.LastInspectionId inside an atomic database transaction.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class SiteInspectionProcessedEventHandler(
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork) : INotificationHandler<SiteInspectionProcessedEvent>
{
    public async Task Handle(SiteInspectionProcessedEvent notification, CancellationToken cancellationToken)
    {
        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var project = await projectRepository.FindByIdAsync(notification.ProjectId);
            if (project is null) return;

            if (project.LastInspectionId == notification.InspectionId) return;

            project.AssignLastInspection(notification.InspectionId);
            projectRepository.Update(project);
        });
    }
}

public interface INotificationHandler<T>
{
}
