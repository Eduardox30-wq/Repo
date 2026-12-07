using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;

namespace Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Interfaces.ASP.Configuration;

/// <summary>
/// ASP.NET Core route convention enforcing lowercase kebab-case URLs.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
public class KebabCaseRouteNamingConvention : IControllerModelConvention
{
    private static AttributeRouteModel? ReplaceControllerTemplate(SelectorModel selector, string name)
    {
        return selector.AttributeRouteModel != null
            ? new AttributeRouteModel
            {
                Template = selector.AttributeRouteModel.Template?.Replace("[controller]", name.ToKebabCase())
            }
            : null;
    }

    public void Apply(ControllerModel controller)
    {
        foreach (var selector in controller.Selectors)
            selector.AttributeRouteModel = ReplaceControllerTemplate(selector, controller.ControllerName);

        foreach (var selector in controller.Actions.SelectMany(a => a.Selectors))
            selector.AttributeRouteModel = ReplaceControllerTemplate(selector, controller.ControllerName);
    }
}
