using System.Globalization;
using System.Reflection;
using Cortex.Mediator.DependencyInjection;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Navillus.Construction.Management.Platform.u202421413.Construction.Application.ACL;
using Navillus.Construction.Management.Platform.u202421413.Construction.Application.Internal.QueryServices;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Model.Aggregates;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Repositories;
using Navillus.Construction.Management.Platform.u202421413.Construction.Domain.Services;
using Navillus.Construction.Management.Platform.u202421413.Construction.Infrastructure.Persistence.EFC.Repositories;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Application.Internal.CommandServices;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Application.Internal.OutboundServices.ACL;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Repositories;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Domain.Services;
using Navillus.Construction.Management.Platform.u202421413.Inspections.Infrastructure.Persistence.EFC.Repositories;
using Navillus.Construction.Management.Platform.u202421413.Shared.Domain.Repositories;
using Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Interfaces.ASP.Configuration;
using Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Persistence.EFC.Configuration;
using Navillus.Construction.Management.Platform.u202421413.Shared.Infrastructure.Persistence.EFC.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLocalization();

builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new KebabCaseRouteNamingConvention());
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySQL(connectionString)
           .UseAsyncSeeding(async (context, _, cancellationToken) =>
           {
               var projectsSet = context.Set<Project>();
               if (!await projectsSet.AnyAsync(cancellationToken))
               {
                   var initialProjects = new List<Project>
                   {
                       new(1, "NY-PROJ-001", "Hudson Yards East Tower",
                           new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                           new DateTime(2028, 12, 31, 23, 59, 59, DateTimeKind.Utc)),
                       new(2, "NY-PROJ-002", "Brooklyn Navy Yard Pier",
                           new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Utc),
                           new DateTime(2029, 6, 30, 23, 59, 59, DateTimeKind.Utc)),
                       new(3, "NY-PROJ-003", "Queens Midtown Concrete Works",
                           new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                           new DateTime(2028, 10, 15, 23, 59, 59, DateTimeKind.Utc)),
                       new(4, "NY-PROJ-004", "Manhattan Central Transit Hub",
                           new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc),
                           new DateTime(2030, 5, 10, 23, 59, 59, DateTimeKind.Utc)),
                       new(5, "NY-PROJ-005", "FDR Drive Infrastructure Renewal",
                           new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                           new DateTime(2031, 7, 1, 23, 59, 59, DateTimeKind.Utc))
                   };

                   await projectsSet.AddRangeAsync(initialProjects, cancellationToken);
                   await context.SaveChangesAsync(cancellationToken);
               }
           });
});

builder.Services.AddScoped<DbContext, AppDbContext>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectQueryService, ProjectQueryService>();
builder.Services.AddScoped<IConstructionContextFacade, ConstructionContextFacade>();

builder.Services.AddScoped<ISiteInspectionRepository, SiteInspectionRepository>();
builder.Services.AddScoped<ISiteInspectionCommandService, SiteInspectionCommandService>();
builder.Services.AddScoped<IExternalConstructionService, ExternalConstructionService>();

builder.Services.AddCortexMediator(
    configuration: builder.Configuration,
    handlerAssemblyMarkerTypes: [typeof(Program)],
    configure: options =>
    {
        options.AddDefaultBehaviors();
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Navillus Construction Management Platform API",
        Version = "v1",
        Description = "RESTful API for Navillus Contracting operational site monitoring and quality/safety inspections."
    });
    options.EnableAnnotations();

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

var supportedCultures = new[]
{
    new CultureInfo("en"),
    new CultureInfo("en-US"),
    new CultureInfo("es"),
    new CultureInfo("es-PE")
};

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
