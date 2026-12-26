using Foundry.Api.Authentication;
using Foundry.Api.ExceptionHandlers;
using Foundry.Api.Mcp;
using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Projects.ArchiveState;
using Foundry.Application.Projects.CreateProject;
using Foundry.Application.Projects.DeleteProject;
using Foundry.Application.Projects.GetProjects;
using Foundry.Application.Projects.GetProjectById;
using Foundry.Application.Projects.UpdateProject;
using Foundry.Application.WorkItems;
using Foundry.Infrastructure.Identity;
using Foundry.Infrastructure.Persistence;
using Foundry.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json.Serialization;

{
    var setOwnerPassword = args is ["owner", "set-password"];
    var builder = WebApplication.CreateBuilder(setOwnerPassword ? [] : args);

    // DbContext configuration
    builder.Services.AddDbContext<FoundryDbContext>((serviceProvider, options) =>
    {
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var connectionString = configuration.GetConnectionString("FoundryDatabase")
            ?? throw new InvalidOperationException("Connection string 'FoundryDatabase' not found");
        options.UseSqlServer(connectionString);
    });

    builder.Services.AddIdentityCore<IdentityUser>(options =>
    {
        options.Password.RequiredLength = 15;
        options.Password.RequiredUniqueChars = 1;
        options.Password.RequireDigit = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
        .AddEntityFrameworkStores<FoundryDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();
    builder.Services.AddSingleton(TimeProvider.System);
    builder.Services.AddScoped<OwnerSessionStore>();
    builder.Services.AddScoped<OwnerAuthentication>();
    builder.Services.AddAuthentication(OwnerAuthenticationHandler.SchemeName)
        .AddScheme<AuthenticationSchemeOptions, OwnerAuthenticationHandler>(
            OwnerAuthenticationHandler.SchemeName, options =>
            {
                options.ForwardDefaultSelector = context =>
                    context.GetEndpoint()?.Metadata.GetMetadata<IAuthorizeData>()?.Policy
                        == TransportProbeAuthenticationHandler.SchemeName
                            ? TransportProbeAuthenticationHandler.SchemeName
                            : null;
            })
        .AddScheme<AuthenticationSchemeOptions, TransportProbeAuthenticationHandler>(
            TransportProbeAuthenticationHandler.SchemeName, _ => { });
    builder.Services.AddAuthorizationBuilder()
        .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
        .AddPolicy(TransportProbeAuthenticationHandler.SchemeName, policy => policy
            .AddAuthenticationSchemes(TransportProbeAuthenticationHandler.SchemeName)
            .RequireAuthenticatedUser());
    builder.Services.AddSingleton(services => TransportProbeCredential.Load(
        services.GetRequiredService<IConfiguration>(), services.GetRequiredService<IHostEnvironment>()));
    builder.Services.AddMcpServer(options =>
        {
            options.ServerInfo = new() { Name = "foundry-transport-probe", Version = "0.1.0" };
        })
        .WithHttpTransport()
        .WithTools<TransportProbe>();
    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.AddFixedWindowLimiter("owner-login", limiter =>
        {
            limiter.PermitLimit = 10;
            limiter.Window = TimeSpan.FromMinutes(1);
        });
    });

    builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    {
        var clientOrigin = builder.Configuration["Client:Origin"];
        if (clientOrigin is null)
            return;

        if (!Uri.TryCreate(clientOrigin, UriKind.Absolute, out var address) ||
            address.Scheme != Uri.UriSchemeHttps ||
            !string.Equals(clientOrigin, address.GetLeftPart(UriPartial.Authority), StringComparison.Ordinal))
            throw new InvalidOperationException("Client:Origin must be an HTTPS origin without a path or trailing slash.");

        policy.WithOrigins(clientOrigin)
            .WithMethods("GET", "POST", "PUT", "DELETE")
            .WithHeaders("Authorization", "Content-Type");
    }));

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

    var isValidation = app.Environment.IsEnvironment("Validation");
    var expectedInstanceId = app.Configuration["DatabaseIdentity:InstanceId"];
    var expectedActivationId = app.Configuration["DatabaseIdentity:ActivationId"];
    if (isValidation || expectedInstanceId is not null || expectedActivationId is not null)
    {
        if (!isValidation)
            throw new InvalidOperationException("Database identity settings require the Validation environment.");

        if (!Guid.TryParse(expectedInstanceId, out var instanceId)
            || instanceId == Guid.Empty
            || !Guid.TryParse(expectedActivationId, out var activationId)
            || activationId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Validation requires non-empty DatabaseIdentity:InstanceId and DatabaseIdentity:ActivationId GUIDs.");
        }

        await using var scope = app.Services.CreateAsyncScope();
        await DatabaseIdentity.VerifyAsync(
            scope.ServiceProvider.GetRequiredService<FoundryDbContext>(),
            app.Environment.EnvironmentName,
            instanceId,
            activationId,
            app.Lifetime.ApplicationStopping);
    }

    if (setOwnerPassword)
        return await OwnerAccountCommand.SetPasswordAsync(app.Services);

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi().AllowAnonymous();
    }

    app.UseExceptionHandler();

    app.UseHttpsRedirection();

    app.UseCors();
    app.Use(async (context, next) =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.Headers.CacheControl = "no-store";
            if (!app.Environment.IsDevelopment() && !context.Request.IsHttps)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }
        }
        await next(context);
    });
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseRateLimiter();

    app.MapControllers();
    if (app.Configuration.GetValue<bool>("McpTransportProbe:Enabled"))
    {
        _ = app.Services.GetRequiredService<TransportProbeCredential>();
        app.MapMcp(TransportProbe.Path).RequireAuthorization(TransportProbeAuthenticationHandler.SchemeName);
    }

    app.Run();
    return 0;
}

public partial class Program { }
