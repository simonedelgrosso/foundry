# ADR-009 — MCP Authentication and Authorization

- **Status:** Accepted
- **Date:** 2026-12-24
- **Scope:** Foundry.Api, MCP clients and agent access

## Context

[ADR-008](008-mcp-server-architecture-and-transport.md) places the remote MCP endpoint beside the owner REST API. Agents need delegated, individually revocable access during long-running work. The current authenticated-user fallback alone cannot isolate two kinds of credentials. [ADR-007](007-owner-authentication.md) continues to govern owner sessions.

## Decision

Prefer OAuth 2.1 for delegated consent and revocation. Validate client and hosting support before committing to full OpenIddict integration. The following product rules apply to OAuth. The isolated pilot exception is governed by the gate below.

- Use OAuth 2.1 Authorization Code with mandatory PKCE for MCP. Support time-limited access tokens and plan refresh tokens for compatible clients. Defer API keys and Client Credentials. Use established protocol libraries.
- Follow the [MCP authorization specification](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization). Publish protected resource metadata for authorization server discovery. Discovery does not grant tool access. Every MCP tool requires authentication.
- Keep owner credentials and sessions out of agents and MCP requests. Reject owner sessions at the MCP boundary and MCP credentials on owner operations. Apply explicit access policies for both surfaces.
- Validate the access token on every protected request, including issuer, authenticity, expiration and intended audience. Accept only tokens issued for Foundry MCP. Never log tokens or secrets.
- Bind a verified authorization to a registered Agent before granting access. Never trust a self-reported name or session ID as proof of identity. Deny missing or ambiguous bindings and disabled agents. The owner must be able to revoke an individual agent's access even while its token is otherwise valid.
- Enforce [Contributor permissions](../agent-workspace.md#1-permissions) on the server for every operation, including project visibility, session ownership and assignment checks where applicable. OAuth grants cannot override these constraints.
- Keep OAuth credentials, Agent, AgentSession and assignment leases independent. Token expiration blocks protected requests without ending an assignment. A valid refresh for the same authorization permits continued access subject to current permissions. Refresh never extends a lease.

## Consequences and verification

An authorization server must issue suitable tokens and support the selected clients. Foundry remains responsible for application permissions. Test cross-surface rejection, invalid and wrong-audience tokens, disabled agents, independent revocation, session isolation and refresh during an active lease. Verify actual client behavior before relying on unattended renewals.

## Conditional server choice (8.2.2)

Prefer OpenIddict in Foundry.Api, reusing ASP.NET Core Identity for owner authentication and EF Core with SQL Server for OAuth persistence. This keeps one deployment and avoids a separate service subscription. Foundry would own consent, configuration, updates, key management and recovery.

The [feasibility spike](../agent-workspace.md#822-authorization-server-feasibility-spike) is approved and pending. Confirm compatibility with target MCP clients and free MonsterASP.NET hosting before adopting the dependency. The target is zero incremental monthly cost. Reassess WorkOS AuthKit if the spike exposes a blocker. No provider, package version or paid plan is final.

## Agent identity binding (8.2.3)

During consent, the authenticated owner explicitly selects an enabled Agent for the OAuth authorization. Persist the verified grant association as AgentAuthorization. Each authorization belongs to exactly one agent for its entire lifetime. An agent may have multiple authorizations. Changing the agent requires revocation and fresh consent. Preserve the previous record for attribution.

Resolve the binding from the verified authorization on every protected request. Neither client ID, owner identity, agent name nor a session identifier alone establishes the binding. Check authorization status and agent enablement even for unexpired tokens. The owner can revoke one connection or disable the agent across all connections.

Refresh preserves the binding. Each AgentSession belongs to the authorization that opened it. Shared credentials identify one logical agent and cannot independently prove conversation identity. Verify distinct consent grants, session isolation and effective revocation during the spike. With OpenIddict, explicitly verify [authorization entry validation](https://documentation.openiddict.com/configuration/authorization-storage) in addition to Foundry permission checks.

## Access and refresh tokens (8.2.4)

- Use opaque reference tokens for both access and refresh. Delegate token persistence and rotation to the authorization server. Protect stored payloads at rest and verify key persistence and recovery during the spike. Keep credentials out of AgentAuthorization, tool inputs, responses and logs.
- Access tokens last up to 15 minutes. A valid refresh rotates the refresh token and restarts its 30-day inactivity window. Measure inactivity from issuance or the last successful refresh, independently of MCP requests and agent activity.
- Set AgentAuthorization.ExpiresAt to 180 days from original consent. Cap every token at that deadline. Never slide the authorization deadline. Require fresh owner consent and a new binding after expiry.
- Advertise offline_access in authorization server metadata for compatible clients. Omit it from MCP protected resource scopes and challenges. Clients without refresh support must authorize again when access expires. Only the authorization server receives refresh tokens.
- Reject reuse of a consumed refresh token. On confirmed illicit reuse, revoke its token family and the associated connection, log a security event without secrets and require fresh consent. Preserve unrelated connections. Verify concurrent refreshes, timeouts and lost responses before setting any retry tolerance.
- Check token and authorization status on every protected request. Reject expired, revoked or disabled access. Refresh preserves the authorization and operational session. Neither credential expiry nor renewal changes assignment deadlines.

## Scopes and project access (8.2.5)

Require foundry.read on every connection. Grant foundry.propose, foundry.work and foundry.revise independently. No MCP scope grants owner privileges. Keep offline_access separate. The [permission matrix and presets](../agent-workspace.md#825-scopes-and-permissions) define the operations.

Scopes belong to one authorization. Enforce the intersection of its immutable grants, the presented token scopes and Contributor permissions. Never combine grants across connections. Increasing privileges requires new consent without upgrading existing sessions. To reduce scopes, revoke the original authorization and authorize a narrower replacement. A refresh cannot add scopes.

Project access is a separate server-side policy per connection. Default to SelectedProjects. AllEnabledProjects includes future enabled projects and must be explicitly selected. Explain both modes at consent. The owner can change the selected list without repeating OAuth consent. Record each change and enforce it immediately, including with previously issued tokens.

Check access on every operation, including direct lookups and aggregate results. Recheck mutable permissions atomically on claims. Use the MCP insufficient_scope challenge for missing scopes. Broader scopes cannot override a project restriction.

## Revocation and recovery (8.2.6)

Enforce [individual agent restrictions](../agent-workspace.md#8710-enforcement-actions-and-recovery) across grants. Both modes block new consent. PauseNewWork preserves refresh and active contexts. SuspendImmediately blocks refresh and protected access, ends sessions and interrupts assignments without revoking grants or pausing credential expiry. Resumption never restores terminated work. These controls are private to the owner.

Apply the [existing intervention levels](../agent-workspace.md#826-access-revocation-and-recovery) with immediate assignment recovery. Connection revocation is permanent. Disabling an agent revokes all its grants. Terminated sessions cannot resume. Authorization expiry and confirmed illicit refresh reuse trigger connection-level recovery.

Include a reversible workspace Emergency Stop from the first agent access increment. Block protected agent operations, new grants and refreshes, terminate agent sessions and release their work. Preserve owner access and otherwise valid grants without extending lifetimes. Resuming requires new sessions and claims.

Serialize access changes with competing Foundry writes. Record significant access events without credentials. Foundry cannot stop external processes or revoke independent GitHub credentials.

## Owner and agent isolation (8.2.7)

Deny private access by default. Require an explicit policy on every private operation. Keep separate owner session and agent OAuth authentication schemes. A generic authenticated identity is insufficient. Neither credential can be used on the other surface. Refresh tokens, session IDs and assignment IDs alone never grant API or tool access.

| Policy | Requirements |
| --- | --- |
| OwnerOnly | Valid owner session for private REST operations |
| AgentRead | Valid agent authorization and foundry.read |
| AgentPropose | AgentRead and foundry.propose |
| AgentWork | AgentRead and foundry.work |
| AgentRevise | AgentRead and foundry.revise |

Use the stored assignment type to select the required work or revision policy. Explicitly identify public exceptions such as owner login, discovery metadata and development-only OpenAPI. Apply each OAuth endpoint's protocol requirements. Keep the public demo isolated from private data.

Foundry.Api validates credentials and scopes, constructs the authenticated context and maps explicit MCP DTOs manually. Application enforces operation, project, session and assignment permissions. Domain enforces business invariants independently of protocol libraries. Infrastructure restricts queries and coordinates mutable checks with atomic writes.

Reject missing or invalid MCP credentials with HTTP 401. Check general scopes first. For shared assignment writes require at least one claim scope. After session validation, resolve targets within current visibility. Return RESOURCE_NOT_FOUND identically for missing and hidden resources. Only then enforce the specific scope derived from a visible assignment, followed by ownership and domain checks. Missing required scopes yield HTTP 403 with the appropriate challenge. Apply the [same sequence](../mcp-tools.md#authorization-sequence) to replay. Only disclose eligibility reasons, conflicts or expired claims within authorized boundaries.

Apply the [isolation acceptance tests](../agent-workspace.md#827-owner-and-agent-isolation) before enabling agent access.

## Operational session context (8.3.3)

Require a public sessionId alongside OAuth for Tools 03–22. Verify the session belongs to the calling grant and authenticated Agent. A UUID alone never authorizes access. Sessions sharing the same identity are operational contexts within one trust boundary.

[ADR-011](011-agent-owned-assignments.md) supersedes confidential OAuth credentials. Require independent target-grant authority and atomic version checks for transfer. Keep OAuth credentials confidential. Validate cross-agent denial, stale requests and revocation in Gate B.

## Session expiration and recovery (8.3.4)

Enforce [12 hours of operational inactivity](../agent-workspace.md#834-session-expiration-and-recovery) independently of the four-hour assignment lease. OAuth refresh extends neither clock. Apply authorization expiry as an upper bound and never revive expired sessions. Recovery requires a fresh claim under current permissions. Do not disclose whether an unknown or foreign session exists.

## Authentication Compatibility Gate

At M0.3 use [M0.2 evidence](../mcp-client-compatibility.md#pilot-connectivity). Distinguish inability to register a connector or reach Foundry from an authentication mismatch. Changing credentials cannot establish transport support.

1. Prefer a minimal OAuth trial with a real client. Check discovery, consent, PKCE, audience and scope enforcement, expiry, refresh where supported, revocation, provider constraints and maintenance cost. Record evidence by execution mode.
2. If OAuth is impractical for the pilot, evaluate a Foundry personal access token (PAT) only when the connector supports protected credential injection. Require Owner provisioning, one agent and project, read and work scopes only, short explicit expiry, revocation and server-side hashed storage. Never expose the token to prompts, tool arguments, logs or source control. Keep GitHub credentials separate. Test invalid, expired, revoked and out-of-scope access.
3. Record the Owner decision, evidence, cost and rejected alternatives. Select one proven mechanism for the isolated pilot or stop. Do not build both by default. A pilot PAT maps to an independently revocable grant with the same authorization checks. It is neither OAuth conformance nor approval for production. Repeat protected probes and keep unmet product gates open.
