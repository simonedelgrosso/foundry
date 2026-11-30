# ADR-003 — Application Layer Design

- **Status:** Accepted
- **Date:** 2026-11-24
- **Last updated:** 2026-11-28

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

Closely related variations of the same operation may be handled by a single parameterized use case when they share the same responsibilities and execution flow.

Separate use cases should be introduced when operations have substantially different behaviors, business rules, or dependencies.

### Feature-Based Structure

Application components will be organized around their respective features.

DTOs, filters, and other components shared between multiple operations within a feature will be placed within that feature rather than in a global shared namespace.

Cross-feature abstractions, such as persistence interfaces, and shared application exceptions will be organized separately.

Initial structure for creation and listing. The [development context](../development-context.md#current-feature-structure) tracks the implemented operations.

```text
Foundry.Application/
├── Abstractions/
│   └── Persistence/
│       └── IProjectRepository.cs
├── Exceptions/
│   └── ApplicationValidationException.cs
└── Projects/
    ├── Dtos/
    │   └── ProjectDto.cs
    ├── Filters/
    │   └── ProjectStatusFilter.cs
    ├── CreateProject/
    │   ├── CreateProjectRequest.cs
    │   ├── CreateProjectResponse.cs
    │   └── CreateProjectUseCase.cs
    └── GetProjects/
        └── GetProjectsUseCase.cs
```

### Request and Response Contracts

Use cases will use explicit request and response DTOs where appropriate.

Simple DTOs will be implemented using C# positional records to reduce boilerplate and provide properties that cannot be reassigned after initialization.

Dedicated request DTOs are not mandatory when an operation requires no input or only a small number of simple parameters.

Domain entities will not be directly exposed as application responses.

Mapping between domain entities and DTOs will be performed manually. External mapping libraries will not be introduced at this stage.

DTOs may be reused across operations when they represent the same application-level contract. Operation-specific DTOs may remain separate when their purposes differ, even if their current structures are identical.

### Domain Responsibility

Domain entities remain responsible for enforcing their invariants and business rules.

The application layer must not duplicate domain validation logic.

Application-level argument guards may be introduced to protect public contracts, such as preventing null requests or dependencies.

Application-specific inputs that are not governed by domain invariants, such as search filters, will be validated within the application layer.

### Validation Exceptions

Invalid application-specific inputs will raise `ApplicationValidationException`, defined in `Foundry.Application.Exceptions` and derived from `ArgumentException`. The exception preserves the validation message and, when supplied, the parameter name through `ParamName`.

Domain invariant violations remain the responsibility of Domain and are reported through `DomainValidationException` as defined in ADR-002. Application-level null argument guards continue to raise `ArgumentNullException`. Unexpected failures and dependency exceptions are not automatically converted into validation exceptions.

Dedicated validation exception types allow callers to distinguish expected validation failures from generic argument errors without relying on exception messages. Application remains independent of HTTP; the API layer is responsible for translating exceptions into HTTP responses.

### Application-Level Filtering

Search and retrieval criteria that do not represent domain concepts will be defined in the application layer.

For project retrieval, `ProjectStatusFilter` defines the following supported values:

- `All`: retrieve all projects.
- `Active`: retrieve non-archived projects.
- `Archived`: retrieve archived projects.

A single `GetProjectsUseCase` will handle these retrieval variations.

The use case is responsible for validating the filter and forwarding it to the persistence abstraction. Undefined filter values raise `ApplicationValidationException` with `ParamName` set to `statusFilter` before the repository is invoked.

The infrastructure layer is responsible for applying the filter when querying the underlying data source.

Whenever possible, filtering should be performed by the database rather than retrieving unnecessary data and filtering it in application memory.

This separation allows Application to define what data is required while Infrastructure determines how to retrieve it.

Domain entities must remain independent of application-specific search criteria.

### Collection Responses

Use cases returning multiple results will expose materialized collections through `IReadOnlyList<T>` when appropriate.

This provides a read-only collection contract without requiring callers to depend on a specific collection implementation.

An empty result will be represented by an empty collection rather than a null reference.

Deferred query execution and persistence-specific query abstractions, such as `IQueryable<T>`, will not be exposed through use case response contracts.

Pagination and additional response metadata may be introduced when required.

### Persistence Abstractions

Persistence interfaces will be defined in the application layer and implemented in the infrastructure layer.

Use cases will depend on these interfaces rather than concrete repositories, database contexts, or ORM-specific components.

This follows the Dependency Inversion Principle and allows persistence implementations to be replaced independently of application logic.

Repository interfaces will expose operations according to actual application requirements. Generic repositories and speculative CRUD methods will not be introduced.

Repository read operations will return domain entities at this stage. Application use cases will map these entities to response DTOs.

Application-defined retrieval criteria may be passed to repository methods to allow efficient filtering at the persistence level.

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
- Invalid application inputs, including the expected validation exception type and parameter name where applicable.
- Exception propagation.
- Cancellation token forwarding.
- Handling of persistence-generated values.
- Empty collection handling.
- Validation and forwarding of retrieval criteria.

Parameterized tests will be used where appropriate to verify multiple input variations without duplicating test logic.

Domain invariants will primarily be tested in the domain test project.

Actual database behavior, including identifier generation, query execution, and filtering, will be verified through integration tests.

Code coverage will be used as a supporting quality metric rather than as the sole indicator of test completeness.

## Alternatives Considered

### Centralized Application Services

Group related application operations into service classes.

This approach would reduce the number of classes but could lead to larger services with increasingly diverse responsibilities and dependencies.

Dedicated use cases were selected to provide clearer operation boundaries and more focused testing.

### Separate Use Cases for Retrieval Variations

Implement separate use cases for retrieving active, archived, and all projects.

This approach would provide explicit operation boundaries but would duplicate orchestration and mapping logic.

A single parameterized use case was selected because these operations differ only in their retrieval criteria.

Separate use cases may still be introduced when retrieval operations require different business rules or execution flows.

### In-Memory Filtering

Retrieve all domain entities from the repository and apply filtering within the application layer.

This approach would keep filtering logic entirely within Application but could introduce unnecessary data transfer, memory consumption, and entity materialization.

Persistence-level filtering was selected to allow more efficient query execution while keeping the retrieval criteria defined by Application.

### Direct DTO Projections

Allow repositories or dedicated query components to return application DTOs directly.

This approach could improve read performance by retrieving only the required database columns and avoiding unnecessary domain entity materialization.

Returning domain entities and performing mapping within Application was selected for consistency and simplicity at the current stage.

Direct projections may be introduced for read-heavy operations when justified by actual requirements.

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
- Reduced duplication across similar retrieval operations.
- Efficient persistence-level filtering.
- Domain independence from application-specific retrieval criteria.

### Negative

- Increased number of classes and files.
- Additional DTO definitions and manual mapping.
- Potential duplication across similar use cases.
- Limited transaction orchestration with the initial repository design.
- Repository contracts must evolve when new retrieval criteria are introduced.
- Returning complete domain entities may retrieve more data than necessary for some read operations.

## Future Considerations

The following approaches may be reconsidered if justified by concrete requirements:

- Explicit Unit of Work and transaction management.
- Shared application behaviors or execution pipelines.
- Dedicated validation mechanisms.
- Mediator-based request dispatching.
- Separate read and write models.
- Direct DTO projections for optimized read operations.
- Pagination, sorting, and additional search criteria.

Architectural complexity should be introduced incrementally in response to actual requirements rather than anticipated needs.
