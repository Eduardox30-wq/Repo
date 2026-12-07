using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Services;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Interfaces.REST.Resources;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Interfaces.REST.Transform;
using Navillus.Construction.Management.Platform.u202421413.Shared.Resources;
using Swashbuckle.AspNetCore.Annotations;

namespace Navillus.Construction.Management.Platform.u202421413.Inspections.Interfaces.REST;

/// <summary>
/// RESTful API controller exposing field site inspection registration endpoints.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Site Inspection Endpoints")]
public class SiteInspectionsController(
    ISiteInspectionCommandService siteInspectionCommandService,
    IStringLocalizer<SharedResource> localizer) : ControllerBase
{
    /// <summary>
    /// Registers a new safety and quality site inspection for an operational project.
    /// </summary>
    /// <param name="resource">Site inspection payload.</param>
    /// <returns>Created site inspection with generated identifier.</returns>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Register a new site inspection",
        Description = "Validates project operational state via ACL, persists the site inspection, and publishes SiteInspectionProcessedEvent.",
        OperationId = "CreateSiteInspection")]
    [SwaggerResponse(StatusCodes.Status201Created, "Site inspection created successfully", typeof(SiteInspectionResource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Validation failed or project is out of service")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Referenced project not found")]
    public async Task<IActionResult> CreateSiteInspection([FromBody] CreateSiteInspectionResource resource)
    {
        try
        {
            var command = CreateSiteInspectionCommandFromResourceAssembler.ToCommandFromResource(resource, localizer);
            var inspection = await siteInspectionCommandService.Handle(command);
            var inspectionResource = SiteInspectionResourceFromEntityAssembler.ToResourceFromEntity(inspection);
            return StatusCode(StatusCodes.Status201Created, inspectionResource);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
