using System.Globalization;
using Microsoft.Extensions.Localization;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.Commands;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Model.ValueObjects;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Interfaces.REST.Resources;
using Navillus.Construction.Management.Platform.u202421413.Shared.Resources;

namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Interfaces.REST.Transform;

/// <summary>
/// Assembler converting CreateSiteInspectionResource into CreateSiteInspectionCommand with strict format parsing.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public static class CreateSiteInspectionCommandFromResourceAssembler
{
    private const string StrictDateFormat = "yyyy-MM-dd HH:mm:ss";

    public static CreateSiteInspectionCommand ToCommandFromResource(
        CreateSiteInspectionResource resource,
        IStringLocalizer<SharedResource> localizer)
    {
        if (!DateTime.TryParseExact(
                resource.InspectedAt,
                StrictDateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out var inspectedAt))
        {
            throw new ArgumentException(localizer["InvalidInspectedAtFormat"].Value);
        }

        if (!Enum.TryParse<EInspectionStatus>(resource.InspectionStatus, ignoreCase: false, out var status)
            || !Enum.IsDefined(typeof(EInspectionStatus), status))
        {
            throw new ArgumentException(localizer["InvalidInspectionStatus"].Value);
        }

        return new CreateSiteInspectionCommand(
            resource.ProjectId,
            resource.InspectorCode,
            resource.SafetyScore,
            status,
            inspectedAt);
    }
}
