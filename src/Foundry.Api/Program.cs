using Foundry.Api.ExceptionHandlers;
using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Projects.ArchiveState;
using Foundry.Application.Projects.CreateProject;
using Foundry.Application.Projects.DeleteProject;
using Foundry.Application.Projects.GetProjects;
using Foundry.Application.Projects.GetProjectById;
using Foundry.Application.Projects.UpdateProject;
using Foundry.Application.WorkItems;
using Foundry.Infrastructure.Persistence;
using Foundry.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

{
    var builder = WebApplication.CreateBuilder(args);

    // DbContext configuration
    builder.Services.AddDbContext<FoundryDbContext>((serviceProvider, options) =>
    {
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var connectionString = configuration.GetConnectionString("FoundryDatabase")
            ?? throw new InvalidOperationException("Connection string 'FoundryDatabase' not found");
        options.UseSqlServer(configuration.GetConnectionString("FoundryDatabase"));
    });

    // Repository registration
    builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
    builder.Services.AddScoped<IWorkItemRepository, WorkItemRepository>();

    // Use case registration
    builder.Services.AddScoped<CreateProjectUseCase>();
    builder.Services.AddScoped<GetProjectsUseCase>();
    builder.Services.AddScoped<GetProjectByIdUseCase>();
    builder.Services.AddScoped<UpdateProjectUseCase>();
    builder.Services.AddScoped<ArchiveProjectUseCase>();
    builder.Services.AddScoped<RestoreProjectUseCase>();
    builder.Services.AddScoped<DeleteProjectUseCase>();
    builder.Services.AddScoped<GetWorkItemsUseCase>();
    builder.Services.AddScoped<GetWorkItemUseCase>();
    builder.Services.AddScoped<CreateWorkItemUseCase>();
    builder.Services.AddScoped<UpdateWorkItemUseCase>();
    builder.Services.AddScoped<DeleteWorkItemUseCase>();

    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(
                new JsonStringEnumConverter(allowIntegerValues: false));
        });

    builder.Services.ConfigureHttpJsonOptions(options =>
    {
        options.SerializerOptions.Converters.Add(
            new JsonStringEnumConverter(allowIntegerValues: false));
    });

    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseExceptionHandler();

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}

public partial class Program { }
