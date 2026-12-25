# Foundry — Agent workspace

Approved decisions 1–5, 7.1–7.6, 8.1, 8.2.1–8.2.7, 8.3.1–8.3.4, 8.4, 8.5.1–8.5.7, Tools 01–21, 8.6.1–8.6.10, 8.7.1–8.7.10, 8.8.1–8.8.10 and 8.9.1–8.9.10 · Updated 2026-12-25 · Planned functionality

The owner defines the work and accepts the result. A Contributor agent consults Foundry through MCP, chooses any eligible item, works in the repository under its own instructions and opens a draft GitHub PR for owner review. Foundry supplies context, coordination and [ranking v1.0](ranking-algorithm.md). The agent handles implementation, tests and GitHub operations. The public demo stays isolated from private data.

These requirements extend the current owner-only implementation. The existing REST API remains unchanged.

## 1. Permissions

| Operation | Owner | Contributor |
| --- | --- | --- |
| Read projects, work items, dependencies and ranking | Yes | Within visible projects |
| Create, edit, archive, restore or delete projects | Yes | No |
| Create approved work directly | Yes | No |
| Propose work | Yes | Yes |
| Approve, edit, reject or reconsider proposals | Yes | No |
| Change requirements, criteria, priority, urgency, difficulty, dependencies or agent access | Yes | No |
| Claim work | Yes | Eligible items only |
| Release, link a draft PR or submit for review | Yes | Own assignment only |
| Revoke assignments, request changes or discard an implementation | Yes | No |
| Accept, complete, reopen, cancel, restore or delete work | Yes | No |

This matrix defines the Contributor ceiling. Apply the [connection scopes and project policy](#825-scopes-and-permissions) and lifecycle restrictions on every operation. Within visible projects agents can read even manual and blocked items, including reasons for ineligibility. Only the owner authorizes proposed work.

## 2–3. Project and work item fields

| Model | New field | Type | Default |
| --- | --- | --- | --- |
| Project | RepositoryUrl | string? | null |
| Project | IsAgentEnabled | bool | false |
| Project | Priority | ProjectPriority | Medium |
| WorkItem | Urgency | WorkItemUrgency | Medium |
| WorkItem | Difficulty | WorkItemDifficulty | Medium |
| WorkItem | IsAgentEnabled | bool | false |
| WorkItem | CreatedAt | DateTimeOffset | UTC creation time |
| WorkItem | UpdatedAt | DateTimeOffset | UTC creation time, refreshed on edits |

Priority, urgency and difficulty use Low, Medium and High. Project priority expresses relative importance across projects. Work item priority expresses value, urgency expresses time pressure and difficulty estimates technical complexity. A repository is optional during planning and required for agent work. Keep build, test and development instructions in the repository.

### Work item integrity and migration

Preserve persisted enum values permanently. Never reuse or renumber them. Order the UI independently. WorkItemStatus maps Open = 1, InProgress = 2, Done = 3, Proposed = 4, InReview = 5, Rejected = 6 and Cancelled = 7.

- StatusChangedAt starts at creation and changes only on actual transitions. UpdatedAt tracks direct content and configuration edits including prerequisite edits. Status changes alone, renewals, checkpoints and derived availability changes leave it unchanged.
- WorkItemOrigin records Owner = 1, AgentProposal = 2 or LegacyMigration = 3. Keep proposal attribution in the original proposal. AssignmentOrigin records Claim = 1 or LegacyMigration = 2.
- Reconcile expired leases before applying commands. Commit state, assignment changes, eligibility intervals and history atomically. Enforce at most one open assignment per item and per agent session with two unique filtered indexes on WorkItemAssignments. Index WorkItemId where EndedAt IS NULL and AgentSessionId where EndedAt IS NULL AND AgentSessionId IS NOT NULL. The transition also enforces existence for InProgress.

The Owner confirmed that the current database holds test data only. Use an empty database for the first development setup. No custom data recovery or manual historical reconstruction is needed. This decision does not authorize deleting data.

For populated upgrades, count rows by state before migration. Preserve IDs, existing fields, priorities and states. Apply the defaults above, null completion criteria and no dependencies. Use one UTC migration instant for unknown CreatedAt, UpdatedAt and StatusChangedAt. Record exactly one initial System history entry per imported item from null to the existing state with reason LegacyMigration. Derive import time from this entry and label unknown historical dates accordingly. Leave unknown CompletedAt and CancelledAt null.

Import each InProgress item with one explicit Owner assignment of origin LegacyMigration. ClaimedAt is the technical import instant. No agent session, lease, agent quota usage or agent metrics apply. Initialize [both clocks](ranking-algorithm.md#63-aging) at zero. Start Owner aging only for Open items in active projects. Agent aging starts paused. Verify counts and the [domain invariants](design-review.md#93-domain-model-and-data-integrity) after migration.

## 4. Dependencies

Tasks and bugs may have up to 50 direct prerequisites and multiple dependents within the same project. Reject self-links, duplicates and direct or indirect cycles. Only the owner edits dependencies. Prevent deletion of a referenced prerequisite until references are removed. Prevent cancellation while active work still depends on it.

Only Done satisfies a prerequisite. Compute IsBlocked from any unfinished prerequisite. Keep blocked items visible and recalculate availability when dependencies change, including after reopening.

### Dependency integrity

Store WorkItemDependency(ProjectId, WorkItemId, PrerequisiteWorkItemId, CreatedAt UTC). Use the two item IDs as the primary key, a self-link check and restrictive composite foreign keys from each endpoint with ProjectId to the unique (ProjectId, Id) pair on WorkItem. Serialize graph writes per project. Within the transaction validate current states, enforce the 50-link limit and reject cycles by graph traversal before committing. Coordinate competing state changes and deletions at the same boundary.

- The Owner may add and remove prerequisites on Proposed, Open, InProgress and InReview items. Reopen, reconsider or restore other items first.
- Only Open, InProgress, InReview and Done may become new prerequisites. Proposed can depend on accepted work.
- Require explicit confirmation before newly blocking InProgress or InReview work. Preserve assignments and submissions as on prerequisite reopening. Allow valid renewals, checkpoints and submission. Require all prerequisites Done for completion.
- Starting with the first dependency UI, warn the Owner when a proposed link duplicates an indirect path. Show “This work item already depends indirectly on the selected prerequisite.” Allow confirmation and count the explicit link normally in blocking, inheritance and impact. Exact duplicates and cycles remain invalid.
- Record each addition and removal from the first dependency increment in WorkItemDependencyHistory(Id, WorkItemId, PrerequisiteWorkItemId, Action, OccurredAt UTC, ActorType). Actions are Added and Removed. Actors are Owner and System. Preserve historical endpoint IDs after unlinking without requiring a live link.
- Reevaluate blocking, eligibility and both clocks for affected items atomically. Derive inherited values, impact and scores on demand.

### Retention and deletion

Only the Owner can permanently delete an individual item. Require Owner origin, Open since creation, no prior assignments, submissions, reviews or proposal origin, no other items depending on it and no historical proposal or review references. Field edits and outgoing links to its own prerequisites are allowed. Remove those links transactionally. Preserve surviving dependency history by historical ID. Use cancellation for work with activity where permitted.

Before archiving a project, preview and explicitly confirm active assignment closures. Recover agent assignments under ordinary and revision recovery rules. Close Owner assignments and return their items to Open. Preserve InReview, pending revisions, proposals, completed work and history. Pause clocks and exclude the project from ranking and MCP access. On restoration reevaluate access, queues and eligibility without reviving assignments.

Keep transitions, checkpoints, submissions, original proposals, proposal reviews, dependency events, granted extensions and administrative events immutable. Correct checkpoints by appending another. Only open records accept lifecycle updates. Closed assignments and concluded revision requests are immutable. Permanent archived-project deletion remains the explicit project-wide exception under section 8.9.5, including its confirmation, audit and quota protections.

See [domain consistency boundaries](design-review.md#939-domain-boundaries-and-consistency).

## 5. Agent eligibility

For personal ranking, the Owner can work without agents. Include every unblocked Open item in an active project, regardless of repository, delegation flags, description or completion criteria. The Agent Eligible filter applies the ordinary agent rules below. Track [two independent eligibility intervals](ranking-algorithm.md#63-aging). Personal eligibility grants no MCP access. See the [product boundaries](design-review.md#92-product-vision-and-scope-consistency).

These rules govern ordinary claims. Section 7.4 defines separate claims for pending revisions.

Compute IsAgentEligible as the conjunction of all conditions below. Return all applicable IneligibilityReasons. Recheck at claim time.

- The project is active, agent-enabled and has a valid repository URL.
- The item is agent-enabled, Open and unblocked.
- Description and CompletionCriteria are both populated. Both remain optional for manual planning. The owner judges their quality.

Only eligible work in projects visible to the requesting connection enters its ranking. Connection permissions determine who can see or claim the item. They do not change its underlying eligibility or aging.

## 7.1. Lifecycle

Each row describes an allowed transition. The owner can revoke an assignment. A Contributor may release or submit only its own work.

| From | To | Action | Actor |
| --- | --- | --- | --- |
| New | Proposed | Propose | Owner or Contributor |
| New | Open | Create approved work | Owner |
| Proposed | Open | Approve | Owner |
| Proposed | Rejected | Reject | Owner |
| Rejected | Proposed | Reconsider | Owner |
| Open | InProgress | Claim | Owner or Contributor |
| InProgress | Open | Release or revoke ordinary work | Assignee or owner |
| InProgress | Open | Expire an ordinary agent lease | Foundry |
| InProgress | InReview | Return a released, revoked or expired revision to the queue | Assigned Contributor, owner or Foundry |
| InProgress | InReview | Submit for review | Owner or assigned Contributor |
| InProgress | Done | Complete own manual work without review or PR | Owner |
| InReview | InReview | Request changes and queue the revision | Owner |
| InReview | InProgress | Claim a pending revision | Authorized Contributor |
| InReview | Open | Discard implementation | Owner |
| InReview | Done | Accept work after merge for agent submissions | Owner |
| Done | Open | Reopen with zero eligible time | Owner |
| Open, InProgress or InReview | Cancelled | Abandon approved work subject to dependency checks | Owner |
| Cancelled | Open | Restore with zero eligible time and agent access disabled | Owner |

Rejected retains a proposal that never received approval. Cancelled retains previously approved work. Both stay outside ranking, aging, inheritance and impact. Neither satisfies dependencies. Assignment, blocking, eligibility, change requests, PR links and possible claim expiration are separate from status.

## 7.2. Agent identity and work item claiming

Only the owner registers and manages persistent Contributor identities. One agent can operate several concurrent sessions. Foundry generates a unique session ID and checks that the authenticated agent owns the session. The ID alone grants no access. A transport disconnect does not end a session or release its work.

| Record | Planned fields |
| --- | --- |
| Agent | Id, Name, optional Description, IsEnabled, IsArchived, MaxConcurrentAssignments (int, default 1, range 1–10), MaxConcurrentSessions (int, default 5, range 1–20), [four proposal limits](#877-work-item-proposal-limits), CreatedAt, UpdatedAt |
| AgentSession | Id (Guid), AgentId, AgentAuthorizationId (Guid), SessionHandleHash (byte[]), optional Name and Purpose, StartedAt, LastActivityAt, optional EndedAt and EndReason |
| WorkItemAssignment | Id, WorkItemId, AssigneeType (Owner or Agent), AgentSessionId for agent work, ClaimedAt, optional EndedAt and EndReason, nullable SelectionRationale, RankAtClaim, ScoreAtClaim and RankingAlgorithmVersion |

Preserve the complete assignment history. A later claim creates a separate record so the owner can reconstruct who held the item, when and why each assignment ended.

### Claim rules

1. Reading the ranking reserves nothing. An agent chooses any eligible item and waits for confirmation before starting work.
2. Verify access and session ownership. Deny disabled agents. A retry by the same session for its existing active claim returns the original assignment and ClaimedAt without duplicating history.
3. For a new claim, atomically recheck eligibility, exclusive ownership, session capacity and [agent-wide capacity](#873-agent-wide-assignment-capacity). Each item has at most one active assignee. Each agent session can have at most one InProgress item.
4. On success, record the assignment, transition to InProgress, pause aging and remove the item from the available ranking. Other agents can see that the item is assigned.
5. Competing claims for one item have one winner, even across sessions of the same agent. Concurrent claims for different items from one session must also respect capacity. Reject conflicts without changing the losing item's state or assigning substitute work.
6. Only the assigned session may release or submit on the agent's behalf. The owner may revoke any assignment. InReview frees capacity for another claim while retaining attribution.

## 7.3. Abandoned assignments and recovery

Only agent assignments in InProgress have a lease. Owner work and InReview have no deadline. Store nullable UTC timestamps ExpiresAt, AbsoluteExpiresAt and LastRenewedAt on WorkItemAssignment.

### Renewal

- Grant up to four hours from claim time within remaining occupancy. Recommend explicit renewal every hour. Apply the [renewal interval and absolute deadline](#874-assignment-duration-and-renewal-limits).
- Reads, claim retries and checkpoints never extend a lease. A disconnect alone does not release work.
- Require the assignment ID on every operation against an existing assignment. For renewal, verify an authenticated, enabled agent, a valid owning session and an active, unrevoked InProgress assignment. At or after ExpiresAt, reject renewal and all further agent writes against that assignment, even after the same session reclaims the item under a new ID.

### Lazy expiration

Treat a lease as expired at its deadline, even if the next request arrives later. Apply this rule to ranking and item reads, claims, capacity checks, renewals, releases, submissions, checkpoints and owner changes. No periodic worker is required.

Atomically close the expired assignment with EndReason = Expired (MaximumDurationReached at the absolute deadline) and EndedAt = ExpiresAt and free the session slot. Return ordinary work to Open and recheck eligibility. Return revision work to InReview with its pending request and aging still paused. Preserve history. A concurrent renewal, recovery or new claim must never overwrite a newer assignment.

Resume accumulated aging at the deadline for time actually eligible. Account for intervening eligibility changes before calculating rank. For example, a 09:00 claim renewed at 11:00 expires at 15:00 UTC. If the next read is at 17:00 and eligibility otherwise held, include two hours of additional waiting time. The old assignment cannot submit work at 15:00.

### Optional progress checkpoints

Include checkpoint support in the first assignment increment. An agent may record BranchName, CommitSha and ProgressNote on its own active assignment. These fields are nullable strings. Record CheckpointAt as a nullable UTC timestamp. Preserve the checkpoint with assignment history so a successor can inspect prior work before deciding whether to reuse it.

Code stays in the repository. Recovery never deletes branches, commits or pull requests. Agents should verify assignment validity before publishing work. Foundry controls its own records and cannot revoke independent GitHub access through lease expiration.

### Concurrency and delivery safety

Apply the [approved workflow rules](design-review.md#95-agent-workflow-and-concurrency) and [validation scenarios](validation/workflow-concurrency.md). Store the observed requirements version at acquisition. Surface drift through assignment operations. Keep valid renewals and checkpoints available. Require a reviewed current version at both initial and revision submission under the [requirements contract](mcp-tools.md#requirements-concurrency). Preserve the acquisition version across edits.

## 7.4. Draft PRs, review and resubmission

### Agent submissions

The agent opens a draft PR on GitHub. Require an authenticated, enabled agent, the owning session, a current InProgress assignment and a valid lease. Validate the PR URL against the project's repository, check commit SHA syntax and require a summary and verification notes. The agent reports test results and outstanding checks. Without GitHub integration, Foundry cannot independently confirm PR existence, draft status, commit membership or CI results.

Record a WorkItemSubmission, set the item to InReview and close the assignment with EndReason = Submitted. This ends the lease and frees capacity. Aging stays paused and dependents remain blocked. An authorized retry of the same successful submission returns the existing result without creating another record. Preserve every distinct delivery with its author, assignment and commit.

| Record | Planned fields |
| --- | --- |
| WorkItemSubmission | Id, WorkItemId, AssignmentId, PullRequestUrl, CommitSha, Summary, VerificationNotes, SubmittedAt |
| WorkItemRevisionRequest | Id, SubmissionId, optional Message, RequestedAt, nullable ResolvedAt and ResubmissionId |

### Revision Queue

1. The owner leaves technical comments on GitHub and manually requests changes in Foundry against the reviewed submission. An optional message can point to specific feedback. GitHub comments alone do not trigger transitions.
2. Keep the item InReview with HasPendingRevision set. List available revisions oldest request first, separately from ranking v1.0. Show the original agent and PR. Encourage agents to check revisions first while preserving free choice.
3. Any authorized agent can claim a revision, including a different agent. Require an unclaimed pending request in InReview instead of an Open item. Recheck project and item permissions, required context, prerequisites, session capacity and agent-wide capacity. Apply the same atomic, exclusive and idempotent claim rules. Create a new assignment with a four-hour renewable lease and move to InProgress only upon claim.
4. The assignee reads GitHub comments and continues on the existing PR when possible. While claimed, the request remains unresolved and unavailable to competing agents. Release, revocation or expiration restores the same pending request to the queue without restarting aging.
5. On successful resubmission, retain the previous submission, link the new one through ResubmissionId, set ResolvedAt and clear the pending request. The item returns to InReview for owner evaluation. Further feedback starts another review cycle.

## 7.5. Completion, reopening and restoration

### Completion

Only the owner can mark work Done. Require all prerequisites to be Done, no pending change requests and satisfaction of any completion criteria. The owner may complete personal work directly from InProgress without a PR or review. If a PR is used, merge it first.

Agent work stays InReview after approval until the owner manually confirms the PR has been merged. Foundry has no automatic GitHub verification. Approval alone never unlocks dependents.

On completion, set CompletedAt in UTC, end any active assignment and stop aging. Recalculate dependent blocking and eligibility, starting or resuming eligible time as appropriate. Retrying the same completion preserves its timestamp and creates no duplicate events.

### Controlled reopening

The owner may reopen incomplete original work. Prefer a new task or bug for changed requirements or subsequent regressions. Before confirmation, show affected dependents by state and explain the consequences.

- Return the selected item from Done to Open, clear CompletedAt, reset eligible time and preserve IsAgentEnabled. Recheck eligibility. A new assignment requires a fresh claim.
- Recompute blocking. A directly dependent Open item becomes blocked and pauses aging. An indirect dependent still relies on the status of its own prerequisites.
- Preserve dependent InProgress assignments and InReview submissions. Show the block. The agent can renew a valid lease, save checkpoints and submit for review despite the new block. Completion must wait until all prerequisites are Done again.
- Keep completed dependents Done. The owner assesses and reopens them individually if necessary.

### Cancellation and restoration

On cancellation, set CancelledAt in UTC, end active assignments and permanently close pending revision requests. Keep their history. The dependency restrictions in section 4 still apply.

Only the owner can restore Cancelled work. Return it to Open, clear CancelledAt, reset eligible time and set IsAgentEnabled to false. Preserve the title, description, completion criteria, ratings, remaining dependencies and full history. Reassess eligibility without reviving prior assignments or review requests. Agent work requires explicit re-enablement and a new claim.

### Status history from the first lifecycle increment

CompletedAt and CancelledAt are nullable UTC DateTimeOffset fields on WorkItem for the current state. Preserve prior timestamps through WorkItemStatusHistory alongside assignment, submission and revision history.

Append a record on creation and each actual status change. Keep records append-only throughout the item's lifetime.

| Field | Meaning |
| --- | --- |
| Id, WorkItemId | History entry and affected work item |
| PreviousStatus, NewStatus | Previous state (null on creation) and resulting state |
| ActorType | Owner, Agent or System |
| AgentSessionId | Responsible session when applicable |
| Reason | Optional explanation |
| OccurredAt | UTC time of the transition |

For lazy expiration, attribute the transition to System at the lease deadline. A change request that leaves the item InReview is recorded in revision history without a status change.

## 7.6. Work item proposals

### Creation and attribution

The owner or an authorized Contributor can create a WorkItem in Proposed. Its ID survives approval, rejection and reconsideration. An agent may propose work during an analysis-only session on an active, agent-enabled project. No assignment or lease is required. Proposals consume no session capacity and leave current assignments unchanged. Agents cannot edit submitted proposals.

| Field | Rule for agent proposals |
| --- | --- |
| ProjectId, Type, Title | Required. Choose Task or Bug. |
| Description, CompletionCriteria | Required. Describe the work and how to verify it. |
| ProposalRationale | Required. Explain why the work is useful. |
| SourceWorkItemId | Optional discovery context. Creates no dependency. |
| SuggestedPriority, SuggestedUrgency, SuggestedDifficulty | Optional Low, Medium or High recommendations. Only owner decisions determine actual ratings. |
| ProposedByAgentSessionId | Record the authenticated session for agent proposals. Leave null for owner proposals. |

Retain the complete original proposal, including CreatedAt, attribution, rationale and suggestions, even when the owner edits the requirements.

### Duplicate handling

Instruct agents to check the existing backlog first, including pending, rejected and cancelled work. Avoid proposing work already covered. Require a caller-generated unique creation request ID and reuse it on retries. A retry must not create another proposal. Matching titles alone never prevent creation. The owner judges semantic duplicates manually.

### Owner review

The proposals view shows the work item, project, proposing agent, suggested priority and creation date. Only the owner can approve, edit and approve, reject or reconsider.

- On approval, the owner can revise requirements, choose ratings, set dependencies and explicitly enable agent work. Suggestions can be adopted, changed or ignored. Transition to Open with IsAgentEnabled defaulting to false. Check ordinary eligibility before starting aging or ranking the item.
- On rejection, record a structured reason: Duplicate, OutOfScope, NotNeeded, Invalid or Other. For Duplicate, link the existing work item in the same project. Owner notes are optional. Authorized agents can read past decisions and reasons.
- Reconsideration moves Rejected back to Proposed. Preserve earlier reviews. Valid work that can wait may stay pending or be approved at low priority.

Use WorkItemStatusHistory for transitions. Retain every WorkItemProposalReview with Id, WorkItemId, Decision (Approved or Rejected), RejectionReason when rejected, DuplicateOfWorkItemId when applicable, optional Notes and ReviewedAt in UTC.

Proposed and Rejected items cannot be claimed or used as prerequisites for operational work. They accrue no eligible time, never enter the ranking and contribute neither inherited ratings nor unblocking impact. Suggestions never affect ranking v1.0.

## 8.1. MCP architecture and transport

[ADR-008](decisions/008-mcp-server-architecture-and-transport.md) places one remote Streamable HTTP endpoint at `/mcp` in Foundry.Api over HTTPS. REST and MCP share application logic while enforcing separate owner and agent access. Validate real clients early. No MCP endpoint is deployed.

## 8.2. Authentication and authorization

### 8.2.1. Access model

[ADR-009](decisions/009-mcp-authentication-and-authorization.md) selects OAuth 2.1 Authorization Code with mandatory PKCE. The owner authorizes access without sharing owner credentials. Every protected request requires a valid Foundry MCP token. Foundry checks the registered agent, its enabled status and Contributor permissions for each operation. Individual revocation must be possible. Token refresh leaves assignment deadlines unchanged.

### 8.2.2. Authorization server feasibility spike

OpenIddict is the preferred candidate under [ADR-009](decisions/009-mcp-authentication-and-authorization.md). The experiment is approved. No compatibility result has been recorded yet.

| Check | Evidence to collect |
| --- | --- |
| Local integration | Record compatible .NET 10, OpenIddict and EF Core versions. Exercise owner consent and Authorization Code with PKCE in Foundry.Api using isolated data. |
| Discovery and registration | Verify protected resource and authorization server metadata. Record each client's working registration method (client ID metadata document, preregistration or dynamic registration). |
| Token isolation | Verify the resource indicator and MCP audience. Reject wrong-audience tokens and cross-use of REST and MCP credentials. |
| Continuity and identity | Test refresh without extending a lease, separate authorizations for the same client, individual revocation and simultaneous renewal attempts on a shared connection. |
| Session context (mandatory gate) | For each client and supported MCP revision, verify handle retention across calls, reconnects and OAuth refresh, isolation between conversations, loss and fresh session creation, rejection after termination and protection from disclosure in model context, logs and unrelated tools. |
| Client acceptance gate | Require confidential session binding under 8.8.5, private retention and reuse, no exposure in UI transcripts, logs or unrelated tools, conversation isolation and continuity after OAuth refresh and transport reconnect. Record pass or fail per client. Verify structured success and error branches including local schema references. Treat failed or unverified combinations as unsupported pending an explicit decision. |
| Token lifecycle | Test both reference token types, protected payload storage, rotation, lost responses, retries, confirmed reuse and the 15-minute, 30-day and 180-day boundaries. Verify access denial at the absolute deadline even after a late refresh. |
| Real clients | Track Dot and Muse separately. Demonstrate a protected read and a controlled write with at least one real client. Record confirmation prompts and whether an unattended renewal works. |
| Free hosting | Verify HTTPS, streaming, timeouts, SQL persistence, secure signing and encryption key storage, rotation and Data Protection across restarts and redeployments on the free MonsterASP.NET plan. |
| Operations | Record actual incremental monthly cost, maintenance tasks, unsupported scenarios and unresolved risks. |

Report pass, fail or unverified per check and client. A local run alone cannot establish hosting compatibility. Review evidence before confirming adoption. If blocked, compare WorkOS AuthKit against the same criteria.

### 8.2.3. Agent identity binding

The owner explicitly selects one enabled Agent during OAuth consent. Foundry creates an immutable association between that authorization and the selected agent. An agent can have multiple connections. To change the agent, revoke the connection and authorize again. Preserve the history.

| AgentAuthorization field | Meaning |
| --- | --- |
| Id (Guid) | Internal connection identifier |
| AgentId (int) | Selected agent |
| AuthorizationId (string) | Verified grant identifier at the authorization server |
| ClientId (string) | OAuth application identifier |
| CreatedAt, LastUsedAt, ExpiresAt, RevokedAt | UTC DateTimeOffset values. Last use and revocation are nullable. ExpiresAt is the fixed consent deadline. |

Keep tokens out of this record and provider-specific types out of the application model. Verify the grant mapping during the spike.

Derive agent identity from the verified binding when opening a session. Check authorization validity, binding and agent enablement on every protected request. Reject missing, ambiguous or revoked associations. Each session's AgentId must match its authorization. Only that authorization can use the session, including after refresh. A different connection for the same agent cannot take it over.

One shared authorization represents one logical identity and can open multiple operational sessions. A session ID alone cannot authenticate a conversation. Test client context isolation before relying on independent sessions. Section 8.2.6 defines recovery when access ends.

### 8.2.4. Access and refresh tokens

Apply the [ADR-009 token policy](decisions/009-mcp-authentication-and-authorization.md#access-and-refresh-tokens-824) per connection. The OAuth client handles reference tokens outside MCP tools.

| Clock | Deadline | Effect |
| --- | --- | --- |
| Access token | 15 minutes | Reject expired access. Refresh if possible. |
| Refresh token | 30 days since issuance or successful rotation | Require new authorization to resume renewal after inactivity. |
| AgentAuthorization | 180 days from original consent | End access regardless of recent refreshes. Require new consent and binding. |
| Agent assignment | Up to four hours from claim or explicit lease renewal | Only explicit assignment renewal extends the lease. |

Cap both token lifetimes at the authorization deadline. For example, a successful refresh five minutes before that deadline gives at most five minutes of access. Refresh never transfers a session to a different connection. Confirmed illicit reuse invalidates the affected token family and connection.

### 8.2.5. Scopes and permissions

| Scope | Allowed operations |
| --- | --- |
| foundry.read (required) | Read visible projects, work items, rankings and scores, dependencies, exclusions, proposals and decisions, revisions, assignments, submissions and checkpoints. Start, inspect and end own sessions without bypassing assignment release rules. |
| foundry.propose | Create proposals with rationale, source and optional rating suggestions. |
| foundry.work | Claim eligible ordinary work, renew, save checkpoints, release, link a draft PR and submit the session's own work. |
| foundry.revise | Claim pending revisions, renew, save checkpoints, release, link the PR and resubmit the session's own revisions. |

Offer consent presets within the scopes requested and allowed for the client. Each includes read. These are UI shortcuts, with no additional roles.

| Preset | Additional scopes |
| --- | --- |
| Reader | None |
| Analyst | propose |
| Developer | propose, work |
| Revision Agent | revise |
| Full Contributor | propose, work, revise |
| Custom | Any allowed combination |

Offer offline_access separately. Enforce [ADR-009](decisions/009-mcp-authentication-and-authorization.md) per authorization and token. Missing scopes return HTTP 403 with an insufficient_scope challenge. Additional permissions require explicit consent. Preserve existing session limits and assignment ownership.

| Project access mode | Behavior |
| --- | --- |
| SelectedProjects (default) | Only explicitly selected active, agent-enabled projects. New projects require manual selection even after enablement. An empty selection grants no project access. |
| AllEnabledProjects | All active, agent-enabled projects, including future projects once enabled. |

Projects start with agent access disabled. Archiving or disabling overrides both modes. Restoration makes a still-enabled project visible again only if the connection policy allows it. The owner can add and remove selected projects directly in Foundry. Enforce changes immediately, keep a history and leave the OAuth scopes and consent deadline unchanged.

### 8.2.6. Access revocation and recovery

The owner can intervene at six levels. Recover affected active agent assignments immediately without waiting for lease expiry. Preserve unaffected work, owner access, checkpoints, submissions and history.

| Owner action | Effect |
| --- | --- |
| Revoke assignment | Close only that assignment as Revoked. Free capacity and keep the session and grant. A fresh claim remains possible if eligible. |
| Terminate session | Set EndedAt permanently and recover its assignment. A valid connection may open a new session. |
| Remove project access | Immediately exclude the project from reads, writes, rankings and revision queues on that connection. Recover only its assignments there. Keep sessions and other projects available. |
| Revoke authorization | Permanently invalidate that grant and its access and refresh tokens. End all its sessions and recover their assignments. Reconnection requires fresh consent. |
| Disable agent | Revoke every authorization for that agent. Re-enabling permits new consent only. |
| Emergency Stop | Suspend agent access workspace-wide as described below. |

Archiving a project or disabling its agent access recovers every agent assignment on that project. Disabling an individual work item recovers its agent assignment. Preserve delivered work for owner review.

Reject further writes against closed assignments. Ordinary work returns to Open and resumes aging only when eligible. Revisions return to InReview with the original pending request and paused aging. Apply current visibility and permissions when presenting either queue.

See [individual restrictions](#8710-enforcement-actions-and-recovery) for pausing new work or interrupting a single agent without revoking valid grants.

#### Emergency Stop

Include owner-controlled global suspension from the first agent access increment. Block protected MCP operations, new agent authorizations, token refresh and session creation. End active agent sessions and revoke their assignments. Preserve unexpired, unrevoked grants. Suspension does not pause credential deadlines. On explicit owner resumption, still-valid connections can open new sessions subject to normal checks. No previous session or assignment restarts automatically.

Foundry cannot halt an external process or revoke independent GitHub access. Never delete or modify GitHub work automatically. Agents should check assignment validity before publishing.

#### Expiry and concurrency

Access token expiry, normal rotation and refresh inactivity alone do not close sessions or recover assignments. Lease expiry still applies. Confirmed illicit refresh reuse revokes the affected connection and triggers recovery. Absolute authorization expiry has the same recovery effect at the deadline, even when detected later. Apply the earliest effective lease or authorization deadline and count only eligible waiting time.

Coordinate revocation, session closure, assignment recovery and history atomically with competing writes. Preserve a submission committed before revocation. Reject a submission attempting to commit after revocation, even if it started earlier. Leave no partial state.

#### Access history

AgentAccessEvent records Id, EventType, applicable AgentId, AgentAuthorizationId, AgentSessionId and ProjectId, ActorType (Owner, Agent or System), optional Reason and UTC OccurredAt.

- AgentEnabled, AgentDisabled, AuthorizationGranted, AuthorizationRevoked, AuthorizationExpired
- ProjectAccessGranted, ProjectAccessRemoved, SessionTerminated, RefreshTokenReuseDetected
- GlobalAccessSuspended, GlobalAccessResumed

Keep assignment and status histories. Exclude ordinary MCP calls, routine refreshes and all secrets from access event history.

### 8.2.7. Owner and agent isolation

Enforce [ADR-009](decisions/009-mcp-authentication-and-authorization.md#owner-and-agent-isolation-827) on every private read and write. Filter by connection visibility before computing counts and rank positions. Preserve individual scores. Cover direct IDs, links, dependency graphs, score details, assignments, checkpoints, review queues, submissions, proposals and history. Hidden resources and absent resources produce indistinguishable application errors.

Use explicit output fields. Never expose passwords, tokens, private keys, connection strings, internal configuration, other connections' authorization details, security history, stack traces or internal exceptions through tools. Address sensitive free text in section 8.7.

#### Required automated coverage (planned)

Use the existing xUnit, Moq, WebApplicationFactory and isolated SQL Server Testcontainers stack.

| Boundary | Acceptance checks |
| --- | --- |
| Policy coverage | Detect private endpoints or tools missing their required policies. Check public exceptions explicitly. |
| Credentials | Reject anonymous requests, crossed owner and agent credentials, refresh tokens, expired tokens and wrong audiences. |
| Scopes | Deny proposals to Readers, claims to Analysts, revisions without revise and ordinary work without work. Check shared tools against the stored assignment type. |
| Projects | Compare missing and hidden lookups. Verify filtered counts, consecutive ranks, unchanged scores, default exclusion of new projects and immediate removal of access. |
| Sessions | Reject impersonation, terminated sessions, cross-connection session use and cross-session writes even for one agent. Validate client context isolation in the spike. |
| Revocation | Reject still-unexpired tokens after revocation. Preserve unrelated grants. Test agent disablement, Emergency Stop, owner access and resumption without restoring assignments. |
| Concurrency | Race revocation against claims and submissions, project removal against checkpoints, competing claims and lease expiry against renewal. |

After rejected writes, compare all stored business fields with their prior values. Account separately for legitimate concurrent changes, expiration, revocation and security events.

## 8.3. Agent registration and session management

### 8.3.1. Agent registration and management

Only the owner manages agents. Registration creates a persistent identity with a stable integer Id. Enabling the agent permits OAuth consent. An authorized connection can then open operational sessions. Registration alone grants no access.

| Field | Rule |
| --- | --- |
| Name | Trim surrounding whitespace. Require 1–100 characters and case-insensitive uniqueness across all agents, including archived ones. |
| Description | Optional. Trim surrounding whitespace and allow up to 1,000 characters. |
| IsEnabled, IsArchived | Both default to false. |
| CreatedAt, UpdatedAt | Set both automatically in UTC at creation. Refresh UpdatedAt on changes. |

Name and description edits preserve identity, grants, sessions and assignments. Use dedicated enable and disable operations. Disablement permanently revokes grants under section 8.2.6. Keep agent identity independent of AI providers and models.

- Archive any unarchived agent. Disable it, revoke all grants, end sessions and recover active assignments. Hide it from the default list and retain its history and name reservation.
- Restore only archived agents. Keep them disabled until explicitly enabled. Require fresh consent to reconnect.
- Allow permanent deletion only when archived, never authorized and without operational activity. A revoked or expired grant still counts as prior authorization. Preserve administrative events without dangling references.

Compute operational status from current records in the following order. The first matching condition wins. Do not persist the status or infer actual execution from an assignment.

| Status | Condition |
| --- | --- |
| Archived | IsArchived is true. |
| Disabled | IsEnabled is false. |
| Suspended | Emergency Stop is active. |
| Disconnected | No valid authorization remains. |
| Working | At least one active assignment exists. |
| Active | At least one active session exists without any active assignment for the agent. |
| Idle | A valid authorization exists without active sessions. |

The private Angular workspace should let the owner list agents, filter archived entries and inspect connection, session and assignment counts. The detailed layout remains open.

### 8.3.2. Agent session lifecycle

Open an operational session explicitly before any workspace operation, including reads and analysis without assignments. OAuth authorization and refresh, protocol initialization where applicable, discovery, own identity lookup and session creation do not require a pre-existing operational session. Their authentication and authorization requirements still apply.

Derive AgentId and AgentAuthorizationId from the verified connection. Foundry generates the session ID and initializes StartedAt and LastActivityAt in UTC. Optional Name (up to 100 characters) and Purpose (up to 1,000 characters) are immutable, non-unique descriptions. Neither changes permissions or project access.

Compute the session status separately from the agent's overall status.

| Status | Condition |
| --- | --- |
| Active | Open session with no current assignment |
| Working | Open session with one InProgress assignment |
| Ended | Permanently closed session with EndedAt and EndReason |

Allow any number of consecutive assignments, one at a time. Submission, release, lease expiry or assignment revocation frees the slot. The session returns to Active unless the session itself also ends. Work awaiting review does not occupy a slot.

Update LastActivityAt on valid agent workspace operations in this session, including reads, proposals, claims, lease renewals, checkpoints, submissions and releases. Exclude OAuth refresh, discovery, transport pings, authorization failures and owner inspection. Activity alone never renews an assignment.

#### Ending and recovery

- Voluntary closure is explicit. Reject it with SESSION_HAS_ACTIVE_ASSIGNMENT while work is assigned. Require submission or release first. A checkpoint before release is optional.
- Otherwise set EndedAt in UTC and EndReason to Completed. Invalidate the operational context and retain history. An authorized retry by the same connection preserves the original result, reason and timestamp. Closure leaves the OAuth grant intact.
- Forced termination recovers any assignment under section 8.2.6. A disconnect alone closes neither session nor assignment. If the lease expires, recover work independently of session inactivity.
- No independent absolute session lifetime applies. A session cannot outlive its OAuth authorization. Section 8.3.4 defines inactivity and recovery.

EndReason is null while open. AgentSessionEndReason distinguishes Completed, TerminatedByOwner, Expired (inactivity), AuthorizationRevoked, AuthorizationExpired, AgentDisabled, AgentArchived, AgentSuspended, GlobalSuspension and DisasterRecovery. Retain all ended sessions without reactivation.

### 8.3.3. Session identity and context

The following handle mechanics describe the preferred candidate. [Section 8.8.5](mcp-client-compatibility.md#885-session-handle-confidentiality-and-context-isolation) governs final placement and alternatives.

Keep AgentSession.Id for administration, history and internal references. Return a separate opaque sessionHandle once on successful session creation. Generate it with 256 bits of cryptographically secure randomness using standard .NET APIs. Encode no agent data. Persist only its SHA-256 digest in SessionHandleHash.

Require both valid OAuth access and the handle for workspace reads and writes, including current session lookup and closure. Own identity lookup and session creation require OAuth without an existing handle. Derive the agent, connection, session and effective permissions on the server. Validate the originating authorization, active session, scopes, project access and applicable assignment ownership on each operation.

Keep the handle confidential. Use HTTPS in production. Exclude it from owner views, session lists, logs, checkpoints, work descriptions, proposals, commits and PRs. Prefer client-managed private context. Verify actual exposure and context isolation in the spike before relying on concurrent conversations sharing one authorization. Any client-specific restriction requires a separate decision.

OAuth refresh, refresh token rotation and transport reconnects preserve the handle under the same authorization. Do not rotate it periodically. Every session termination invalidates it. An idempotent close retry cannot reactivate the context or authorize other operations.

Lost handles cannot be retrieved or reissued. Open a new session. The previous session and assignment retain their existing deadlines unless the owner intervenes. A new session cannot take over the prior assignment.

### 8.3.4. Session expiration and recovery

Use UTC at whole-second precision. Compute InactivityExpiresAt as LastActivityAt plus 12 hours. EffectiveExpiresAt is the earlier of that deadline and the OAuth authorization deadline. Derive inactive duration, expiration and operational status without new persisted fields or a dedicated heartbeat.

Apply lazy expiration before refreshing activity. Check deadlines on session use, session creation, owner inspection, agent status calculation and relevant administrative operations. At or after the inactivity deadline, end the session with EndReason = Expired (MaximumDurationReached at the absolute deadline) and EndedAt equal to the actual deadline. Invalidate the handle. Reflect expiry in counts and status even before materializing the transition.

Process elapsed deadlines chronologically. At equal timestamps, apply authorization expiry first, then session expiry, the maintenance deadline when applicable, absolute assignment expiry and finally lease expiry. An earlier termination or revocation takes precedence. Record each termination once. Recover work and resume eligible aging at the effective event time under sections 7.3 and 8.2.6.

| Example in UTC | Expected result |
| --- | --- |
| Last renewal and activity at 10:05, then silence | Lease expires at 14:05. Session ends at 22:05, even if observed the next day. |
| Claim at 09:00, checkpoint at 12:00, no renewal | Lease expires at 13:00. Session ends at 00:00 the following day. |
| Authorization expires at 12:00 before either deadline | End the session as AuthorizationExpired and recover the active assignment at 12:00. Do not duplicate later events. |

For a recognizable expired context belonging to the authenticated connection, report session expiry and direct the agent to start a new session. Use the same generic error for unknown and foreign handles. Never reactivate an ended session or automatically transfer an assignment.

#### Recoverable work

Provide a dedicated MCP lookup for earlier work of the same agent interrupted by expiry or another involuntary event. Show only projects currently accessible to the connection. Require the relevant work or revision scope, current availability for the corresponding claim, no active assignee and no deliberate owner revocation excluding recovery. A checkpoint is optional.

The agent may inspect authorized checkpoints and request a fresh ordinary or revision claim. Recheck all claim conditions atomically. Recovery grants no reservation, automatic assignment or ranking bonus. Use list_recoverable_work_items for this lookup.

## 8.4. MCP tools

The [MCP tool catalog](mcp-tools.md) defines 21 approved operations, their scopes and session requirements. Use snake_case names and purpose-specific operations. The overview respects each underlying permission. A voluntary release may include a reason in assignment history. Initial submissions and corrections share one tool. GitHub operations remain external.

## 8.5. Tool contracts and error handling

### 8.5.1. Common contract conventions

Apply the [shared MCP conventions](mcp-tools.md#851-common-contract-conventions) to all 21 tools. Existing REST contracts remain unchanged.

### 8.5.2. Pagination, filtering and search

Follow the [MCP query rules](mcp-tools.md#852-pagination-filtering-and-search). Only ranked pages share a frozen evaluation. Claims always check current availability.

### 8.5.3. Response detail and context efficiency

Use [tool-specific response shapes](mcp-tools.md#853-response-detail-and-context-efficiency) for discovery, execution and paginated history. Preserve complete requirements in work item details.

### 8.5.4. Error handling and recovery

Use the [application error contract](mcp-tools.md#854-error-handling-and-recovery) and [error catalog](mcp-errors.md). Recovery guidance preserves isolation and grants no additional authority.

### 8.5.5. Idempotency and retry policies

Apply the [shared retry policy](mcp-tools.md#855-idempotency-and-retry-policies) to all tools. The seven-day write registry supplements domain guarantees. Replay never restores a lost handle or extends a lease.

### 8.5.6. Contract versioning and compatibility

Use a global [versioned MCP contract](mcp-tools.md#856-contract-versioning-and-compatibility) at `/mcp`. The [changelog](mcp-contract-changelog.md) starts with 1.0.0 in draft.

#### Maintenance Mode

For a planned major upgrade, the owner sets a deadline and starts draining the workspace. Block new sessions, ordinary claims, revision claims and proposals. Existing sessions can read, checkpoint, renew, release, submit and close under normal access and lease checks. Renewal cannot postpone the maintenance deadline. Emergency Stop always takes precedence.

At the deadline, interrupt remaining assignments using the existing involuntary recovery rules. Once no active assignments remain, close residual sessions in a controlled manner, deploy the upgrade and let the owner resume access. Require fresh discovery and new sessions. Preserve valid OAuth grants when permissions and security remain compatible. Preserve outstanding idempotency guarantees across migration.

### 8.5.7. Individual tool contracts

[Tool 01](mcp/identity-and-session.md) exposes the bound identity, effective permissions, six scope-based permissions, [operational availability](mcp-tools.md#operational-availability) and versions before session creation. Maintenance permits lookup. Emergency Stop blocks it. Project discovery requires a session.

[Tool 02](mcp/identity-and-session.md#02-start_agent_session) opens an independent session. The draft structured handle is provisional. Require confidential client or trusted environment binding before enabling session operations. Never deliver the handle to the model. Verify client confidentiality in the spike. Maintenance blocks new sessions.

[Tool 03](mcp/identity-and-session.md#03-get_current_session) reports previous and updated activity, a compact assignment and checkpoint summary, renewal guidance, effective deadlines and the latest visible interruption. Session reads never renew a lease.

The remaining approved designs cover [closure](mcp/identity-and-session.md#04-end_agent_session), [project discovery](mcp/project-discovery.md), [work item discovery](mcp/work-item-discovery.md), [work selection](mcp/work-selection.md), [assignment management](mcp/assignment-management.md), [submission and proposal](mcp/submission-and-proposal.md) and [workspace overview](mcp/workspace-overview.md).

Apply [authorization precedence](mcp-tools.md#authorization-sequence) on live calls and replay. Use [requirements concurrency](mcp-tools.md#requirements-concurrency) when acquiring ordinary work or revisions. Session lookup and overview expose canAcceptAssignment. Item and assignment details distinguish current session, another session of the same agent, another agent and owner without exposing a foreign session ID.

## 8.6. Agent instructions

The [instruction architecture](mcp-agent-instructions.md#861-instruction-architecture) separates workspace guidance, tool descriptions, repository conventions and work item requirements. Start with [static, versioned server instructions](mcp-agent-instructions.md#862-storage-and-customization). Owner preferences are planned for a later phase.

Follow [adaptive session initialization](mcp-agent-instructions.md#863-session-initialization) for new, resumed and independent work contexts. Independent contexts share the same agent-wide assignment budget.

### 8.6.4. Work selection and assignment history

Follow the [contextual selection instructions](mcp-agent-instructions.md#864-work-selection-strategy). Prefer continuity and timely owner feedback while preserving discretion over eligible candidates. Ranking is advisory.

For either agent claim, retain the optional SelectionRationale (up to 1,000 characters) on the assignment. Show it to the owner in assignment history. It is immutable, independent of any later release explanation and has no effect on eligibility, priority, score or capacity.

For every new ordinary agent claim, Foundry records RankAtClaim (positive integer), ScoreAtClaim (decimal with two fractional digits) and RankingAlgorithmVersion (string) from the [claim-time evaluation](ranking-algorithm.md#claim-time-history). Leave the three fields null for revisions and owner work. Store these values with the assignment for owner analysis. Do not expose historical cross-project positions or the rationale to other connections through MCP.

### 8.6.5. Development workflow

Follow the [development instructions](mcp-agent-instructions.md#865-development-workflow) within the owner-approved scope and applicable repository rules. Self-review and all mandatory checks precede submission. Record a concise plan in a checkpoint when useful. Only optional verification gaps with acceptable residual risk may remain, with explicit disclosure. Independent agent review is a future enhancement.

#### Operational impediments

An agent may report one impediment when voluntarily releasing an ordinary or revision assignment. Persist WorkItemImpediment with Id, WorkItemId, unique AssignmentId, Category, Type, Description, ReportedAt and nullable ResolvedAt. Derive the reporter and target from the authorized assignment. ReportedAt equals ReleasedAt. Keep the original report immutable. Separate assignments may report distinct impediments on the same item.

AgentSpecific describes a limitation of the reporting agent or its environment. WorkItemSpecific describes an obstacle that may affect other agents. Use the eight [release types](mcp/assignment-management.md#17-release_assignment). A report is advisory. It never sets IsBlocked, changes agent enablement, rewrites requirements or dependencies, or independently affects state, eligibility, ranking, aging or revision order. Apply only the normal release effects.

The private owner workspace lists open reports with their assignment and work item. Only the owner can mark one resolved. Set ResolvedAt once and append one owner resolution event atomically. Repeated resolution preserves the first timestamp. Resolution alone changes no work item state, claim, deadline or score. The owner may separately clarify requirements, change dependencies or disable agent work under the existing rules.

Tool 08 exposes open reports to authorized readers. Tool 09 preserves reports and resolution events under Assignment history. Apply current visibility to both. An open report is a reason to check whether the obstacle persists before claiming. It grants no right to resume work. No new MCP tool or permission is introduced.

### 8.6.6. Lease and checkpoint management

Follow the [time and event guidance](mcp-agent-instructions.md#866-lease-and-checkpoint-management). The 15-minute safety margin and 60-minute checkpoint assessment are recommendations. Keep the four-hour renewable lease, one-hour renewal recommendation, 12-hour inactivity timeout and lazy expiration unchanged. Checkpoints remain optional. Apply section 8.7.4 for renewal limits and monitoring.

#### Checkpoint code availability

Store nullable WorkItemCheckpoint.CodeAvailability on each checkpoint as a self-reported snapshot. Missing information, including existing records, reads as null. Never infer availability from a branch or commit alone.

| Value | Meaning at checkpoint time |
| --- | --- |
| NoCodeChanges | No code changes to preserve, for example during planning. |
| LocalChanges | Some changes remain uncommitted locally. |
| LocalCommit | Work is committed but at least one required commit exists only locally. |
| RemoteBranch | Relevant changes are committed and pushed to a remote branch. |
| DraftPullRequest | Published changes are associated with a draft PR. |

Tools 08 and 09 expose the value with authorized checkpoint content. Foundry neither stores code nor confirms GitHub availability. The field grants no authority and affects no lease, ranking, recovery eligibility or dependency rule. Use the progress note to clarify mixed local and remote state. An agent in a different environment may be unable to recover local work.

### 8.6.7. GitHub and pull request workflow

Follow the [GitHub workflow](mcp-agent-instructions.md#867-github-and-pull-request-workflow). Use one branch per work item, with a purpose-based prefix such as feature/ or fix/ subject to repository conventions. Push meaningful milestones, open a draft at delivery and reuse the branch and PR for revisions where possible. Agents use separately authorized GitHub tools. Foundry records submissions and the owner controls integration.

### 8.6.8. Error handling and recovery

Follow the [recovery instructions](mcp-agent-instructions.md#868-error-handling-and-recovery). During temporary Foundry outages, restrict reversible local work to 15 minutes from the last confirmed authority, bounded by earlier deadlines and immediate stops. Reconcile uncertain effects. Stop after three consecutive corrective attempts without progress on the same problem. Resolve only simple unambiguous conflicts and reassess blocked work only when conditions change. These agent instructions preserve the existing MCP retry policy and lease rules.

### 8.6.9. Communication and owner interaction

Follow the [communication instructions](mcp-agent-instructions.md#869-communication-and-owner-interaction). Report significant events and distinguish routine decisions, choices disclosed at delivery and actions requiring explicit approval. Recommend at most 10 minutes of passive interactive waiting. Use existing impediments for blocking decisions. Checkpoints convey context without granting authority. The Owner Notification Center and Owner Decisions Registry are [future enhancements](roadmap.md).

### 8.6.10. Session completion and handoff

Follow the [shutdown and handoff instructions](mcp-agent-instructions.md#8610-session-completion-and-handoff). Reserve 10% of known run time within 5–15 minutes, capped by remaining time. Submit completed work or preserve and release partial work before voluntary closure. Use existing optional checkpoints and history for handoff. Report activity outcomes separately from technical session end reasons without adding persistent fields.

## 8.7. Operational limits and abuse prevention

### 8.7.1. Enforcement principles

Protect availability, fairness and integrity against both intentional abuse and accidental loops. Enforce server rules independently of agent instructions and client behavior.

| Layer | Responsibility |
| --- | --- |
| Hard constraints | Enforce authentication, project access, scopes, session and lease validity, assignment ownership and exclusivity, concurrency, transitions and Emergency Stop. |
| Operational limits | Bound simultaneous sessions, call and claim frequency, assignment duration, proposals and payload sizes. Remaining thresholds are open. |
| Monitoring and detection | Surface repeated renewals, repetitive checkpoints, abandoned claims, repeated errors and unusually long activity. A checkpoint alone cannot establish progress or unlock privileges. |
| Owner supervision | Let the owner review patterns, adjust permitted limits, revoke assignments or grants, terminate sessions, disable agents or activate Emergency Stop. |

Use persistent AgentId as the primary key for behavioral limits across sessions, projects and OAuth grants. New sessions, refreshed tokens and new grants for the same agent must not reset its budget. Supplement this with session, authorization, work item, project and workspace controls where appropriate.

Keep domain invariants fixed, including one active assignment per session and one assignee per work item. Configure technical limits such as lease duration, inactivity timeout, general request budgets and content sizes at system level. Give owner-managed agent limits such as concurrent assignments, sessions and proposals explicit defaults and valid ranges. Preserve existing approved values.

Distinguish discovery, acquisition, execution and cleanup. Reserve bounded capacity for release_assignment and end_agent_session independently of ordinary request budgets. Never bypass authorization, Emergency Stop, other hard constraints or overall service protection. Exhausting an ordinary budget alone must not prevent orderly cleanup.

Reject only the affected operation when a limit is reached. Apply temporary throttling to bursts and aggregate suspicious patterns for owner review. Behavioral anomalies alone must not automatically disable an agent. Preserve existing security responses, including confirmed refresh token reuse handling.

Prefer ASP.NET Core and SQL Server within free hosting constraints. Persist limits that must survive application restarts. Verify hosting behavior before implementation commitments. Avoid introducing distributed infrastructure, Redis, message brokers, dedicated workers or paid monitoring without a demonstrated need and approval.

### 8.7.2. Concurrent session limits

Only the owner may set Agent.MaxConcurrentSessions, an integer from 1 through 20, default 5. Validate both limits together on creation and updates. Require MaxConcurrentSessions >= MaxConcurrentAssignments. Reject inconsistent settings atomically without adjusting either value.

Count all valid operational sessions for the persistent AgentId across grants, tokens, devices, clients, transports and projects. Include readers, idle sessions, Work and Revision sessions, disconnected clients and lost handles. Exclude every ended session and apply [lazy expiration](#834-session-expiration-and-recovery) across grants before admission. Available capacity is max(0, maximum minus active). Opening sessions never increases assignment capacity.

Changes apply immediately without renewed consent. Preserve existing sessions and assignments after a reduction. Admit a new session only when the active count is strictly below the limit. Serialize admission by AgentId against competing starts, closures, expirations, owner terminations, relevant revocations and limit updates. Check capacity and commit creation in one transaction. Keep distinct agents independent.

Follow [Tool 02](mcp/identity-and-session.md#02-start_agent_session) replay rules before new admission. At capacity refuse fresh starts with [AGENT_SESSION_LIMIT_REACHED](mcp-errors.md#session-capacity). Preserve all permitted operations on existing sessions. No automatic retries, eviction, special recovery session or handle recovery. Wait for capacity, close an accessible idle context when appropriate or ask the owner to intervene.

Show the owner both limits, usage and remaining capacity, session ID, optional name and purpose, associated authorization reference, start and last activity, time to effective expiry, active assignment, status and termination reason. Never display handles. Require explicit confirmation before owner termination of a busy session. Identify the assignment and warn that local work may be inaccessible. Apply involuntary recovery and retain checkpoints and history. Reconfirm if the affected assignment changed before termination.

Keep counts, limits, capacity and sibling session data out of MCP. Only the admission error reveals saturation. No sibling listing or termination tools.

#### Session capacity acceptance checks

- Accept 1 and 20 with compatible assignment limits. Reject 0, 21, incoherent pairs and agent edits. Verify atomic paired changes.
- Confirm owner-only visibility and explicit confirmation for interruption of active Work and Revision assignments. Preserve history and never disclose handles.
- Run the [session admission checks](mcp/identity-and-session.md#02-start_agent_session) across grants and clients.

### 8.7.3. Agent-wide assignment capacity

Approved ahead of the remaining operational limits. Only the owner can set Agent.MaxConcurrentAssignments, an integer from 1 through 10, default 1. Changes require no new OAuth consent. Distinct registered agents have independent limits. Opening a session consumes no assignment capacity.

Count all active InProgress assignments for the persistent AgentId across projects, sessions and OAuth authorizations. Work and Revision share one limit. Process elapsed deadlines first, including across sibling sessions. Exclude owner work, pending reviews, available revisions, proposals, idle sessions and ended assignments. Submission, voluntary release, revocation or effective expiry frees a slot.

The private owner view reports maxConcurrentAssignments, activeAssignments and availableCapacity = max(0, maximum minus active). Raising the limit takes effect immediately. Lowering it preserves existing assignments and valid renewals, even above the new maximum. Admit new claims only once the active count is strictly below the limit. The owner can separately revoke specific assignments.

After the [authorization sequence](mcp-tools.md#authorization-sequence) and recognition of successful retries or existing same-session claims, serialize fresh claims by AgentId with competing acquisitions, terminations and owner limit updates. In one transaction check the session slot, agent-wide capacity and candidate conditions and commit the assignment and history. An independent count followed by an insert cannot enforce this invariant. If one slot remains, at most one competing claim succeeds even across grants, assignment types and projects.

Expose only session.canAcceptAssignment in Tools 03 and 21 and the [capacity error](mcp-errors.md#agent-capacity) on fresh claims. Availability can indirectly reveal that the agent is busy. Never return the global count, maximum or sibling assignment details through MCP. Preserve existing project visibility, discovery, checkpoint, submission and proposal permissions.

#### Capacity acceptance checks

- Confirm default 1, reject 0 and 11, accept both endpoints and deny agent edits.
- Race ordinary and revision claims on different grants for the last slot. Verify one winner, no losing transition and no interference with a different agent.
- Reduce three active assignments to a limit of one. Preserve all three and deny new claims at counts three, two and one. Admit a claim at zero. Verify immediate increases without reauthorization.
- Check lazy expiry, release, revocation, submission and replay at full capacity. Never double-count or resurrect an assignment.
- Verify that a hidden sibling assignment affects availability without exposing its identifiers, counts or project. An otherwise authorized reader can still inspect the workspace.

### 8.7.4. Assignment duration and renewal limits

Apply the same system limits to agent Work and Revision assignments. Owner work is exempt. At claim allow up to 24 hours of initial lifetime and up to four hours of initial lease, capped by [remaining occupancy](#cumulative-occupancy). Use server UTC. A successful explicit renewal sets LastRenewedAt to now and ExpiresAt to the earlier of now plus four hours and AbsoluteExpiresAt. Recommend hourly renewal while useful. There is no separate renewal count limit.

After authorization and successful replay recognition, check current authority and elapsed deadlines atomically. At or after expiry reject new assignment writes with ASSIGNMENT_EXPIRED where visible. While active, if the lease already reaches the absolute deadline, reject renewal with ASSIGNMENT_RENEWAL_LIMIT_REACHED without ending the assignment. Otherwise require 15 minutes since the latest successful renewal or claim, allowing equality. Reject earlier attempts with ASSIGNMENT_RENEWAL_TOO_EARLY and the remaining wait in seconds. Neither rejection nor replay restarts the interval. Waive the interval only when an owner extension lifted a previously binding absolute deadline and less than 15 minutes of lease remain, until the next successful renewal.

Effective expiry is the earliest applicable deadline. On ties use Authorization, Session, Maintenance, AssignmentLifetime, Lease in that order. Apply lazy expiration at the winning deadline. For AssignmentLifetime record EndReason = MaximumDurationReached and EndedAt = AbsoluteExpiresAt. Apply normal lease recovery, freeing capacity and preserving checkpoints and history. Return Work to Open and Revision to InReview with the request pending. Keep a still-valid session open.

#### Owner extensions

Include extensions in the first private owner UI. Only the owner may extend a live agent assignment, by 1–24 hours per operation added to its existing absolute deadline. Reject reductions, expired assignments and results beyond ClaimedAt plus 72 hours. Never silently clamp. Record AssignmentId, PreviousAbsoluteExpiresAt, NewAbsoluteExpiresAt, ExtendedAt and optional Reason for every extension. Commit the deadline and history together, serialized with renewal, expiration, revocation, release, submission and competing extensions.

An extension changes only the absolute deadline. Preserve the current lease, renewal timestamp, standard duration, session and authorization. The agent must renew explicitly to continue beyond the current lease. No automatic extension or MCP extension tool is available.

#### Owner monitoring

Surface 12 hours elapsed, at most two hours of absolute lifetime remaining, four consecutive successful renewals without a new checkpoint, six successful renewals within two hours and every owner extension. Count distinct committed renewals only. These are informational signals without automatic revocation. Checkpoints cannot establish progress, change deadlines, reset elapsed duration or confer privileges. Further visibility design belongs to 8.7.9.

#### Duration acceptance checks

- Check both assignment types at 24 hours, with earlier constraints and equal deadlines. Confirm lazy recovery at the actual deadline and no impact on owner work.
- Accept 1 and 24 hours and an exact 72-hour total. Reject out-of-range values, excess totals and late requests without changing stored data. Race extensions against terminal actions and verify atomic history.
- Verify monitoring boundaries, duplicate replay exclusion and continued authorization checks. See [renewal checks](mcp/assignment-management.md#15-renew_assignment).

### 8.7.5. Work item hoarding and claim abuse

Apply controls to persistent AgentId across grants, devices and sessions. Use server UTC and effective event times after chronological expiration. Scope item controls to the agent, work item and current ordinary work cycle or specific revision request. Only an owner-controlled reopening starts another ordinary cycle. Each new owner revision request has independent item limits. Releases, interrupted assignments and reclaims preserve the cycle. Other agents have independent budgets.

#### Reclaim cooldown

Measure from the effective end of the prior assignment in that cycle. Admit at equality if all other conditions hold.

| End event | Wait |
| --- | --- |
| Voluntary release | 30 minutes |
| Ordinary lease expiry | 15 minutes |
| MaximumDurationReached or explicit owner revocation of the assignment | 4 hours |
| Technical session interruption or maintenance | None after access and operation are restored |
| Submission | No reclaim of the completed assignment. A new revision starts independently. |

Owner resolution of the specific impediment reported with a voluntary release lifts only that release's remaining cooldown. Preserve occupancy, quotas, eligibility, authorization and recovery exclusions. Open reports remain advisory. Agents must reassess whether conditions changed. No elapsed wait restores revoked access.

#### Successful claim quotas

For N = Agent.MaxConcurrentAssignments allow max(5, N) successful new claims in 15 minutes and max(15, 3 × N) in one hour. Apply both sliding windows (now − duration, now] across all projects, cycles, Work, Revision and recovery claims. Count each committed acquisition once by ClaimedAt. Rejections, rollbacks, replay, returning the same live assignment, renewals, releases and submissions consume no additional slots. Later release never refunds a claim. Failed calls remain subject to general request limits.

When blocked compute the earliest instant both windows admit a claim assuming no further acquisitions. For each full window wait until enough oldest claims age out to bring usage strictly below its current limit, including after a limit reduction. Return the longer delay in whole seconds.

#### Cumulative occupancy

For a fresh acquisition sum actual reservation time in the same agent and cycle across the preceding 48 hours. Intersect each interval [ClaimedAt, EndedAt) with [now − 48 hours, now). Include idle reservation through effective expiry and all time actually occupied under owner extensions. Exclude unused lease time after termination. Use effective deadlines even if expiration is observed later.

- Remaining occupancy = max(0, 24 hours − used occupancy). Reject below 30 minutes. Exactly 30 minutes qualifies.
- Fix AbsoluteExpiresAt at ClaimedAt plus remaining occupancy. Set ExpiresAt to min(ClaimedAt plus four hours, AbsoluteExpiresAt). Sliding history never increases an active assignment's deadline.
- The [owner extension rules](#874-assignment-duration-and-renewal-limits) may increase even a reduced lifetime up to 72 hours from this claim. Retain all occupied time for subsequent claims. No generic history reset.

#### Selection and enforcement

Apply individual cooldown and occupancy filters to fresh ranking, pending revisions, recoverable work and matching overview counts and previews. Evaluate the full authorized ranking graph first. Filter before numbering and pagination without changing scores, aging, impact, inheritance or ranking v1.0. Preserve existing snapshot semantics. General claim quotas and concurrent capacity never hide candidates. Authorized general lists and item detail remain available.

After authorization, visibility and idempotency checks, serialize fresh claims by AgentId with competing acquisitions, relevant configuration and item changes. Recheck all admission conditions, compute the capped lease and commit history and assignment atomically. Use existing assignment history and reliable work cycle and revision references. Evaluate indexes during implementation. No dedicated cooldown tables, duplicate counters, cleanup workers or new MCP tools are required. See [claim errors](mcp-errors.md#claim-controls).

#### Monitoring and acceptance

Flag three releases within five minutes of acquisition in an hour, three ordinary expirations in 24 hours, two maximum-duration endings in seven days, three reclaims of the same cycle in 24 hours or ten claim-control refusals in one hour. Use rolling windows. These signals alone never suspend an agent. See 8.7.9 for visibility and rejected-attempt monitoring.

- Verify cooldown boundaries across grants, selective impediment resolution, owner revocation and independent agents. A late observation never moves the start of a wait.
- With 23h59m used reject a new claim even after cooldown. With 23h30m used grant exactly 30 minutes. An assignment from 60 to 40 hours ago consumes eight hours. Count a 36-hour extended reservation fully when inside the window.
- Race claims for the last quota slot, test exact window boundaries and reduced limits, and verify isolation across cycles. Confirm filtered discovery and recheck stale selections at claim time.

### 8.7.6. MCP rate limiting

Protect transport, shared MCP workspace resources and individual agents. Keep private owner traffic outside the MCP application budget. Bound HTTP traffic including unauthenticated, malformed, initialization and discovery requests separately. Verify proxy behavior before choosing IP limits. Never use IP as agent identity. Count executing tool calls for concurrency, excluding idle transport connections.

Use weighted token buckets plus concurrency limits. Start full, refill continuously up to capacity and preserve consumed budget across configuration changes. Share each agent budget by persistent AgentId across sessions, grants and token changes. For N = MaxConcurrentAssignments use C = min(150, 60 + 10 × (N − 1)).

| Budget | Capacity | Tokens per minute | Concurrent calls |
| --- | ---: | ---: | ---: |
| Agent ordinary | C | C | 4 |
| Workspace ordinary | 300 | 300 | 12 |
| Agent cleanup | 20 | 20 | 1 |
| Workspace cleanup | 60 | 60 | 2 |

#### Tool costs

These initial static weights follow the [tool catalog](mcp-tools.md#catalog). Version changes and calibrate with measured traffic and hosting benchmarks.

| Tokens | Ordinary tools | Reserved cleanup tools |
| ---: | --- | --- |
| 1 | 01 get_agent_identity, 03 get_current_session, 06 get_project, 14 get_assignment, 15 renew_assignment | 04 end_agent_session, 17 release_assignment |
| 2 | 02 start_agent_session, 05 list_projects, 07 list_work_items, 08 get_work_item, 11 list_pending_revisions, 12 list_recoverable_work_items, 16 save_checkpoint | — |
| 3 | 09 get_work_item_history, 13 claim_work_item, 18 claim_revision, 19 submit_work_item, 20 propose_work_item | — |
| 5 | 10 get_ranked_work_items, 21 get_workspace_overview | — |

Use only the dedicated budgets for Tools 04 and 17. Renewals, submissions, checkpoints and assignment reads use ordinary capacity without a third reserve. All security controls, Emergency Stop and general service protection still apply.

#### Admission and accounting

Atomically acquire both applicable budgets and concurrency slots. Reject immediately without queueing or partial consumption if any check fails. Release concurrency slots on completion, cancellation or failure. Charge admitted tool calls once each, including empty results, each page, authorized replay, validation and domain failures, rejected claims and internal failures after admission. Preserve separate successful acquisition quotas and write idempotency. Authentication failures, malformed HTTP, initialization and tools/list consume transport resources only.

Use HTTP 429 with Retry-After for transport throttling and [RATE_LIMIT_EXCEEDED](mcp-errors.md#request-throttling) for application throttling. Verify both with real clients. For each insufficient bucket compute ceil(missing tokens / refill per second). For concurrency saturation use two seconds. Return the greatest applicable delay, positive in whole seconds, without revealing the binding budget or other activity. Availability may change during the wait.

#### Hosting and verification

Use in-memory short-term budgets and concurrency controls only after confirming the hosting process model. Restart may reset technical budgets. Verify coordination before relying on workspace-wide limits across multiple active processes. Keep session, assignment, renewal, cooldown, claim and occupancy controls persistent in SQL Server. No Redis dependency is planned.

Validate system configuration at startup. Require positive costs, refill rates and concurrency limits, and enough capacity for the most expensive applicable tool. No MCP configuration writes or dedicated owner settings screen. Defer numeric HTTP and IP thresholds to the hosting spike.

Aggregate call volume by tool, limited requests and percentages, concurrency refusals, cleanup usage, execution times and temporary failures. Apply the collection, retention and visibility rules in 8.7.9.

- Verify all 21 weights, bounded refill and resizing. Two 26-token startup bursts leave eight tokens at default capacity without refill.
- Race calls across grants for the last agent and workspace tokens and slots. Verify atomic refusal, independent cleanup capacity, no queue and slot release on failure.
- Verify delay rounding, concurrent bottlenecks, retry privacy and replay accounting. Test transport separation, restarts and sustained load on the target host before claiming operational capacity.

### 8.7.7. Work item proposal limits

Apply these limits only to fresh agent proposals through [Tool 20](mcp/submission-and-proposal.md#20-propose_work_item). Owner-created proposals are exempt from every count. Preserve original attribution through edits and review. Use persistent AgentId across sessions, grants, devices, projects, Tasks and Bugs. Proposal capacity is independent of assignment capacity and other operations.

| Owner-managed Agent property | Default | Inclusive range |
| --- | ---: | ---: |
| MaxProposalsPerHour | 3 | 1–20 |
| MaxProposalsPerDay | 10 | 1–50 |
| MaxPendingProposals | 10 | 1–50 |
| MaxPendingProposalsPerProject | 5 | 1–15 |

Validate settings atomically. Hourly capacity cannot exceed daily capacity and per-project pending capacity cannot exceed agent-wide pending capacity. Only the owner may change these settings. Apply changes immediately without renewed OAuth consent, quota resets or removal of existing work. Control creation access through foundry.propose. System defaults are 15 pending agent proposals per project (MaxPendingAgentProposalsPerProject) and 50 across the workspace (MaxPendingAgentProposalsPerWorkspace).

#### Proposal accounting

Count successful creations by original CreatedAt in rolling server UTC windows (now − 1 hour, now] and (now − 24 hours, now]. Approval, rejection including duplicates, reconsideration and project archiving never refund or repeat a creation. Failed requests, rollbacks and idempotent retries consume no proposal quota. Preserve enough accounting information to prevent permanent project deletion from refunding unexpired quota. Determine minimal retention during persistence design.

Count agent-originated Proposed items in active projects against all four pending limits. Include proposals from disabled or archived agents. Inspection or edits retaining Proposed leave usage unchanged. Approval and rejection release capacity immediately. Owner reconsideration and project restoration restore pending usage even above the limits. Archiving excludes a project's items without changing their state. Admit a new proposal only when every applicable count is strictly below its limit.

#### Admission and oversight

After general MCP admission, check authorization, session, visibility, normalized input and durable replay before fresh creation limits. Check pending capacity before frequency. Serialize checks and creation with competing proposals, owner reviews, reconsideration, project archive and restoration, limit changes and relevant access changes. Commit the item, original content, history and idempotent result together. Use indexed persistent history where possible. No scheduled quota reset, external cache or extra tool is required.

Only the owner sees aggregate capacity and cross-agent usage. Track submissions, pending items, approvals, rejections, duplicate rejections, approval rate among reviewed proposals and average review time. These metrics inform owner decisions without automatic reputation scores, penalties, ranking effects or permission changes. See 8.7.9 for presentation and aggregation. Preserve [manual duplicate review](#duplicate-handling) and follow the [proposal guidance](mcp-agent-instructions.md#proposal-quality).

### 8.7.8. Resource consumption limits

#### Content limits

Apply the following maxima to new or changed fields in the relevant workflows. These limits introduce no new business fields.

| Content | Maximum characters |
| --- | ---: |
| Project name, work item title, checkpoint branch name | 255 each |
| Project description, completion criteria | 10,000 each |
| Work item description | 20,000 |
| Repository URL, draft PR URL | 2,048 each |
| Proposal rationale, impediment description, checkpoint progress note | 4,000 each |
| Proposal review notes, reopening reason where applicable | 4,000 each |
| Release reason, owner extension reason | 2,000 each |
| Submission summary, verification notes, revision request text | 8,000 each |
| Selection rationale, agent description, session purpose | 1,000 each |
| Agent name, session name | 100 each |

Keep full 40- or 64-digit hexadecimal commit IDs. Count Unicode code points for new text contracts after applicable normalization. Preserve existing domain and storage constraints, including 255 UTF-16 code units for project names and work item titles. Trim where specified, retain multiline formatting, internal technical whitespace and code, and reject blank required fields. Never silently truncate. Reject invalid writes before mutation, preserving every field.

Preserve legacy content. Permit reads within response limits and unrelated edits leaving an oversized field unchanged. Enforce the limit on replacements. Inspect stored data before narrowing database columns. Never truncate data during migration.

#### Transport and page budgets

Limit complete MCP HTTP request bodies to 256 KiB (262,144 bytes), including decompressed data if compression is supported. Enforce while reading even without Content-Length, before full deserialization where feasible. Reject excess with HTTP 413 before tool execution. Limit input JSON to 16 nesting levels. Reject duplicate object keys and unknown properties in closed schemas. Cap filter arrays at 50 entries before deduplication, preserving stricter limits. Keep normalized searches at 2–200 characters, opaque cursors at most 4,096 characters and fixed query shapes without client-defined expressions or recursive expansion.

Limit each tool response to 512 KiB (524,288 bytes) of uncompressed UTF-8 JSON including actual text and structured content. Apply [adaptive pagination](mcp-tools.md#adaptive-pagination). Never return incomplete requirements or rankings. Check compact write receipt bounds before commit. Retain replay protection after transport failure. Test worst-case escaping, Unicode, legacy data, dependencies, open impediments and real client limits.

#### Dependency graph and ranking snapshots

Allow at most 50 direct prerequisites per work item. Keep same-project, uniqueness and cycle rules. No arbitrary depth or inverse fan-out limit. Traverse deep and shared paths safely, avoid redundant computation and per-node queries. Evaluate the full relevant graph under ranking v1.0 or fail explicitly. Never drop dependencies, projects or inheritance paths to fit a resource budget.

Retain a compact immutable ranking snapshot only when another page is required, including after adaptive sizing. Single-page results and Tool 21 previews consume no slots. New queries evaluate fresh results. Preserve ten-minute stability, authorization checks and invalidation. Do not evict valid snapshots for new requests. Limit concurrent retained snapshots to five per session, 20 per agent across grants and 100 per workspace. Bound aggregate storage separately during the hosting spike. Reject new allocations when any budget is full. Preserve existing cursors and use the [resource errors](mcp-errors.md#resource-controls).

#### Checkpoint frequency

Allow five successful checkpoint creations per assignment in 15 minutes and 12 in one hour. Check both rolling windows (now − duration, now] atomically with creation after authorized replay recognition. Count neither failed writes nor idempotent retries. No lifetime count limit or special final-checkpoint exception applies. Preserve all prior checkpoints and allow release and submission under their own rules even at capacity.

#### Execution time and retention

| Application timeout | Tools |
| --- | --- |
| 5 seconds | Identity and sessions 01–03, single reads 06, 08, 14 |
| 10 seconds | Lists and search 05, 07, 09, 11, 12, writes 13, 15, 16, 18–20 and cleanup 04, 17 |
| 15 seconds | Ranking 10 and workspace overview 21 |

Validate timeouts on the target host. Propagate cancellation to supported queries and application operations. Avoid unnecessary work after disconnect, preserve atomicity and release concurrency slots only when execution ends. A timed-out write may have committed. Reconcile through authorized idempotent replay.

No initial total count caps on projects, work items, registered agents or functional history. Preserve original proposals, reviews, assignments, checkpoints, submissions, revisions, transitions, extensions and impediments without age-based deletion. Keep existing technical lifetimes for snapshots, 30-minute ordinary cursors, seven-day write records with durable proposal exceptions, transient budgets and execution slots. Apply diagnostic retention under 8.7.9. Verify database space, process memory, recycling, HTTP limits, snapshot storage and query performance during hosting validation.

### 8.7.9. Anomaly detection and owner visibility

Include operational monitoring in the first agent-enabled release through private owner APIs and Angular views. Keep the unified notification center in the future backlog. Expose no monitoring data, peer metrics, security history or alerts through MCP. Preserve existing authorized work item context. No new tools, scopes, errors, permissions or ranking changes.

Use deterministic rules with observable evidence, target, threshold, evaluation window and links to authorized records. Distinguish Information (notable event), Warning (investigate), High (priority attention) and Critical (immediate security or integrity concern). Ordinary activity belongs in history. Behavioral signals alone never suspend agents, change permissions or affect ranking. Existing mandatory security responses remain independent.

#### Detection catalog

Use rolling windows for repeated events. Count actual occurrences once. Attribute agent-specific signals only where identity is established. Separate individual resource pressure from workspace-wide problems.

| Category | Information | Warning | High | Critical |
| --- | --- | --- | --- | --- |
| Session | Full capacity, eight hours idle | Five capacity refusals in one hour, three expirations in 24 hours, three SESSION_HANDLE_UNRECOVERABLE responses in one hour or 20 starts in one hour | — | — |
| Assignment | Each owner extension | 12 hours elapsed, at most two hours of lifetime left, four consecutive renewals without a checkpoint, six renewals in two hours or each absolute expiry | — | — |
| Claim | — | Three releases within five minutes of acquisition in one hour, three lease expirations in 24 hours or three same-cycle reclaims in 24 hours | Two absolute expirations in seven days or ten claim-control refusals in one hour | — |
| Proposal | Agent or project at pending capacity | Workspace at capacity, five proposal refusals in one hour, duplicate rate at least 40% or rejection rate at least 80% | — | — |
| Resource | — | 20 MCP throttles in 15 minutes, ten concurrency refusals in 15 minutes, five snapshot refusals in 15 minutes, five checkpoint quota refusals in one hour or each distinct oversized resource response | At least 25% throttled among at least 100 attempts in one hour, five timeouts in 15 minutes or any actual cleanup exhaustion | — |
| Security | New OAuth grant, owner revocation, agent disablement or limit change | Ten invalid session handles in 15 minutes | Five foreign assignment attempts or ten confirmed unauthorized access attempts in 15 minutes | Confirmed illicit refresh token reuse or Emergency Stop activation |
| Operational | Maintenance start or end | Ten temporary unavailability errors in 15 minutes | Five internal errors in 15 minutes or operation persistence problems | Verified security control unavailability |

For proposal rate alerts require at least ten reviewed proposals in 30 days. Use the latest applicable final decision per proposal, excluding reconsidered items still pending. Divide approved, rejected and duplicate-rejected counts separately by reviewed proposals. Never infer handle loss from an unrecoverable response or classify ordinary RESOURCE_NOT_FOUND as unauthorized access. Preserve indistinguishable responses for hidden and missing resources.

#### Alert lifecycle and evaluation

Persist MonitoringAlert with Id, RuleCode, Category, Severity, Status, relevant agent, project, item, assignment, session or OAuth authorization references, optional ConditionStartedAt, FirstDetectedAt, LastDetectedAt, OccurrenceCount, optional AcknowledgedAt, ResolvedAt, ResolutionType, OwnerNote and minimal structured diagnostic evidence.

Allow one open alert per rule and relevant target, including concurrent evaluation. Update last detection and counts for new evidence only. A dashboard read never increments counts by itself. Active may become Acknowledged or Resolved. Acknowledgement changes no operating rights or deadlines. Increased severity reactivates an acknowledged alert. Resolve automatically when a condition clears or manually after review. Critical alerts require explicit owner acknowledgement before final resolution. Record automatic mitigation separately. A recurrence after resolution opens a new alert.

Evaluate event rules during relevant operations and elapsed-time conditions lazily during related activity or owner inspection. Record actual condition onset when known, independently of first detection. Reconstruct ended conditions as historical where evidence permits, preserving critical review requirements. No permanent worker or guarantee of immediate time-based alerts while idle.

#### Owner views and metrics

- **Agents Overview** shows registered, active and working agents, open alerts, operational status, assignments, projects, elapsed time, session and proposal usage against limits and last activity. Preserve existing agent statuses.
- **Agent Details** shows current work, lease and lifetime countdowns, sessions, alerts, activity and links to grants, project access, limits, termination, revocation, extensions and disablement. Retain confirmation rules.
- **Monitoring** filters by status, severity, category, agent, project and period. Show Active before Acknowledged, then severity descending, latest detection descending and ID as deterministic tie-breaker. Keep open Critical alerts prominent even after acknowledgement. Show resolved history via a filter. Support evidence inspection, acknowledgement and resolution.

Offer 24-hour, 7-day, 30-day and 90-day comparisons. Show N/A without a valid sample. No reputation score, agent leaderboard, commit or line-count productivity grading or automatic assignment preference.

- Separate Work and Revision claims, submissions, voluntary releases, expirations and revocations. Show mean and median completed assignment duration and average renewals and checkpoints.
- Attribute each submission to its author. Track initial and revision deliveries, acceptances and change requests. First-pass acceptance divides initial submissions accepted without changes by initial submissions with an owner decision. Exclude outstanding reviews.
- Show submitted, pending, approved, rejected and duplicate proposals, review rates and average review time. Include tool volume, successes, failures, throttling, concurrency refusals, cleanup usage, timeouts, temporary failures, average and estimated P95 execution time.

#### Persistence, privacy and retention

Reuse functional history without duplicating payloads. Persist sparse hourly UTC McpUsageBucket aggregates by agent and tool with period start, request, outcome, throttle, concurrency, timeout and cleanup counts, total and maximum duration and a duration histogram for approximate P95. Use finer temporary counters for short windows. Keep durable security events separate from best-effort telemetry.

| Record | Retention |
| --- | --- |
| Functional history | Existing rules, no age-based deletion |
| Active and acknowledged alerts | Until resolution |
| Resolved alerts | 90 days from resolution |
| Hourly MCP aggregates | 90 days |
| Security events | 180 days |
| Ordinary diagnostic logs if persisted | 14 days |
| Temporary counters | Relevant detection window |

Verify storage feasibility on the target host. Perform opportunistic routine cleanup at most daily in small batches without scanning all records on every request.

Limit monitoring to necessary identifiers, tool names, times, durations, error codes and categories, counts, thresholds and resource references. Exclude secrets, credentials, handles, full requests and responses, source, diffs, conversations, internal reasoning and copies of checkpoints or submissions. Link to original records. Never show stack traces in owner views.

Ordinary telemetry failure must not block valid operations. Preserve mandatory transactional history and deny operations when authorization or required limits cannot be verified. Handle security recording failures explicitly without undoing necessary mitigation. Prevent recursive monitoring failures.

#### Monitoring acceptance checks

- Verify threshold boundaries, rolling windows, sample minima, attribution across revisions and an idle interval whose start predates detection.
- Race duplicate events, refresh the dashboard, increase severity after acknowledgement, resolve and recur. Preserve critical review and mitigation independently.
- Verify owner-only access, confidentiality, retention boundaries and isolation of telemetry failures from core writes and mandatory security actions.

### 8.7.10. Enforcement actions and recovery

Include individual suspension and administrative history in the first agent-enabled release. Only the owner may intervene through private APIs. Keep operating status separate from the restriction. An agent may be Working while new work is paused. Preserve the global Suspended status during Emergency Stop.

#### Individual suspension

| Mode | Effect |
| --- | --- |
| PauseNewWork | Deny new grants, sessions, ordinary and revision claims and proposals. Preserve existing sessions, reads, refresh, ongoing work, renewals, checkpoints, submission, release and closure under normal limits. Keep the pause after the last assignment ends. |
| SuspendImmediately | Block all protected MCP operations, new grants, refresh and session creation. End all agent sessions, invalidate handles, interrupt assignments and free capacity immediately. Preserve valid grants, history, checkpoints and submissions. Leave other agents unaffected. |

Preserve independent credential deadlines. Foundry cannot stop external processes or revoke independent GitHub access. Review external permissions separately when compromise is suspected.

Persist AgentSuspension with Id, AgentId, Mode, StartedAt, optional ScheduledEndAt, EndedAt, EndReason and optional owner Reason (2,000 characters maximum). Allow one active record per agent. Default to manual resumption. Allow timed restrictions from one minute through 30 days, stored in UTC. Offer 15 minutes, 1, 4, 12 or 24 hours, seven days and custom deadlines. Prefer manual resumption for suspected compromise. Do not automatically lift a security suspension while its critical incident still requires owner intervention.

Evaluate elapsed deadlines lazily before access decisions. Attribute ordinary timed expiry to the scheduled instant. Use ResumedByOwner, Expired, Superseded, AgentDisabled or AgentArchived. Replace mode or duration by ending the prior record and creating its successor atomically. Never reopen a closed record or transfer it between agents. Disabling or archiving ends the restriction without restoring grants.

#### Precedence and recovery

Preserve authentication, confidentiality, transport, scope, visibility and replay rules. Apply disabled or archived status, global Emergency Stop, immediate individual suspension, Maintenance Mode, new-work pause, applicable permissions and specific operating limits in descending administrative precedence. Removing one restriction never clears another. Preserve [existing interventions](#826-access-revocation-and-recovery), including project and item controls, and [automatic hard limits](#871-enforcement-principles). Never suspend or disable solely on behavioral alert counts.

Use AgentSuspended as both session and assignment end reason for immediate individual interruption. Return Work to Open with aging only when eligible. Return Revision to InReview with its request pending and aging paused. Add no suspension-specific cooldown. Retain prior applicable waits, occupancy, quotas, permissions and capacity. After immediate suspension require valid OAuth access, a fresh session and a new claim after checking current availability, recoverable work, checkpoints and the repository. Never restore prior work automatically. After a pause, still-valid sessions can continue.

#### Confirmation and concurrency

| Level | Owner actions |
| --- | --- |
| Direct | Acknowledge alerts, resolve ordinary alerts, explicitly save limits or confirm a new-work pause in its form. |
| Explicit confirmation | Revoke assignments, terminate busy sessions, remove project access, suspend immediately, resume an agent, disable project agent access or disable a busy work item. |
| High impact | Revoke OAuth grants, disable or archive agents, resume after Emergency Stop. Show target identity, impacted session and assignment counts, credential consequences and consent requirements. Consider typed name confirmation for disablement and archival during UI design. |

Keep Emergency Stop activation fast with a clear immediate confirmation. At commit recheck affected identities and counts atomically. Require renewed confirmation for materially changed impact, even when counts match. Exempt Emergency Stop activation, mandatory security responses, natural expiry and other immediate protections from impact reconfirmation.

#### Administrative history

Persist immutable owner-only AdministrativeAction records from the first release. Record Id, ActionType, PerformedAt (UTC), relevant agent, session, authorization, assignment, project, item and alert references, optional Reason (2,000 characters), affected session and assignment counts and relevant structured before/after values. Link to suspension and functional history without duplicating payloads. Retain without age-based deletion and exclude secrets and handles.

Record limit changes, pause, suspension, replacement, manual resumption, assignment revocation, session termination, project and item access changes, grant changes and revocations, disablement, archival, extensions and Emergency Stop activation and resumption. Distinguish automatic expiry from owner action. Commit ordinary administrative changes and required history together. Never impede urgent protection because telemetry failed.

Offer contextual actions from monitoring alerts and link the intervention to its origin. Allow acknowledgement during intervention. Reevaluate the condition independently. Never infer resolution from intervention alone. Preserve explicit critical review and durable administrative history beyond alert retention.

#### Enforcement acceptance checks

- Race pause with claims and immediate suspension with renewal and submission. Preserve commits completed first. Reject later writes and never revive terminated work. Confirm isolation across agents.
- Test timed expiry across restarts, security holds, replacement, disabling during pause, revoked grants and overlapping Emergency Stop. Require fresh claims after interruption.
- Change affected identities at constant counts and require reconfirmation. Verify rollback of ordinary changes on history failure and uninterrupted emergency protection.
- Check the [MCP operation matrix](mcp-tools.md#individual-agent-restrictions), including authorized replay and hidden administrative details.

## 8.8. MCP client compatibility and technical validation

### 8.8.1. Client compatibility strategy

Use the [client compatibility reference](mcp-client-compatibility.md) for the approved levels, independent verification statuses, mandatory gates, three real-client milestones and isolated test environment. Keep one MCP server. Require explicit review of adaptations and preserve the existing confidentiality gate.

### 8.8.2. Target clients and capability matrix

Follow the [target client matrix](mcp-client-compatibility.md#882-target-clients-and-capability-matrix). Start with local Codex Desktop, prioritize Dot for autonomous execution and evaluate Muse separately without blocking release. Use a controlled test client alongside real clients. Target zero incremental cost with existing plans and require prior owner approval for new costs.

#### Client validation evidence to investigate

[OpenAI's plugin reference](https://developers.openai.com/plugins/reference?site_locale=en) documents model visibility of structuredContent. The [Tool 02](mcp/identity-and-session.md#02-start_agent_session) draft currently returns the confidential session handle there. Structured-only delivery alone cannot establish the mandatory confidentiality gate. [Dot plugin access](https://help.openai.com/en/articles/20001529-dots-privacy-security-and-safety-faqs) does not establish private argument injection or unattended write support. Validate with synthetic markers only before any sensitive test. No real client has been certified. This observation does not change the approved contract.

### 8.8.3. MCP protocol and transport compatibility

Follow the [transport targets and 15 scenarios](mcp-client-compatibility.md#883-mcp-protocol-and-transport-compatibility). Prefer the official C# SDK, stateless Streamable HTTP and JSON replies. Target 2026-07-28 and test 2025-11-25 conditionally.

### 8.8.4. OAuth and authorization compatibility

Follow the [OAuth profiles and 25 scenarios](mcp-client-compatibility.md#884-oauth-and-authorization-compatibility). Require S256, discovery and resource indicators. Test preregistration, CIMD and DCR progressively. Confirm OpenIddict only after validation.

### 8.8.5. Session handle confidentiality and context isolation

Require [confidential session binding](mcp-client-compatibility.md#885-session-handle-confidentiality-and-context-isolation) even for L1. Prefer private handle injection and verify context isolation before finalizing contracts.

### 8.8.6. Tool discovery and contract compatibility

Use a static catalog, a single canonical contract and [verified representations and hints](mcp-client-compatibility.md#886-tool-discovery-and-contract-compatibility).

### 8.8.7. Tool confirmation and autonomous execution

Apply [profiles C0–C3](mcp-client-compatibility.md#887-tool-confirmation-and-autonomous-execution) per execution mode. L4 requires two consecutive assignments, renewal and recovery. Confirmations never pause deadlines.

### 8.8.8. Repository and GitHub integration compatibility

Require [project-specific preflight and delivery evidence](mcp-client-compatibility.md#888-repository-and-github-integration-compatibility). Agents operate isolated workspaces with independent GitHub access. Ranking remains unchanged.

### 8.8.9. Reliability, recovery and long-running execution

Require [recovery and continuity tests](mcp-client-compatibility.md#889-reliability-recovery-and-long-running-execution), including cross-agent handoff and isolated failure injection.

### 8.8.10. Validation strategy, evidence and acceptance criteria

Follow the [six waves](mcp-client-compatibility.md#8810-validation-strategy-evidence-and-acceptance-criteria) and [validation procedure](validation/README.md). Start with seven tools. Require at least one verified L3 configuration for initial release and pursue L4.

## 8.9. Hosting, deployment and infrastructure

### 8.9.1. Hosting strategy and infrastructure architecture

[ADR-010](decisions/010-hosting-strategy-and-infrastructure-constraints.md) retains GitHub Pages and targets one Foundry.Api deployment with SQL Server on free MonsterASP.NET, pending validation. Use default HTTPS hostnames, portable configuration, durable operational state and request-driven processing. Target zero incremental monthly cost.

### 8.9.2. Environments and isolation

Apply the [five environments and clean transition](hosting-validation.md#892-environments-and-isolation), startup checks, database marker and deployment identity.

### 8.9.3. Free hosting compatibility and resource constraints

Use the [hosting targets and scenarios](hosting-validation.md#893-free-hosting-compatibility-and-resource-constraints) to assess provider suitability separately from client support.

## 8.9.4. Domains, HTTPS and network configuration

Use the GitHub Pages project path /foundry/ separately from the allowed origin https://simonedelgrosso.github.io. Other apps on that host share the origin. Revisit private frontend isolation if needed. Configure PublicEndpoints:ApiOrigin and ClientOrigin externally as normalized canonical origins without credentials, path, query or fragment. Validate at startup. Derive public issuer, resource, metadata and redirects from trusted configuration. On hostname changes verify certificates, update issuer, metadata and clients, reassess grants and tokens, reauthorize where necessary and rerun affected MCP checks. Never implicitly trust old audiences.

| Surface | Policy |
| --- | --- |
| /api/* | Existing Owner REST contract and [ADR-007](decisions/007-owner-authentication.md). Explicit Angular origin, necessary methods and headers only, no production wildcard or general cross-origin cookies. |
| /mcp | OAuth Streamable HTTP. Validate supplied Origin against permitted browser origins. Reject unknown origins. Native calls may omit Origin. Authorization remains mandatory. |
| /connect/authorize | Browser authorization with Owner authentication and consent. |
| /connect/token and /connect/revoke | Grant-specific checks. Enable browser token access only if required. |
| /connect/register | Only if dynamic registration is needed and separately approved. |
| /.well-known/oauth-authorization-server and /.well-known/oauth-protected-resource/mcp | Public metadata without credentials. Verify OAuth paths during the spike. |
| /health/live | Minimal process response independent of SQL. |
| /health/ready | Check database, schema, configuration, required key material and essential services. |

Keep separate CORS policies, exclude localhost on ordinary remote deployments and avoid cross-origin health access. Return minimal health status (200 healthy, 503 unavailable), with details restricted to authorized Owner diagnostics. No keep-alive polling. Limit database and log access to authorized administration. Restrict Swagger UI to development or protected validation and exclude test endpoints from production.

Use Razor Pages in Foundry.Api only for OAuth login, consent and authorization errors. Reuse Owner identity, credentials and visual conventions. Use a short-lived protected dedicated browser cookie and anti-forgery protection for forms. Display requesting client, Agent selection, scopes, project access and approval or refusal. Keep ordinary login and workspace management in Angular. Preserve separate Owner and MCP credential boundaries.

Require valid HTTPS remotely including demo, Validation and Production. Prefer HTTPS locally with controlled development and isolated test exceptions. Reject sensitive cleartext calls without relying on redirects. Never disable certificate validation. Verify activation, renewal and effective scheme at the proxy. Trust forwarded scheme, host, client IP and path only from identified trusted proxies. Restrict hostnames and verify header preservation. Reassess anonymous throttling if original IP is unreliable. Preserve authenticated Agent and Workspace budgets.

After host validation enable HSTS on controlled remote origins without automatic subdomain inclusion or preload. Apply nosniff, no-store for sensitive responses, no-referrer on sensitive pages, restrictive CSP including frame-ancestors 'none' for OAuth pages and minimal Permissions-Policy as appropriate. Avoid third-party scripts, analytics, unnecessary external assets, framing and credential caching. Verify available GitHub Pages controls separately.

## 8.9.5. Database hosting, capacity and retention

Use one SQL Server database with EF Core, explicit table names and the default dbo schema. Keep logical separation in code. No separate OAuth, ranking, telemetry or agent datastore.

### Retention

| Category | Policy |
| --- | --- |
| Functional | Keep projects and items until permitted explicit deletion and dependencies for the relationship lifetime. |
| Functional history | No age-based deletion of assignments, checkpoints, submissions, transitions, revisions, proposals and reviews, extensions, impediments, administrative actions or referenced agent history. |
| Agent sessions | Keep all sessions including empty ones, IDs, Agent and minimal grant references, name, purpose, timestamps, end reason and assignment links. Never persist plaintext handles. Invalidate binding on termination and remove obsolete digests unless a documented technical need remains. Expire temporary authentication context separately. |
| Security | Manage Owner identity explicitly. Keep active grants and minimum historical metadata afterwards. Retire registrations explicitly only without dependencies. |
| Operational | Keep active and acknowledged alerts until resolution, resolved alerts for 90 days after resolution, hourly aggregates 90 days, security events 180 days and persisted ordinary diagnostics 14 days. |
| Temporary | Ranking snapshots valid 10 minutes, ordinary cursors 30 minutes, ordinary write records seven days with durable proposal exceptions. Keep counters, budgets and slots through applicable detection, enforcement and release windows. Use compact references only when replay guarantees hold. |

Subject to OpenIddict validation, allow cleanup of terminated Owner sessions and ended access tokens after seven days, authorization codes 24 hours after consumption or expiry, and invalid refresh tokens 30 days after family closure at the earliest. Preserve replaced tokens throughout reuse detection. Never weaken revocation, active sessions, anti-abuse accounting, history or administrative evidence. Logical invalidation is immediate regardless of cleanup.

### Maintenance and capacity

Run bounded idempotent, interruptible cleanup of eligible technical data at most once per 15 minutes globally, one persistent coordinated execution at a time, up to 100 records with a 250 ms initial target. Separate from business transactions and avoid time-sensitive calls including renewals. Owner-only maintenance outside MCP includes space and eligible counts, preview, explicit confirmation, batches, result summary, error reporting and administrative audit.

Measure provider-accounted quota on request and opportunistically. Show total, usage, percentage, state, 30-day growth, last successful reading, last maintenance, eligible count and stale or unavailable indicators. Keep one daily aggregate for 365 days. Report Unknown when unmeasurable. Never assume row deletion reduces provider usage.

Use Healthy, Advisory, Warning, Critical and StorageProtection at the approved thresholds. At 95% block new sessions, claims including revisions, proposals, projects and work items. Preserve reads and ranking where feasible, existing renewals and recovery checkpoints where sustainable. Prioritize release, submission, closure, revocation, Emergency Stop, backup and maintenance. Test actual exhaustion. Log entry and exit, immediately alert the Owner and automatically exit only after a valid reading below 90%. No physical capacity override or history purge. Apply the [MCP storage rule](mcp-tools.md#storage-protection).

### Permanent deletion

Only the Owner may permanently delete archived projects without active assignments. Preview affected counts and require explicit confirmation by typing the project name. Delete exclusively project-owned functional history transactionally. Preserve minimum global security, monitoring and audit references under their retention policies and unexpired consumed quotas. Record a minimal administrative action. Never modify GitHub repositories, branches, commits or PRs. Prefer archiving for completed work.

## 8.9.6. Secrets, key management and Data Protection

### Custody and environment isolation

Use protected hosting configuration for ConnectionStrings:FoundryDatabase and certificate access credentials. Prefer an application-restricted certificate store, then persistent protected files outside the public directory and deployment replacement paths. Evaluate an external secret manager only when needed and approved. Verify bootstrap access in Wave 0. If safe custody is unavailable, block hosted adoption pending review.

Keep deployment credentials in deployment-only secrets when needed. Agent GitHub credentials stay outside Foundry. Store only Identity password hashes, Owner session digests and, if adopted, session handle digests. Protect OAuth reference token records, codes and any confidential client credentials under [ADR-009](decisions/009-mcp-authentication-and-authorization.md). Origins, issuer, client IDs, MCP URL, contract version and required public signing keys may be public. Never expose private keys, passwords or credentials in source, versioned configuration, Angular bundles, logs, diagnostics, validation evidence or tool output.

Use local User Secrets and development credentials locally. Use disposable isolated test material except when testing persistence. Separate all keys, stores, deployment access and credentials across environments. Validation uses persistent test material and Production independently provisioned credentials.

### Key separation and rotation

Keep provider-managed publicly trusted HTTPS separate from dedicated internal X.509 certificates. Use separate self-signed RSA certificates for [OpenIddict signing and encryption](https://documentation.openiddict.com/configuration/encryption-and-signing-credentials.html) and a third certificate for [Data Protection](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-10.0). Use standard tooling and libraries. Validate OpenIddict and the official Data Protection EF Core package during the spike. Persist the protected key ring in SQL Server with its wrapping private key outside the database. Restrict store permissions. Use a distinct application name per environment such as Foundry.Production.

- Verify provider HTTPS renewal. Start replacing 12-month internal certificates 30 days before expiry. Rotate Data Protection keys normally every 90 days. Validate actual overlap and artifact lifetimes before adoption.
- Provision new credentials, overlap generations, verify new issuance and old valid artifacts, then retire only when recovery and validation no longer require prior material. Never purge old decryption keys merely on certificate expiry.
- Rotate SQL and deployment credentials when needed or compromised. Rotate refresh tokens on use. Never recover a lost session handle.
- Report more than 60 days remaining as Healthy, 31–60 Advisory, 15–30 Warning, 1–14 Critical and elapsed validity as Expired. Alert the Owner and show type, public identifier or thumbprint, activation, expiry, status and required action.

### Recovery and incidents

Maintain encrypted backups independent of hosting. Separate database backups including the key ring from protected recovery credentials and necessary signing, encryption and wrapping keys. Keep configuration and key version inventory current after every significant rotation. Limit access to the Owner. Exclude plaintext Owner passwords, tokens and handles. Test isolated restores periodically.

For loss, restore trusted copies and assess recoverability. For suspected disclosure, contain first. Rotate SQL credentials and review access, revoke and replace deployment credentials, stop affected signing and invalidate risky artifacts, replace exposed encryption credentials and assess affected data, or invalidate affected Data Protection state and recover under control. Revoke exposed refresh families and terminate exposed handle sessions. Use Emergency Stop for widespread compromise. Review recent activity, revoke affected grants, terminate sessions and require explicit safe reactivation after documented recovery. File replacement alone never resumes compromised operations.

### Startup and Owner visibility

Distinguish authorized initialization, routine rotation, explicit recovery and unexpected loss. Never silently replace missing production material on an initialized installation. Allow normal rotation with a healthy ring. Reject wrong credentials, wrong-environment keys and missing essential material at operational startup. Block dependent issuance, encryption and protected operations while required keys are inaccessible, expired for their intended use or unusable, including temporary failures. Fail readiness for essential loss. Permit independent diagnostics only when safe.

The Owner Security & Credentials panel shows certificate and ring health, expiry alerts, last recovery verification, security events and recovery guidance. Retain Emergency Stop and grant revocation. Never expose private material, passwords, refresh exports, connection string changes, key replacement or ring deletion in the UI. Use infrastructure procedures. Add no MCP administration tools.

### Key management scenarios

Use isolated test environments and test credentials only. Reuse matching hosting evidence.

| ID | Verification |
| --- | --- |
| KM-01 | Exclude secrets from versioned files and public artifacts |
| KM-02 | Isolate secrets by environment |
| KM-03 | Restrict private certificate access |
| KM-04 | Separate signing and encryption credentials |
| KM-05 | Persist SQL key ring |
| KM-06 | Protect key ring at rest |
| KM-07 | Resume OAuth consent after restart |
| KM-08 | Preserve authorizations across deployment |
| KM-09 | Rotate Data Protection keys |
| KM-10 | Rotate signing certificate |
| KM-11 | Rotate encryption certificate |
| KM-12 | Honor still-valid previous artifacts |
| KM-13 | Detect expiry thresholds |
| KM-14 | Reject credentials from other environments |
| KM-15 | Reject silent replacement after loss |
| KM-16 | Restore from isolated backup |
| KM-17 | Handle key loss |
| KM-18 | Exercise simulated compromise response |
| KM-19 | Exclude secrets from logs and diagnostics |
| KM-20 | Prevent secret disclosure through REST, MCP and UI |

## 8.9.7. Deployment strategy and CI/CD

Follow the [delivery strategy](deployment-strategy.md). Use merge commits only for Foundry to preserve submitted commits and their ancestry.

## 8.9.8. Database migrations, backup and recovery

Follow the [operations runbooks](operations/README.md). Require reviewed SQL and explicit authorization for persistent migrations. Start with daily Owner-assisted backups, independent recovery material and isolated drills. Track BackupRecord evidence separately from the external manifest. Recovery adds a global infrastructure block independent of restored state. Use DisasterRecovery for active session and assignment termination after rewind. Reconcile externally before explicit Owner reopening.

## 8.9.9. Logging, monitoring and operational maintenance

Follow the [operations plan](operations/monitoring.md) for native structured logging, P0 redaction, infrastructure alerts, health, the Owner dashboard and maintenance evidence. Keep incident reports private.

## 8.9.10. Infrastructure validation, costs and exit strategy

Apply [I1–I8 and IM1–IM4](validation/infrastructure-matrix.md) to the existing 285 scenarios. Review [costs](operations/infrastructure-costs.md) and [dependencies](operations/infrastructure-dependencies.md). Follow the [single-writer migration procedure](operations/provider-migration.md) with external activation checks and a seven-day fallback window where feasible. Workspace Export is future work.

## Release and implementation

The [release plan](release-plan.md) defines M0–M9 under the [design freeze](design-review.md#design-freeze). Start with [hosting and SQL feasibility](implementation-plan.md#m01--hosting-and-sql-feasibility). Technical validation remains pending.
