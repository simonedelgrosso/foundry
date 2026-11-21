# Foundry — Development Log

A record of **significant development activities**, issues encountered, and decisions made while building Foundry.

This file does not replace Git history. Focus on *why* a decision was made, what was verified, and what remains unresolved. Long-term architectural decisions belong in an [ADR](decisions/001-solution-structure.md).

## Current status

- **Phase:** Project initialization / scaffolding
- **Current goal:** Create the solution, client, test projects, and documentation; verify that the initial builds and tests succeed
- **Next goal:** Define the MVP and model `Project` and the initial tasks
- **Reference:** [Roadmap](roadmap.md)

## 2026-11-21 — Project initialization and architectural setup

### Context

The previous prototype, *Officina Progetti*, stores its data in the browser. This prevents changes from appearing automatically when switching devices. The new application will be called **Foundry** and will serve both as a personal tool and as a portfolio project.

### Decisions

- Use a monorepo containing a .NET solution and an Angular frontend.
- Split the backend into four projects: `Domain`, `Application`, `Infrastructure`, and `Api`.
- Separate responsibilities and dependencies according to [ADR-001](decisions/001-solution-structure.md).
- Use ASP.NET Core Web API, rather than Azure Functions, as the planned main backend.
- Provide a public read-only demo, without public registration.

### Activities to verify (not yet marked as complete)

- [x] Create `Foundry.slnx` and the four .NET projects.
- [x] Create the Angular client in `src/Foundry.Client`.
- [x] Configure project references.
- [x] Create the test projects.
- [x] Add `.gitignore`, `.editorconfig`, and README.
- [x] Run the initial builds and tests.
- [x] Make the first commit and push to the GitHub repository.

### Open questions

- Confirm Azure hosting and cost limits before deployment.
- Define an authentication strategy for the personal account and demo access.
- Determine how to export data from the original prototype.

### Next step

Complete the scaffolding, then define a minimal domain model and implement the first end-to-end vertical feature.

---

## Template for future sessions

*Copy this section under a new date. Avoid recording changes that are already obvious from commits.*

```markdown
## YYYY-MM-DD — Session title

### Goal

### Main changes
- 

### Decisions and rationale
- 

### Issues encountered / solutions
- 

### Verification
- [x] Build
- [x] Tests
- [x] Manual check

### Open questions
- 

### Next step
- 

### References
- Commit / PR:
- ADR:
```
