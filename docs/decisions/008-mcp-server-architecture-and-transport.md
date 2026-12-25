# ADR-008 — MCP Server Architecture and Transport

- **Status:** Accepted
- **Date:** 2026-12-24
- **Scope:** Foundry.Api, Foundry.Application, remote agent access

## Context

The [agent workspace](../agent-workspace.md) needs a common entry point for remote MCP clients. Agents must see consistent ranking, dependency and assignment rules while the owner retains exclusive control over approvals. The [modular monolith](001-solution-structure.md) already hosts the owner REST API and composes application use cases and infrastructure.

## Decision

- Host one Model Context Protocol server in Foundry.Api. Expose a single `/mcp` endpoint over HTTPS using [Streamable HTTP](https://modelcontextprotocol.io/specification/2026-07-28/basic/transports). Keep one backend deployment and composition root. Defer local stdio support.
- Group tools by feature. Translate MCP input, results and errors at the API boundary. Call the relevant Application use cases directly, sharing authorization-aware business logic, ranking, eligibility and atomic assignment operations with REST where applicable. Keep protocol details out of Domain and Application. Preserve Infrastructure ownership of persistence.
- Keep the owner REST surface under `/api` and preserve [ADR-007](007-owner-authentication.md). Apply distinct authentication and authorization policies to agent access. An authenticated Contributor cannot use owner operations. Owner sessions cannot substitute for agent credentials. Enforce permissions and project visibility on the server for every operation.
- Keep AgentSession independent of transport connections. Agents use their own repository tooling for GitHub operations. The public demo remains isolated.

Keep transport connections independent of operational sessions. Resolve agent identity from the verified grant under [ADR-009](009-mcp-authentication-and-authorization.md#authentication-compatibility-gate) and enforce [ADR-011](011-agent-owned-assignments.md) in shared Application use cases across reconnects and client types.

## Alternatives considered

| Alternative | Trade-off |
| --- | --- |
| Separate .NET MCP host | Stronger process isolation and independent releases at the cost of a second deployment and composition root. |
| MCP adapter calling REST | Additional network and error translation work when both interfaces can already call Application directly. |
| stdio only or alongside HTTP | Client-launched local processes do not cover the remote use case alone. Supporting both transports adds configuration and testing. |

## Consequences and verification

REST and MCP share process resources and deployment failures. Review the existing authenticated-user fallback before enabling any agent scheme. Test both directions of credential isolation, scoped reads and writes, and consistent results for equivalent authorized inputs.

Verify discovery, authorization, write confirmations and lease renewal early with a real remote client. Check the target host's HTTPS, streaming and timeout behavior before deployment. Client compatibility and hosting feasibility remain unverified.

This decision sets the architecture. [ADR-009](009-mcp-authentication-and-authorization.md) defines the agent access model. Implementation is pending. Provider, SDK, tool contracts, deployment details and implementation order remain open.
