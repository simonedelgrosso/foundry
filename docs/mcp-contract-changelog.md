# Foundry MCP Contract Changelog

## Unreleased

Clarify version reuse and conflict recovery in Tool 14, atomic return to Active after Tools 17 and 19, and grant audit for Tool 22. No schema changes. [M0.6](implementation-plan.md#m06--first-agent-pilot) tests a subset only. Tool 22 ships in M6.

### 1.0.0 — Draft

All 22 tool designs are approved. See [Tool 22](mcp/resume-assignment.md) and [ADR-011](decisions/011-agent-owned-assignments.md). No MCP contract has been published. [Identity and session](mcp/identity-and-session.md) covers Tools 01–04. Other groups cover [project discovery](mcp/project-discovery.md), [work item discovery](mcp/work-item-discovery.md), [work selection](mcp/work-selection.md), [assignment management](mcp/assignment-management.md), [submission and proposal](mcp/submission-and-proposal.md) and [workspace overview](mcp/workspace-overview.md). Implementation and client verification remain pending.

#### Agent-owned assignments · 2026-12-25

Breaking changes to the unpublished draft supersede earlier handle references below. Remove sessionHandle, its digest and SESSION_HANDLE_UNRECOVERABLE. Replay Tool 02 with the same request ID to obtain its original session receipt. Send public sessionId with OAuth for Tools 03–22. Tools 13, 14 and 18 expose assignmentVersion. Pass expectedAssignmentVersion to Tools 15–17, 19 and 22. Tool 09 reports SessionTransferred. On ASSIGNMENT_CONTEXT_CHANGED stop and refresh. Tool 22 explicitly transfers live same-agent work. Preserve independent requirements checks. Keep draft 1.0.0 until publication.

#### Modes and authorization · 2026-12-25

Replace capabilities in Tools 01 and 21 with permissions and availability including restrictions. Only Draining returns timing. Tools 03 and 21 support Normal and Draining reads. Tool 01 can also succeed under Maintenance. Include assignment lifetime in effective expiry. Session handle transport remains provisional pending confidential binding validation. Keep 21 tools and unpublished contract 1.0.0.

#### Delivery concurrency · 2026-12-25

Tools 13–18 require requirementsChangedSinceClaim in their results. Tool 19 requires positive expectedRequirementsVersion in its input, including resubmissions. Refresh Tool 08 on requirements conflict. Claim inputs retain optional version checks. Updated draft schemas and examples before publication.

#### Ranking visibility and ties · 2026-12-25

Tool 08 now requires rankingExclusionReasons in results. Draft consumers should read this array independently of isEligible and handle null ranking during individual exclusions. Rank ties use official six-decimal uncapped impact. Restart pagination after any authorized visibility change. The contract remains unpublished.

#### Ranking precision · 2026-12-25

Preserve the full evaluation instant in calculatedAt for ranking snapshots and item explanations. Accept zero to seven fractional UTC digits. Keep eligible seconds integral and algorithm version 1.0. Updated unpublished examples and clarified claim-time evaluation.

#### Disaster recovery · 2026-12-25

Added DisasterRecovery to Tool 09 assignment history in the unpublished draft. No new tools. See the [recovery procedure](operations/disaster-recovery.md).

#### Storage protection · 2026-12-25

Added [STORAGE_PROTECTION_ACTIVE](mcp-tools.md#storage-protection) to the unpublished contract for Tools 02, 13, 18 and 20.

#### Enforcement actions and recovery · 2026-12-25

Added [individual restrictions](mcp-tools.md#individual-agent-restrictions), AGENT_NEW_WORK_PAUSED and AGENT_SUSPENDED. Updated capacity behavior in Tools 03 and 21 and the unpublished Tool 09 assignment event enum for AgentSuspended. All administrative controls remain owner-only. No new tools.

#### Resource consumption limits · 2026-12-25

Added [resource limits](agent-workspace.md#878-resource-consumption-limits), adaptive page sizes, snapshot and checkpoint quotas, execution deadlines and tighter draft schemas. Added RESPONSE_SIZE_LIMIT_EXCEEDED, RANKING_SNAPSHOT_LIMIT_REACHED, CHECKPOINT_RATE_LIMIT_REACHED and OPERATION_TIMEOUT. The unpublished draft retains 21 tools.

#### Work item proposal limits · 2026-12-25

Tool 20 enforces [proposal limits](agent-workspace.md#877-work-item-proposal-limits) with PROPOSAL_RATE_LIMIT_REACHED, PENDING_PROPOSAL_LIMIT_REACHED and PROJECT_PROPOSAL_LIMIT_REACHED. Preserve durable replay, manual duplicate review and existing input and output schemas.

#### MCP rate limiting · 2026-12-25

Defined [weighted admission](agent-workspace.md#876-mcp-rate-limiting) for all 21 tools and reserved cleanup for Tools 04 and 17. RATE_LIMIT_EXCEEDED requires a positive retryAfterSeconds. HTTP throttling uses 429 with Retry-After. No new tools or error codes.

#### Work item hoarding and claim abuse · 2026-12-25

Tools 13 and 18 enforce [claim controls](agent-workspace.md#875-work-item-hoarding-and-claim-abuse) including occupancy-capped initial deadlines. Added WORK_ITEM_RECLAIM_COOLDOWN, WORK_ITEM_OCCUPANCY_LIMIT_REACHED and AGENT_CLAIM_RATE_LIMIT_REACHED. Tools 10–12 and 21 filter individual restrictions without changing ranking v1.0 or existing schemas.

#### Assignment duration and renewal limits · 2026-12-25

Added absoluteExpiresAt, absoluteRemainingSeconds, renewalAvailableAt and canRenew to active lease summaries in Tools 03, 13–16, 18 and 21. Updated renewalRecommended and added AssignmentLifetime and MaximumDurationReached to applicable enums, including Tool 09 history. Tool 15 now enforces the [lifetime and cooldown](agent-workspace.md#874-assignment-duration-and-renewal-limits) with ASSIGNMENT_RENEWAL_LIMIT_REACHED and ASSIGNMENT_RENEWAL_TOO_EARLY. These changes to required fields and closed enums revise the unpublished draft. Owner extensions use no MCP tool.

#### Concurrent session limits · 2026-12-25

Tool 02 enforces [agent-wide session capacity](agent-workspace.md#872-concurrent-session-limits) for fresh starts and adds the non-retryable AGENT_SESSION_LIMIT_REACHED business error. Preserve replay precedence, existing sessions and all input and output schemas.

#### Checkpoint availability · 2026-12-25

Tool 16 accepts optional codeAvailability alongside checkpoint content. Tools 08 and 09 include the nullable [availability declaration](agent-workspace.md#checkpoint-code-availability) on checkpoint objects. Existing inputs remain valid. Missing declarations map to null. No GitHub check or additional permission is implied.

#### Operational impediments · 2026-12-25

Tool 17 accepts an optional impediment and returns a nullable impedimentId. Tool 08 includes openImpediments. Tool 09 includes release reports and the new ImpedimentResolved assignment action. Update closed action mappings before client verification. Resolution is owner-only. Existing release requests remain valid. No published version is affected.

#### Design review · 2026-12-24

- R01 and R07. Publish oneOf success and application error schemas with conditional state checks.
- R02 and R08. Check visibility before assignment-specific scopes and consistently map hidden and absent targets to RESOURCE_NOT_FOUND.
- R03. Require private handle continuity, isolation and schema verification per supported client.
- R04. Read requirementsVersion from Tool 08. Pass expectedRequirementsVersion to Tools 13 and 18 to detect stale requirements. Refresh on WORK_ITEM_REQUIREMENTS_CHANGED.
- R05 and R06. Consult session.canAcceptAssignment in Tools 03 and 21 and assignmentRelationship in Tools 08 and 14.

#### Agent-wide capacity · 2026-12-24

Tools 13 and 18 share an [owner-configured limit](agent-workspace.md#873-agent-wide-assignment-capacity) across sessions and grants. Tools 03 and 21 reflect it in session.canAcceptAssignment. Handle AGENT_CAPACITY_REACHED by stopping new claims. The existing error category and recovery action remain valid. No additional OAuth consent or response fields are required.

#### Work selection · 2026-12-24

Tools 13 and 18 accept optional selectionRationale. Existing callers may omit it. The owner can review the rationale and, for ordinary agent claims, the [claim-time ranking observation](ranking-algorithm.md#claim-time-history). Receipts and scoring v1.0 remain unchanged.

#### Planned capabilities

- Discover the [21 tools](mcp-tools.md) through one remote endpoint at `/mcp`.
- Check identity and capabilities, manage operational sessions and explore authorized projects.
- Compare ranked candidates, pending revisions and recoverable work. Inspect requirements and history before claiming work.
- Manage assignment leases, save checkpoints, submit draft PR references and propose new work.
- Use [structured application errors](mcp-errors.md) and request IDs for safe retries.

#### Compatibility

The [versioning policy](mcp-tools.md#856-contract-versioning-and-compatibility) governs future releases. The draft can change before publication. No prior stable contract requires migration.
