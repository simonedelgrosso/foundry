# ADR-011 — Agent-owned assignments and versioned session transfers

Accepted 2026-12-25 · Design only · Applies to every agent, Work and Revision

## Context

An agent may continue a task in another conversation. Axo reports a shared runtime and filesystem. Dot has not demonstrated private per-conversation credential injection. Neither report qualifies a client. The Owner accepts shared trust across conversations of a single authenticated agent. This supersedes the secret Session Handle and immutable session ownership in earlier drafts of [ADR-009](009-mcp-authentication-and-authorization.md) and Gate B. Keep the authentication gate in ADR-009, the transport in [ADR-008](008-mcp-server-architecture-and-transport.md) and independent project and scope checks.

## Decision

Derive AgentId from the verified grant. AgentSession is an operational context bound permanently to its creating grant. A model-visible sessionId UUID selects a context and never authenticates it. Do not issue, store, hash or recover a separate session secret. Only Tools 01 and 02 omit sessionId. Recheck grant, agent, scope, session, target visibility and live authority on every operation.

An agent owns the assignment. Preserve OriginalAgentSessionId, move CurrentAgentSessionId only through [resume_assignment](../mcp/resume-assignment.md), and retain both references at closure. Enforce one active assignment per item and per current session via filtered uniqueness. Count the assignment once against AgentId. Session termination recovers only assignments currently bound to it. A transfer across grants is possible only for the same agent with independently sufficient target access. Reconcile source expiry and revocation first. Never combine grants or inherit privileges.

Use a positive monotonic AssignmentVersion starting at 1. Only a committed context transfer increments it. Compare the submitted version and current session in the same transaction as the protected write. A → B → A invalidates the first A version. RequirementsVersion guards scope changes and rowversion guards database conflicts independently. Append immutable AssignmentSessionHistory in the same transaction. Keep original actor attribution on checkpoints, delivery, status and assignment events.

## Delivery and audit

Exercise transfers in the M0.4 harness. M0.6 excludes Tool 22 and M5 does not depend on it. Implement it in M6 before sustained dogfooding. Preserve both grant references through immutable session associations in Owner history. Revoking only the old grant after commit cannot interrupt work now bound to an independently authorized destination. Agent-wide restrictions still apply.

## Consequences

The check detects stale operations. A caller sharing credentials can deliberately select another known context or request a new transfer. No cryptographic conversation isolation is claimed. Use a distinct Agent and independent credentials for separate trust boundaries. Foundry cannot stop a prior external process or fence GitHub directly. Stop or coordinate previous work, inspect repository state and verify live authority before publication. Keep the Owner in control.

Verify grant isolation, transfers, revocation races and stale writes under [Gate B](../mcp-client-compatibility.md#885-operational-session-context) and the [workflow scenarios](../validation/workflow-concurrency.md). Reassess clients previously evaluated under the superseded model. No application deployment or migration is implied.
