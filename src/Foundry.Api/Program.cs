using Microsoft.EntityFrameworkCore;

using Foundry.Infrastructure.Persistence;
using Foundry.Infrastructure.Persistence.Repositories;
using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Projects.CreateProject;
using Foundry.Application.Projects.GetProjects;

{
    var builder = WebApplication.CreateBuilder(args);

    var connectionString = builder.Configuration
        .GetConnectionString("FoundryDatabase")
            ?? throw new InvalidOperationException(
                "Connection string 'FoundryDatabase' is not found.");

    // DbContext configuration
    builder.Services.AddDbContext<FoundryDbContext>(options =>
    {
        options.UseSqlServer(connectionString);
    });

    // Repository registration
    builder.Services.AddScoped<IProjectRepository, ProjectRepository>();

    // Use case registration
    builder.Services.AddScoped<CreateProjectUseCase>();
    builder.Services.AddScoped<GetProjectsUseCase>();

    builder.Services.AddControllers();
    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
