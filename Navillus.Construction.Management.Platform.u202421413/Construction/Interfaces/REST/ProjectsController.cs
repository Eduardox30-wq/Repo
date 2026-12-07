using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Services;
using Navillus.Construction.Management.Platform.u202421413.Construction.Interfaces.REST.Resources;
using Navillus.Construction.Management.Platform.u202421413.Construction.Interfaces.REST.Transform;
using Swashbuckle.AspNetCore.Annotations;

namespace Navillus.Construction.Management.Platform.u202421413.Construction.Interfaces.REST;

/// <summary>
/// RESTful API controller exposing construction project operations.
/// </summary>
/// <remarks>Eduardo Martín Guillén Chávez</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Construction Project Endpoints")]
public class ProjectsController(IProjectQueryService projectQueryService) : ControllerBase
{
    /// <summary>
    /// Retrieves the complete list of stored construction projects.
    /// </summary>
    /// <returns>Collection of projects with computed operational status.</returns>
    [HttpGet]
    [SwaggerOperation(
        Summary = "Get all construction projects",
        Description = "Returns all stored construction projects with their runtime computed ProjectStatus and without audit fields.",
        OperationId = "GetAllProjects")]
    [SwaggerResponse(StatusCodes.Status200OK, "Projects retrieved successfully", typeof(IEnumerable<ProjectResource>))]
    public async Task<IActionResult> GetAllProjects()
    {
        var projects = await projectQueryService.HandleGetAllProjectsAsync();
        var resources = projects.Select(ProjectResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(resources);
    }
}
