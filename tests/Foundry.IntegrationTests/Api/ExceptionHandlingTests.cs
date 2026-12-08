
using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Moq;

using Foundry.Application.Abstractions.Persistence;
using Foundry.Application.Exceptions;
using Foundry.Domain.Exceptions;
using Foundry.Domain.Models;

namespace Foundry.IntegrationTests.Api;

public class ExceptionHandlingTests
{
    [Theory]
    [InlineData(true, "name")]
    [InlineData(false, "statusFilter")]
    [InlineData(true, null)]
    [InlineData(false, null)]
    public async Task CreateProject_WhenValidationExceptionOccurs_ReturnsBadRequest(
        bool isDomainException,
        string? paramName)
    {
        // Arrange
        const string message = "Validation error.";

        ArgumentException exception = isDomainException
            ? paramName is null
                ? new DomainValidationException(message)
                : new DomainValidationException(message, paramName)
            : paramName is null
                ? new ApplicationValidationException(message)
                : new ApplicationValidationException(message, paramName);

        var repositoryMock = CreateRepositoryMock(exception);

        using var factory = new WebApplicationFactory<Program>();
        using var customFactory = ConfigureFactory(factory, repositoryMock);
        using var client = CreateClient(customFactory);

        var request = new
        {
            Name = "Foundry",
            Description = "Personal project manager",
            Category = "Web"
        };

        // Act
        using var response = await client.PostAsJsonAsync(
            "/api/projects", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        var body = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.NotNull(body);
        Assert.Equal(400, body.Status);
        Assert.Equal("Validation failed", body.Title);

        var expectedKey = paramName ?? string.Empty;

        Assert.Single(body.Errors);
        Assert.Contains(expectedKey, body.Errors.Keys);

        var error = Assert.Single(body.Errors[expectedKey]);
        Assert.Contains(message, error);

        repositoryMock.Verify(
            r => r.AddAsync(
                It.IsAny<Project>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        repositoryMock.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(typeof(ArgumentException))]
    [InlineData(typeof(ArgumentNullException))]
    [InlineData(typeof(InvalidOperationException))]
    [InlineData(typeof(Exception))]
    public async Task CreateProject_WhenUnexpectedExceptionOccurs_ReturnsInternalServerError(
        Type exceptionType)
    {
        // Arrange
        const string internalMessage =
            "Sensitive internal exception information.";

        Exception exception = exceptionType == typeof(ArgumentException)
            ? new ArgumentException(internalMessage)
            : exceptionType == typeof(ArgumentNullException)
                ? new ArgumentNullException("dependency", internalMessage)
                : exceptionType == typeof(InvalidOperationException)
                    ? new InvalidOperationException(internalMessage)
                    : new Exception(internalMessage);

        var repositoryMock = CreateRepositoryMock(exception);

        using var factory = new WebApplicationFactory<Program>();
        using var customFactory = ConfigureFactory(factory, repositoryMock);
        using var client = CreateClient(customFactory);

        var request = new
        {
            Name = "Foundry",
            Description = "Personal project manager",
            Category = "Web"
        };

        // Act
        using var response = await client.PostAsJsonAsync(
            "/api/projects", request);

        // Assert
        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        var body = await response.Content
            .ReadFromJsonAsync<ProblemDetails>();

        Assert.NotNull(body);
        Assert.Equal(500, body.Status);
        Assert.False(string.IsNullOrWhiteSpace(body.Title));

        var rawBody = await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain(internalMessage, rawBody);
        Assert.DoesNotContain(exceptionType.FullName!, rawBody);
        Assert.DoesNotContain("stackTrace", rawBody,
            StringComparison.OrdinalIgnoreCase);

        repositoryMock.Verify(
            r => r.AddAsync(
                It.IsAny<Project>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        repositoryMock.VerifyNoOtherCalls();
    }

    private static Mock<IProjectRepository> CreateRepositoryMock(
        Exception exception)
    {
        var mock = new Mock<IProjectRepository>(MockBehavior.Strict);

        mock.Setup(r => r.AddAsync(
                It.IsAny<Project>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        return mock;
    }

    private static WebApplicationFactory<Program> ConfigureFactory(
        WebApplicationFactory<Program> factory,
        Mock<IProjectRepository> repositoryMock)
    {
        return factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");

            builder.ConfigureTestServices(services =>
            {
                TestOwnerAuthentication.Register(services);
                services.RemoveAll<IProjectRepository>();

                services.AddScoped<IProjectRepository>(
                    _ => repositoryMock.Object);
            });
        });
    }

    private static HttpClient CreateClient(
        WebApplicationFactory<Program> factory)
    {
        var client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });

        client.DefaultRequestHeaders.Accept.ParseAdd(
            "application/problem+json");

        return client;
    }
}
