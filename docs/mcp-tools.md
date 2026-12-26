# Foundry — MCP tool catalog

Sections 8.4 and 8.5.1–8.5.7 approved on 2026-12-24 · 22 planned tools · Implementation pending

The catalog defines names, responsibilities and access requirements. All 22 individual designs are approved for the unreleased 1.0.0 contract. See the [contract changelog](mcp-contract-changelog.md). The examples below describe behavior without fixing wire formats.

## Access rules

All tools require a valid OAuth authorization, an enabled Contributor and `foundry.read`. The catalog lists **additional** scopes. A dash means no additional scope. The session column requires a grant-bound public sessionId. Only identity lookup and session creation work without it.

- Apply [connection and project restrictions](agent-workspace.md#825-scopes-and-permissions) to every result, including previews, related records, counts and ranking positions. Never disclose hidden resource existence, security history or credentials. Session creation returns a public session ID.
- **By assignment** means `foundry.work` for ordinary assignments or `foundry.revise` for revision assignments. Resolve the type from the stored assignment. Check the [assignment context](#assignment-context), assignment ID and valid lease before changing work.
- **By candidate** requires at least one of those two scopes. Include only candidates that the connection has permission to claim.
- Reads can update session activity and trigger lazy expiration. They never reserve work or extend a lease.

See [ADR-008](decisions/008-mcp-server-architecture-and-transport.md) and [ADR-009](decisions/009-mcp-authentication-and-authorization.md) for transport and security decisions.

### Operational availability

Tools 01 and 21 separate permissions (role and scopes) from availability (the same six actions after operational restrictions). Report all applicable public restrictions such as Draining, Maintenance, PauseNewWork and StorageProtection without internal diagnostics. Keep individual item eligibility, session capacity and live assignment authority separate. A positive flag cannot authorize a write.

| Mode | Allowed subject to all other controls |
| --- | --- |
| Normal | Ordinary tool policies |
| Draining | Identity, existing session reads, explicit resume between live sessions, renewal within deadlines, checkpoints, submission, release and closure |
| Maintenance | Only identity, release and closure where safely available |
| Recovery | Unavailable. No MCP success mode or recovery details |

Operational maps to Normal. Only Draining exposes the deadline and remaining seconds. Block starts, claims and proposals during both restricted modes. Emergency Stop overrides all modes. Effective assignment expiry is the earliest of authorization, session inactivity, draining deadline, assignment lifetime and lease, with ties in that order. Preserve Maintenance as the deadline cause label.

### Authorization sequence

Enforce transport security and authentication before trusting caller data. Recheck current authority at the transactional write boundary. A revocation committed first prevents the write. A prior committed write retains history and is subject to recovery. Reauthorize replay. Never distinguish hidden resources via counts, relations, search results, ranking positions or error details. Preserve validation and throttling precedence.


1. Authenticate OAuth first (HTTP 401 for invalid credentials). Check enabled status, Emergency Stop, immediate suspension and general scopes. Require foundry.read plus the tool's fixed scopes. For Tools 15–17, 19 and 22 require at least one of foundry.work or foundry.revise at this stage. Missing general scope yields HTTP 403 with the insufficient_scope challenge independently of the target ID.
2. Validate the session ID and authorization binding where required. Preserve the narrow authorized Tool 04 close-replay exception.
3. Resolve each target and parent within current project visibility. Hidden and absent IDs both yield RESOURCE_NOT_FOUND, including during replay. Return no target-specific hints or cached receipts before this check.
4. Only for visible assignments, enforce foundry.work for Work or foundry.revise for Revision on writes. Missing specific scope yields HTTP 403. Then check ownership where required. Tool 14 is a read and does not require ownership.
5. Check authorized replay before fresh mutation preconditions. For new operations enforce domain rules and atomically recheck mutable access, state and deadlines at commit. A retry never overrides current authorization.

Test a work-only caller against missing, hidden revision and visible revision IDs for each shared write. Expect identical not-found responses for the first two and insufficient scope only for the third. Repeat with scopes reversed and after revoking access to a successful operation.

### Storage protection

After authentication and confidentiality checks, refuse fresh sessions, ordinary and revision claims and proposals (02, 13, 18, 20) during [storage protection](agent-workspace.md#maintenance-and-capacity). Preserve valid replay semantics. Return STORAGE_PROTECTION_ACTIVE for blocked new work without exposing database details. No automatic retry. Prioritize authorized recovery and closure.

### Individual agent restrictions

Follow [owner interventions](agent-workspace.md#8710-enforcement-actions-and-recovery). SuspendImmediately blocks all protected calls including replay. For PauseNewWork preserve authorized replay of prior successes before refusing new operations. Enforce restrictions again at commit.

| PauseNewWork | Tools |
| --- | --- |
| Deny fresh operations | 02, 13, 18, 20 |
| Allow under existing rules | 01, 03–12, 14–17, 19, 21, 22 |

Return session.canAcceptAssignment false in Tools 03 and 21 during pause. Preserve scope flags. Use [restriction errors](mcp-errors.md#agent-restrictions) without owner reasons or alert details. Where visible, report AgentSuspended for interrupted assignments in history, assignment details and recovery. No administration tools are exposed.

### Agent capacity

Tool 02 enforces [session capacity](agent-workspace.md#872-concurrent-session-limits) across grants after authorized replay checks. At capacity refuse fresh starts with AGENT_SESSION_LIMIT_REACHED. Keep limits, usage and sibling details private.

Apply the [shared limit](agent-workspace.md#873-agent-wide-assignment-capacity) to new Work and Revision claims across all authorizations. Tools 03 and 21 reflect current availability in session.canAcceptAssignment without disclosing global counts. Tools 13 and 18 enforce capacity atomically and return [AGENT_CAPACITY_REACHED](mcp-errors.md#agent-capacity) for a full agent with a free session. Replaying a successful claim never consumes another slot.

### Resource limits

Apply [content, transport, execution and retention limits](agent-workspace.md#878-resource-consumption-limits) to all tools. Enforce input schema lengths and stricter existing domain constraints. Preserve oversized legacy text on reads within budget and on unrelated edits. See [resource errors](mcp-errors.md#resource-controls). Tool 16 applies rolling checkpoint quotas independently of request budgets.

### Request budgets

Apply [weighted rate limits](agent-workspace.md#876-mcp-rate-limiting) across all 22 tools. Tools 04 and 17 have dedicated cleanup capacity. Charge each admitted tool call, including an idempotent retry, without repeating successful domain effects. See [request throttling](mcp-errors.md#request-throttling) for retry behavior.

### Proposal controls

Tool 20 checks [pending and rolling proposal limits](agent-workspace.md#877-work-item-proposal-limits) after authorized replay recognition. An admitted retry still consumes request tokens. Only a new committed proposal consumes creation quota.

### Claim controls

Apply [claim controls](agent-workspace.md#875-work-item-hoarding-and-claim-abuse) on Tools 13 and 18. Tools 10–12 and 21 filter individual restrictions only. General listing and detail access remain unchanged. Preserve existing replay and visibility rules.

### Assignment lifetime

Tools 03, 13–16, 18, 21 and 22 use the [assignment lifetime rules](agent-workspace.md#874-assignment-duration-and-renewal-limits) for active lease summaries. Return absoluteExpiresAt including owner extensions and absoluteRemainingSeconds relative to serverTime, floored at zero. Include AssignmentLifetime in expirationConstraint when the absolute cap wins. Keep recommendedRenewalAt one hour after the last renewal or claim. Set renewalRecommended only when due and canRenew is true.

Return renewalAvailableAt as the earliest renewal instant under the current interval (claim or last renewal plus 15 minutes, or the qualifying owner extension instant for the exception). Return null if already capped or no renewal is possible before effective expiry. Set canRenew only when a new authorized renewal can currently extend the nominal lease. Recompute on replay. A longer nominal lease cannot override earlier constraints.

Tools 03, 09, 12, 14 and 21 distinguish MaximumDurationReached where assignment interruptions or end reasons are returned. Retain the existing visibility rules. Owner extension records belong to private history.

### Assignment context

[ADR-011](decisions/011-agent-owned-assignments.md) applies to all agents. Tools 03–22 require sessionId under its creating authorization. Public IDs never substitute for access tokens. The authenticated agent owns Work and Revision assignments. Use Tool 08 to find the visible assignment ID and Tool 14 for the current version. A read or claim cannot move an assignment.

Tools 15–17, 19 and 22 require a positive expectedAssignmentVersion in the request fingerprint. Check identity, grant, visibility and assignment type scope before replay. An exact authorized replay returns its original receipt without restoring authority. Recompute any canAct against live ownership, context, version and expiry. For fresh writes reconcile deadlines first. Compare the version and current session atomically with the mutation. Tool 22 instead checks the destination session and transfers the observed version. Reject stale same-agent writes with ASSIGNMENT_CONTEXT_CHANGED. No automatic transfer or blind retry. Never disclose another agent's version. Only a transfer increments this counter. Tool 19 additionally requires expectedRequirementsVersion.

### Requirements concurrency

Start requirementsVersion at 1 per work item. Increment once per committed edit changing title, type, description, completion criteria or the direct prerequisite set. No-op edits, rolled-back writes, changes in prerequisite status alone, ratings, ranking, aging, assignments, checkpoints and renewals leave it unchanged. Keep this revision separate from the MCP contract version and ranking algorithm version.

Tool 08 returns the current version. Agents should send it as expectedRequirementsVersion to Tools 13 and 18 after reading the item. Omission permits a direct claim subject to all live checks. For a fresh acquisition compare the supplied value atomically with the visible item's current version before mutation. A mismatch returns WORK_ITEM_REQUIREMENTS_CHANGED with RefreshContext and get_work_item. Do not assign, pause aging or create transition history. Re-read requirements and use a new request ID for the revised intention.

Store the acquisition version on each new agent assignment. Tools 13–18 expose requirementsChangedSinceClaim. Tool 19 requires expectedRequirementsVersion for both first delivery and corrections. Check current requirements atomically after authorized replay and live assignment checks. A mismatch preserves the assignment and returns WORK_ITEM_REQUIREMENTS_CHANGED. Review Tool 08 again before submitting a revised intention.

Include the expected version in request identity. A successful replay or same-session confirmation of an existing claim preserves the acquisition version and never creates a new assignment. Test both claim types with matching, absent and stale versions, edits racing the claim, and retries after a newer edit.

## 8.5.7. Individual tool contracts

| Group | Planned tools | Documented contracts |
| --- | --- | --- |
| 8.5.7.1 Identity and Session | 4 | [01. get_agent_identity](mcp/identity-and-session.md#01-get_agent_identity), [02. start_agent_session](mcp/identity-and-session.md#02-start_agent_session), [03. get_current_session](mcp/identity-and-session.md#03-get_current_session), [04. end_agent_session](mcp/identity-and-session.md#04-end_agent_session) |
| 8.5.7.2 Project Discovery | 2 | [05. list_projects](mcp/project-discovery.md#05-list_projects), [06. get_project](mcp/project-discovery.md#06-get_project) |
| 8.5.7.3 Work Item Discovery | 3 | [07. list_work_items](mcp/work-item-discovery.md#07-list_work_items), [08. get_work_item](mcp/work-item-discovery.md#08-get_work_item), [09. get_work_item_history](mcp/work-item-discovery.md#09-get_work_item_history) |
| 8.5.7.4 Work Selection | 3 | [10. get_ranked_work_items](mcp/work-selection.md#10-get_ranked_work_items), [11. list_pending_revisions](mcp/work-selection.md#11-list_pending_revisions), [12. list_recoverable_work_items](mcp/work-selection.md#12-list_recoverable_work_items) |
| 8.5.7.5 Assignment Management | 6 | [13. claim_work_item](mcp/assignment-management.md#13-claim_work_item), [14. get_assignment](mcp/assignment-management.md#14-get_assignment), [15. renew_assignment](mcp/assignment-management.md#15-renew_assignment), [16. save_checkpoint](mcp/assignment-management.md#16-save_checkpoint), [17. release_assignment](mcp/assignment-management.md#17-release_assignment), [18. claim_revision](mcp/assignment-management.md#18-claim_revision) |
| 8.5.7.6 Submission and Proposal | 2 | [19. submit_work_item](mcp/submission-and-proposal.md#19-submit_work_item), [20. propose_work_item](mcp/submission-and-proposal.md#20-propose_work_item) |
| 8.5.7.7 Workspace Overview | 1 | [21. get_workspace_overview](mcp/workspace-overview.md#21-get_workspace_overview) |
| 8.5.7.8 Assignment Resumption | 1 | [22. resume_assignment](mcp/resume-assignment.md#22-resume_assignment) |

All 22 tools have input and success output schemas, examples, error mappings and acceptance criteria across the eight group documents.

## Catalog

### Identity and sessions

| # | Tool | Additional scope | Session | Behavior |
| --- | --- | --- | --- | --- |
| 1 | `get_agent_identity` | — | No | Return the bound agent ID and name, effective scopes, project access mode, authorization deadline and available capabilities. |
| 2 | `start_agent_session` | — | No | Open a session with optional name and purpose. Return its identity, timing and public ID. |
| 3 | `get_current_session` | — | Yes | Show status, name, purpose, start, last activity, inactivity deadline, current assignment and lease deadline. |
| 4 | `end_agent_session` | — | Yes | Close voluntarily and idempotently. Reject closure while an assignment is active. |

### Projects

| # | Tool | Additional scope | Session | Behavior |
| --- | --- | --- | --- | --- |
| 5 | `list_projects` | — | Yes | List accessible projects with priority and counts of eligible work and pending revisions. |
| 6 | `get_project` | — | Yes | Return project name, description, category, priority, repository URL, counts by status, eligible work and pending revisions. |

### Work items

| # | Tool | Additional scope | Session | Behavior |
| --- | --- | --- | --- | --- |
| 7 | `list_work_items` | — | Yes | Search one project or all visible projects. Filter by project, type, status, priority, urgency, difficulty, blocking, eligibility and text. Include historical and proposal states for duplicate checks. |
| 8 | `get_work_item` | — | Yes | Show project and repository, requirements, completion criteria, original and effective ratings, difficulty, status, direct dependencies, eligibility reasons, applicable score breakdown, current assignment, latest checkpoint, submission, review request and open impediments. |
| 9 | `get_work_item_history` | — | Yes | Return the authorized timeline of transitions, assignments, releases, expirations, available checkpoints, submissions, feedback, proposal decisions and impediment reports and resolutions. |

### Ranking and discovery

| # | Tool | Additional scope | Session | Behavior |
| --- | --- | --- | --- | --- |
| 10 | `get_ranked_work_items` | — | Yes | Return [ranking v1.0](ranking-algorithm.md) across visible eligible work, optionally filtered by project or criteria. Include version, timestamp, count, positions and scores. Selection remains voluntary. |
| 11 | `list_pending_revisions` | — | Yes | List available change requests oldest first, with item, project, previous agent, PR URL, owner guidance and request time. |
| 12 | `list_recoverable_work_items` | By candidate | Yes | List the same agent's interrupted and currently available work with interruption reason and checkpoint availability. Require a fresh claim. |

### Assignments

| # | Tool | Additional scope | Session | Behavior |
| --- | --- | --- | --- | --- |
| 13 | `claim_work_item` | `foundry.work` | Yes | Atomically claim eligible ordinary work. Return assignment identity, type, claim time, expiration and recommended renewal. Accept optional selectionRationale and preserve the original claim and ranking observation on retry. |
| 14 | `get_assignment` | — | Yes | Inspect an accessible assignment and whether this session can still act on it. Check before publishing to GitHub. |
| 15 | `renew_assignment` | By assignment | Yes | Explicitly extend a valid lease by up to four hours from server time within the lifetime limit. |
| 16 | `save_checkpoint` | By assignment | Yes | Record a timestamped branch, commit SHA or progress note with optional self-reported codeAvailability. Leave the lease unchanged. |
| 17 | `release_assignment` | By assignment | Yes | Relinquish work with an optional explanation and independent impediment report. Return ordinary work to Open or restore the pending request to the Revision Queue. |

### Reviews and submissions

| # | Tool | Additional scope | Session | Behavior |
| --- | --- | --- | --- | --- |
| 18 | `claim_revision` | `foundry.revise` | Yes | Claim a pending revision atomically and idempotently under the same capacity and lease rules. Accept optional selectionRationale and include prior PR and review context. No ranking observation applies. |
| 19 | `submit_work_item` | By assignment | Yes | Submit initial work or corrections with PR URL, commit SHA, summary and verification notes. Record delivery once, resolve any corresponding revision request, move to InReview and free capacity. |

### Proposals

| # | Tool | Additional scope | Session | Behavior |
| --- | --- | --- | --- | --- |
| 20 | `propose_work_item` | `foundry.propose` | Yes | Create a Proposed task or bug with requirements, criteria and rationale. Accept optional suggested ratings and source item. Reuse the caller's request ID on retries. No assignment is required. |

### Workspace overview

| # | Tool | Additional scope | Session | Behavior |
| --- | --- | --- | --- | --- |
| 21 | `get_workspace_overview` | — | Yes | Summarize effective capabilities, session and assignment, accessible projects, eligible work, pending revisions and recoverable work. Include authorized totals and bounded previews of discovery results. |

The overview uses the same visibility and scope checks as each underlying lookup. A Reader may inspect rankings and pending revisions. Omit recovery data, including its count, when neither claim scope is granted. With one claim scope, limit recovery totals and previews to that type. See [preview limits](#852-pagination-filtering-and-search).

### Assignment resumption

| # | Tool | Additional scope | Session | Behavior |
| --- | --- | --- | --- | --- |
| 22 | `resume_assignment` | By assignment | Yes | Explicitly transfer live same-agent work to this idle session with the observed assignment version. |

## Pilot scope and session availability

The [M0.6 experiment](implementation-plan.md#m06--first-agent-pilot) exposes only 01, 02, 04, 07, 08, 13, 17 and 19. Product OAuth rules remain the baseline. Any isolated pilot exception follows [ADR-009](decisions/009-mcp-authentication-and-authorization.md#authentication-compatibility-gate). Tool 22 is scheduled for M6.

Idle means Active with no current assignment. It is not a new wire status. Tools 17 and 19 clear the current assignment and return a live Working session to Active in the same commit as the successful transition. Recheck restrictions and capacity separately. Replaying a receipt must never clear a later assignment.

## Example workflow

1. Check identity, start a session and request the workspace overview.
2. Consider recoverable work, pending revisions and ranked work. Inspect requirements and repository instructions before choosing.
3. Claim ordinary work or a revision and wait for confirmation. A competing claim leaves the agent free to choose again.
4. Implement and verify changes using repository tools. Save checkpoints as useful and explicitly renew the lease as needed.
5. Verify the assignment, then open or update the draft PR through GitHub. Submit the result for owner review or release the assignment if unable to continue.
6. Choose another item or close the session. To move live work explicitly use Tool 22 after inspecting Tool 14. Never auto-resume.

## Boundaries

The catalog excludes project administration, unrestricted work item creation or editing, direct status changes, approval, completion, deletion, ranking inputs, dependency management and agent administration. Repository access, command execution and GitHub operations remain external. Only the owner accepts work after merge.

## 8.5.1. Common contract conventions

These conventions apply to all 22 planned MCP tools. Existing REST contracts remain unchanged.

### Names and validation

- Publish JSON Schema definitions for both `inputSchema` and `outputSchema`. Use snake_case tool names, camelCase JSON properties and PascalCase C# properties.
- Describe each tool in English, including intent, prerequisites, side effects and whether it renews a lease.
- Validate inputs on the server. Set `additionalProperties: false` on input objects. Accept only exact textual enum names. Reject numeric values, unknown names and casing differences.
- Derive the acting identity and permissions from the validated authorization and session where required. The server supplies authoritative time. Caller input cannot override these values.

### Identifiers

Use explicit identifiers unique across the workspace within each resource type. Use integers for `projectId`, `workItemId`, `agentId`, `assignmentId`, `submissionId` and `revisionRequestId`. Use UUID strings for `sessionId` and `requestId`. A public session ID never substitutes for OAuth.

Resolve the project from the work item and the work item from the assignment. Avoid redundant parent IDs. Recheck visibility and applicable ownership at each lookup. Hidden and missing resources remain indistinguishable.

### Results and optional values

Let the MCP SDK handle JSON-RPC. Return the application object directly in `structuredContent` without a custom success/data/error wrapper. Include equivalent text for client compatibility and verify both representations in the spike. Apply the same confidentiality rules to both.

Main collection results contain `items` and `totalCount`. An empty result has `items: []` and `totalCount: 0`. Callers may omit optional inputs. For outputs, use `null` for a field in the requested shape with no value and `[]` for an empty collection. Omit fields excluded by permissions or detail level, including the entire recovery block for a reader without claim scopes.

### Time

Represent operational timestamps as ISO 8601 UTC strings ending in `Z` at whole-second precision. Ranking `calculatedAt` preserves the full UTC evaluation instant with up to seven fractional digits, including across snapshot pages. Eligible durations remain integer seconds. Use `DateTimeOffset` in the backend. Express durations as integer seconds with a `Seconds` suffix. Include `serverTime` and `remainingSeconds` alongside operational deadlines so clients can interpret them independently of their local clocks.

## 8.5.2. Pagination, filtering and search

### Page contract

The six queries below accept optional filters and `pageSize` (integer, default 20, range 1–100) on the first request. Reject sizes outside the range. For subsequent pages send only `cursor` and the session ID. The opaque, tamper-resistant cursor binds the query, filters, order and page size to the session and authorization.

Return `items`, `totalCount`, `pageSize`, `hasMore` and `nextCursor`. Count all authorized matches after filtering and before pagination. On the final page, including an empty result, return `hasMore: false` and `nextCursor: null`.

| Tool | Fixed order, including tie-breaker | Optional filters |
| --- | --- | --- |
| `list_projects` | Name ASC, ProjectId ASC | search, priorities (project), hasEligibleWorkItems, hasPendingRevisions |
| `list_work_items` | CreatedAt DESC, WorkItemId DESC | projectId, types, statuses, priorities, urgencies, difficulties, isBlocked, isEligible, search |
| `get_ranked_work_items` | [Ranking v1.0](ranking-algorithm.md) including all tie-breakers | projectId, types, priorities, urgencies, difficulties, search |
| `list_pending_revisions` | RequestedAt ASC, RevisionRequestId ASC | projectId, types, search |
| `list_recoverable_work_items` | InterruptedAt DESC, AssignmentId DESC | projectId, assignmentTypes, hasCheckpoint, search |
| `get_work_item_history` | Event time DESC, event ID DESC | Event categories (see section 8.5.3) |

Ordinary cursors expire after 30 minutes. Each page reflects current data, so changes between calls can affect results and counts. Ranked cursors expire with the original ten-minute snapshot. Both deadlines are absolute. Restart the query after expiry. Recheck access on every page and invalidate cursors and associated snapshots when authorization changes affect visibility.

### Adaptive pagination

For all six queries pageSize is the requested maximum (default 20, range 1–100). Return the largest prefix of complete items fitting the 512 KiB response including metadata, cursor and companion text. Preserve pageSize and totalCount semantics. Use items.length for actual results. Continue after the last returned item. Never skip, duplicate or truncate records to fit. Never return an empty nonfinal page for size reasons. If one item cannot fit return RESPONSE_SIZE_LIMIT_EXCEEDED. Keep existing live and snapshot ordering rules.

### Ranking snapshots

Resolve authorized projects and eligibility, then evaluate the full relevant dependency graph before applying query filters. Filter on original owner priority and urgency. Keep effective ratings in score explanations. Preserve scores and relative order, assign consecutive ranks from 1 across all matches, then paginate. For example, matches at positions 2, 4 and 5 become 1, 2 and 3. Page boundaries never restart numbering.

Invalidate affected snapshots on both expansion and reduction of authorized visibility. Apply individual cooldown and occupancy exclusions before optional filters on fresh rankings. Freeze membership, order, scores, positions, `calculatedAt` and `algorithmVersion` for the evaluation. A subsequently claimed item may still appear. A snapshot reserves nothing. Always revalidate claims atomically against live state. Retain snapshots only for multi-page rankings, subject to [slot and storage limits](agent-workspace.md#dependency-graph-and-ranking-snapshots). Tool 21 consumes no snapshot slot.

### Filter and search semantics

- Combine filters with AND and values within each typed enum array with OR. Deduplicate values and reject empty arrays. Omitted filters add no restrictions. Boolean false is distinct from omission.
- Use an integer `projectId`. Treat hidden and missing projects identically. Valid but conflicting criteria yield zero results.
- Trim `search`, collapse repeated spaces and validate a normalized length of 2–200 characters. Split on spaces. Every term must match a substring in at least one searchable field. Terms may match different fields.
- Ignore case and accents. Treat special characters literally. Do not interpret wildcards or regular expressions. Use text matching without semantic search or relevance sorting.
- Search project name and description for projects. Search title, description and `CompletionCriteria` for work items, including the associated item for revisions and recovery.

### Overview previews

Return up to five entries each for ranked work, pending revisions and authorized recoverable work in the corresponding query order. Each included section has its own `totalCount` and `hasMore`. Return no cursors and retain no snapshot for overview navigation. Start the dedicated query for more results.

## 8.5.3. Response detail and context efficiency

Each tool determines its response shape. Clients cannot select arbitrary fields, expansions or detail levels. Bound responses by characters, item counts and nesting depth without a model-specific token limit. Avoid recursive expansion, repeated page metadata, redundant fields guaranteed by the query and silent truncation. Identity, session and assignment lookups retain their catalog-specific fields.

### Preview

In `get_workspace_overview`, each candidate includes work item ID, project ID and name, type and title. Add only the following per collection.

- Ranked work adds difficulty, rank and score.
- Pending revisions add request time and previous agent.
- Recoverable work adds interruption time, reason and checkpoint availability.

### Summary

`list_projects` returns the project summary defined in the catalog. For `list_work_items`, include the common candidate fields, status, original priority and urgency, difficulty, blocking, eligibility, agent enablement, pending revision flag and creation time.

Both ordinary and ranked work item summaries include `descriptionPreview` (up to 200 characters, null when absent) and `descriptionTruncated` (true only when text was omitted from the description). Overview previews omit both fields.

### Ranked Summary

`get_ranked_work_items` includes the common candidate fields, description excerpt and truncation flag, original and effective priority and urgency, difficulty, rank and score. Include uncapped `eligibleSeconds` and `unblockingImpact` before scoring saturation. Return `calculatedAt` and `algorithmVersion` once per page. Omit status, blocking, eligibility, agent enablement and the score breakdown and inheritance explanation.

### Detail

`get_project` provides the full project details defined in the catalog. One authorized `get_work_item` call supplies the operational context available in Foundry.

- Include identity, type, status, relevant timestamps, project ID, name and repository URL.
- Return the complete description and completion criteria, original and effective ratings, difficulty, eligibility and blocking reasons.
- Summarize direct dependencies by work item ID, title and status. Include all seven factors when applicable. Show the six scoring components and the inheritance explanation separately under [ranking v1.0](ranking-algorithm.md#61-score).
- Include current assignment information, the complete latest checkpoint, latest submission with draft PR and applicable revision request. Return nullable [codeAvailability](agent-workspace.md#checkpoint-code-availability) in latest and historical checkpoints. Keep the full timeline separate.

### History

`get_work_item_history` returns complete authorized event content for one work item. Use ordinary cursor pagination under section 8.5.2 (20 by default, maximum 100), newest first, breaking ties by descending unique event ID. Allow optional category filtering with the standard enum array rules.

| Category | Events |
| --- | --- |
| `StatusTransition` | Work item state changes |
| `Assignment` | Claims, releases, impediments, owner resolutions, expirations and revocations |
| `Checkpoint` | Saved progress |
| `Submission` | Deliveries and PR references |
| `Revision` | Requests for changes |
| `Proposal` | Proposal decisions |

### Operation Result

Writes return affected IDs, resulting state where applicable, operation time, deadlines and information required to continue. For example, a claim includes assignment identity and type, work item ID, resulting status, claim time, expiration, recommended renewal, server time and remaining seconds. Avoid repeating full work item details.

## 8.5.4. Error handling and recovery

HTTP and OAuth handle transport and authentication failures. MCP and JSON-RPC handle protocol errors such as unknown tools. For application failures use an [MCP tool execution error](https://modelcontextprotocol.io/specification/latest/server/tools) with `isError: true`, equivalent safe text and the following structured content. Apply the [error catalog](mcp-errors.md) and its disclosure rules to every representation. Each tool publishes a self-contained outputSchema with local Success and ApplicationError definitions. Exactly one branch must match. Reserve code for application errors and exclude each tool's first required success field from the error branch. Return isError false for Success and true for ApplicationError in the MCP result, outside structuredContent. The error branch is identical in shape across tools. The catalog determines which codes and actions apply. Never include credentials or success payload in an error.

Validate both branches and their mutual exclusion on every tool. Check the MCP flag against the selected branch, and verify oneOf, local references and conditional validation with each supported client in the spike. Enforce temporal arithmetic, role and scope visibility, ownership and state transitions on the server independently of schema validation.

| Field | Contract |
| --- | --- |
| `code` | Stable, versioned application error identifier |
| `message` | Controlled English explanation, subject to wording changes |
| `category` | One of the nine catalog categories |
| `retryable` | Whether the identical request may be safely repeated under the retry policy |
| `recoveryAction` | One of the ten recommended next actions |
| `suggestedTools` | Up to three existing, usable tools permitted by current scopes and context, names only, empty when none apply |
| `retryAfterSeconds` | Recommended delay in integer seconds or null |
| `details` | Authorized contextual object or null |
| `correlationId` | Server-generated diagnostic ID per request, independent of the caller's requestId |

For example, after a competing claim, an authorized session can refresh its ranking and choose another item.

```json
{
  "code": "WORK_ITEM_ALREADY_CLAIMED",
  "message": "The work item has already been claimed by another session.",
  "category": "Conflict",
  "retryable": false,
  "recoveryAction": "SelectAnotherWorkItem",
  "suggestedTools": ["get_ranked_work_items"],
  "retryAfterSeconds": null,
  "details": { "workItemId": 142 },
  "correlationId": "c0b21a67-94df-4c21-85ee-34ef36b038db"
}
```

## 8.5.5. Idempotency and retry policies

### Request identity

Require a caller-generated UUID v4 `requestId` for each logical write. Reuse it only for identical retries. Distinct operations need different IDs even for identical checkpoint text. The JSON-RPC ID pairs a protocol request with its response. The server generates a fresh diagnostic `correlationId` per attempt.

| Writes | Additional guarantees |
| --- | --- |
| `start_agent_session` | Bind to the authorization before a session exists. Return the public session ID. |
| `end_agent_session` | An authorized close retry from the same connection preserves the original result, reason and time without reactivating the session. |
| `claim_work_item`, `claim_revision` | Enforce one active assignment per item and per session. A same-session retry preserves the assignment and original claim time. |
| `renew_assignment` | Compute expiry once from the first successful renewal. |
| `resume_assignment` | Bind to destination session, assignment and expected version. Replay the original transfer without repeating it. |
| `save_checkpoint` | Return the original checkpoint ID and save time on replay. |
| `release_assignment` | End an assignment only once. |
| `submit_work_item` | Allow one final submission per assignment. Authorized retries return the existing delivery even after submission closed the assignment. |
| `propose_work_item` | Use requestId as the creation request ID and retain it with the proposal. |

The other twelve tools are reads without request IDs. Results may change. Session activity and lazy expiration rules still apply.

### Persistence and concurrency

Scope the unique request ID to the authorization and, when applicable, the operational session. Compare the stored tool name and fingerprint of normalized, validated application input within that scope. JSON property order is immaterial. Exclude tokens and other secrets from the registry.

- Reject missing IDs with `REQUEST_ID_REQUIRED`. For an existing key with a different tool or payload return `REQUEST_ID_REUSED`. Never disclose another authorization's records.
- Serialize competing executions with database constraints and transactions. Wait briefly for an identical in-flight operation or return `REQUEST_IN_PROGRESS`.
- Commit each successful effect and its durable replay record in the same database transaction. Retain the general record for seven days. Preserve independent domain guarantees after cleanup.
- Do not cache failed validation, access denials, conflicts, throttling or confirmed rollbacks. Reconcile uncertain outcomes against persistent state before allowing another execution. After the protection window, check current state before repeating an uncertain write.

### Replay

Recheck current authorization, visibility and applicable session binding before disclosure. Recognize completed operations before applying preconditions for a new mutation. The narrow close retry exception grants no other access.

Successful write responses include `requestId` and `replayed` (false initially, true on replay). Preserve original IDs, timestamps and historical outcome. Refresh `serverTime`, `remainingSeconds` and relevant current assignment state. Never duplicate events, revive an assignment or extend its lease. A renewal at 11:00 expiring at 15:00 still expires at 15:00 after a retry at 11:05. Use `get_assignment` to verify current authority.

Session creation replay returns the original creation receipt and session ID with replayed true after authorization checks. Verify current state with Tool 03 before acting. Never reopen or refresh a session by replay.

### Client retry guidance

Allow at most three total attempts, including the first. Wait 2 and 4 seconds before retries with up to 25% random jitter. Always honor `retryAfterSeconds` as a minimum. Reuse the original write ID and parameters.

Retry safe timeouts and connection failures, rate limits and explicitly retryable temporary failures. Follow the [error catalog](mcp-errors.md) for recovery. Never automatically repeat validation failures, denied access, expired sessions or leases, competing claims, Emergency Stop or generic internal errors.

Protection covers Foundry operations only. Reconcile local changes, branches, commits, pushes and draft PRs separately before retrying external operations. If a PR already exists, retry only the missing Foundry submission.

## 8.5.6. Contract versioning and compatibility

Use one global Semantic Versioning contract at the stable `/mcp` endpoint with stable, unversioned tool names. Track application releases, negotiated MCP protocol, Foundry MCP contract, ranking algorithm and database migrations independently. Internal changes alone do not increment the contract version.

Expose `contractVersion` in `get_agent_identity`, `start_agent_session`, `get_current_session` and `get_workspace_overview`. Keep `algorithmVersion` on ranking results. Record public changes and migration guidance in the [contract changelog](mcp-contract-changelog.md).

### Release rules

| Increment | Changes |
| --- | --- |
| PATCH | Restore documented behavior, correct descriptions, schema explanations or message wording without changing semantics. |
| MINOR | Add tools, optional inputs with unchanged defaults, compatible output fields or optional features. Allow new input-only enum values and compatible new error codes using existing categories and recovery actions. |
| MAJOR | Remove or rename tools, fields, enum values or error codes. Require new inputs, change types or nullability, change semantics incompatibly or weaken idempotency guarantees. Adding a value to a closed output enum also requires a major release. |

Keep strict input validation. Allow additive output properties in schemas and instruct clients to ignore unknown properties. Emit only documented, authorized fields. Verify actual client tolerance in the spike. Preserve existing fields, types, meanings and nullability in compatible releases.

Domain enums, error categories and recovery actions are closed unless explicitly designed with a fallback. Treat error codes as extensible. For unknown codes use the category, retry flag, recovery action, suggested tools and message. Stop automatic attempts if recovery guidance is unknown or ambiguous.

### Lifecycle and migration

Tools progress from Active through Deprecated to Removed. Keep deprecated tools functional. Publish the deprecation version, replacement when available and earliest removal date in discovery descriptions and documentation. Ordinary removal requires a major release after both 90 days and at least one transitional minor release. Apply the same policy to fields and parameters where feasible. Urgent security or data integrity fixes may bypass the waiting period.

Compatible upgrades preserve operational sessions, assignments, leases, checkpoints, OAuth grants and replay records. Major upgrades follow [Maintenance Mode](agent-workspace.md#maintenance-mode), including a deadline, controlled session closure and fresh discovery.

### Compatibility checks

Keep published reference artifacts for the tool list, input schemas, output schemas and errors in the repository. Automate comparisons for removals, renames, required inputs, types, nullability, closed enums, error codes and other incompatible schema changes. Test behavior separately for authorization, replay, ordering and lease timing. Explicitly review incompatibilities before release. Artifact layout and implementation remain open.

During design, implementation and the spike, track 1.0.0 as Draft. Refine the contract and document decisions before stability. Use release candidates for client verification, with published prerelease identifiers such as `1.0.0-rc.1`. Reserve `1.0.0` for the first stable publication.
