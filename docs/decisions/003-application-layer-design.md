# ADR-003 — Application Layer Design

- **Status:** Accepted
- **Date:** 2026-11-24

## Context

Foundry requires an application layer responsible for orchestrating domain operations while remaining independent of presentation and infrastructure concerns.

The application layer must provide explicit contracts for application operations, support unit testing without external dependencies, and maintain a clear separation of responsibilities between the domain, application, infrastructure, and API layers.

Given the current project size, unnecessary architectural complexity and external dependencies should be avoided.

## Decision

### Use Case-Based Organization

Application operations will be implemented as dedicated use case classes rather than grouped into centralized application services.

Each use case will:

- Represent a specific application operation.
- Expose an explicit execution method.
- Receive its dependencies through constructor injection.
- Orchestrate domain operations and persistence.
- Return an application-level response when appropriate.

Use cases will be organized by feature and operation.

Example structure:

```text
Foundry.Application/
├── Abstractions/
│   └── Persistence/
│       └── IProjectRepository.cs
└── Projects/
    └── CreateProject/
        ├── CreateProjectRequest.cs
        ├── CreateProjectResponse.cs
        └── CreateProjectUseCase.cs
```

### Request and Response Contracts

Use cases will use explicit request and response DTOs where appropriate.

Simple DTOs will be implemented using C# positional records to reduce boilerplate and provide immutable properties after initialization.

Domain entities will not be directly exposed as application responses.

Mapping between domain entities and DTOs will be performed manually. External mapping libraries will not be introduced at this stage.

### Domain Responsibility

Domain entities remain responsible for enforcing their invariants and business rules.

The application layer must not duplicate domain validation logic.

Application-level argument guards may be introduced to protect public contracts, such as preventing null requests or dependencies.

### Persistence Abstractions

Persistence interfaces will be defined in the application layer and implemented in the infrastructure layer.

Use cases will depend on these interfaces rather than concrete repositories, database contexts, or ORM-specific components.

This follows the Dependency Inversion Principle and allows persistence implementations to be replaced independently of application logic.

Repository interfaces will expose operations according to actual application requirements. Generic repositories and speculative CRUD methods will not be introduced.

### Persistence and Transaction Management

For the initial implementation, repository write operations will handle persistence directly.

For example, the successful completion of `IProjectRepository.AddAsync()` guarantees that the entity has been persisted and that any database-generated identifier is available on the supplied entity instance.

An explicit Unit of Work abstraction will not be introduced at this stage.

This decision may be revisited when use cases require atomic operations involving multiple repositories or entities.

### Asynchronous Operations

Operations involving external I/O will use asynchronous methods.

Cancellation tokens will be accepted and propagated to underlying dependencies where applicable.

Exceptions will propagate to the caller unless the use case has a specific reason to handle them. Translation into HTTP responses will be handled by the API layer.

### Dependency Injection

Use cases and their dependencies will be registered using the native .NET dependency injection container.

MediatR or other mediator libraries will not be introduced at this stage.

A full CQRS architecture is not required.

### Testing

Application use cases will be tested using xUnit and Moq.

Unit tests will focus on application behavior, including:

- Response mapping.
- Interactions with dependencies.
- Invalid application inputs.
- Exception propagation.
- Cancellation token forwarding.
- Handling of persistence-generated values.

Domain invariants will primarily be tested in the domain test project.

Actual database behavior will be verified through integration tests.

## Alternatives Considered

### Centralized Application Services

Group related application operations into service classes.

This approach would reduce the number of classes but could lead to larger services with increasingly diverse responsibilities and dependencies.

Dedicated use cases were selected to provide clearer operation boundaries and more focused testing.

### Mediator-Based Architecture

Use a mediator library to dispatch requests to dedicated handlers.

This approach could provide benefits such as centralized pipelines and reduced coupling between callers and handlers.

However, it would introduce additional abstractions and dependencies that are not currently justified by the project's requirements.

### Explicit Unit of Work

Separate repository operations from transaction commitment.

This would provide greater control over transaction boundaries but introduce additional complexity before concrete requirements for multi-operation transactions exist.

## Consequences

### Positive

- Clear separation of application responsibilities.
- Explicit input and output contracts.
- Independent and focused unit testing.
- Reduced coupling between application and infrastructure.
- Minimal external dependencies.
- Predictable organization of application features.

### Negative

- Increased number of classes and files.
- Additional DTO definitions and manual mapping.
- Potential duplication across similar use cases.
- Limited transaction orchestration with the initial repository design.

## Future Considerations

The following approaches may be reconsidered if justified by concrete requirements:

- Explicit Unit of Work and transaction management.
- Shared application behaviors or execution pipelines.
- Dedicated validation mechanisms.
- Mediator-based request dispatching.
- Separate read and write models.

Architectural complexity should be introduced incrementally in response to actual requirements rather than anticipated needs.