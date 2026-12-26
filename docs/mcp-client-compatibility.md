# Foundry MCP client compatibility

Sections 8.8.1–8.8.10 approved on 2026-12-25. Public capability evidence remains preliminary. No real client has been verified against Foundry.

## 8.8.1. Compatibility strategy

Evaluate ChatGPT Dot, Meta Muse and Codex independently. Qualify specific combinations of client, environment, subscription, configuration and negotiated protocol revision. Compatibility grants no permissions and is independent of OAuth scopes, project access and agent limits. Maintain evidence here rather than on Agent records.

### Levels and gates

| Level | Required demonstration | Gates |
| --- | --- | --- |
| L0 Incompatible | A mandatory access requirement demonstrably fails for this configuration. Missing evidence alone cannot establish L0. | No operational access |
| L1 Workspace Reader | Secure sessions, authorized project and work discovery, ranking, analysis and closure | A–C |
| L2 Workspace Contributor | L1 plus authorized MCP writes, including claim, progress, release or submission as permitted | A–D |
| L3 Development Agent | L2 plus repository access, implementation, build, verification, push, draft PR and Foundry submission. Occasional owner confirmations are acceptable. | A–E |
| L4 Autonomous Development Agent | L3 plus sustained independent execution, consecutive assignments, recovery, escalation and orderly closure without recurring approval for preauthorized work | A–F |

- **A · Authentication and transport.** Verify remote Streamable HTTP over HTTPS, OAuth authorization, resource audience, expiry, refresh, revocation and credential confidentiality.
- **B · Session management.** Require authenticated session selection, isolation across agents and grants, reconnect and expiry. Test explicit transfer and stale context denial for assignment-capable clients.
- **C · Tool compatibility.** Test discovery, input and output schemas, local references, nullable fields, enums, structured success and error branches and distinct HTTP, OAuth, protocol and application errors.
- **D · Write safety.** Test preconditions, request identity, idempotency, bounded retries, uncertain outcomes and stopping after loss of authority.
- **E · Development and GitHub.** Verify actual repository changes, checks, remote head, draft PR and submission on a dedicated test repository.
- **F · Autonomy.** Verify long runs, lease renewal, checkpoints, consecutive tasks, proper owner escalation and completion without repeated prompts for authorized operations.

### Verification status

| Status | Meaning |
| --- | --- |
| NotEvaluated | No assessment yet |
| UnderEvaluation | Evidence gathering or testing in progress |
| Verified | All gates for the stated level demonstrated |
| PartiallySupported | A tested subset works with documented limitations |
| Unsupported | A confirmed incompatibility prevents required operation |
| RevalidationRequired | Material changes require renewed evidence |

Never approve operational use with a failed or unverified mandatory gate. Recheck affected gates after material client, protocol, authentication, contract or execution environment changes.

### Architecture and implementation gates

Keep the [single remote server](decisions/008-mcp-server-architecture-and-transport.md) and shared application use cases. Require evidence before adapting registration, protocol negotiation, schemas, context handling or metadata. Never weaken authorization, duplicate domain behavior or privilege a reported client name. Discuss additional endpoints, client-side components, intermediaries and dependencies before adoption.

| Milestone | Evidence from at least one real client | Decision unlocked |
| --- | --- | --- |
| A · MCP feasibility | Remote connection, OAuth, grant-bound sessions, protected read, controlled write, structured response and ordinary error recovery | Finalize OAuth and MCP session implementation subject to the [existing feasibility spike](agent-workspace.md#822-authorization-server-feasibility-spike) |
| B · Development feasibility | Discover, claim, modify, verify, push, open a draft and submit to Foundry in one test workflow | Complete agent development workflow |
| C · Autonomous feasibility | Sustain a run, renew, checkpoint, recover from an error, deliver, select another assignment and close without unnecessary confirmations | Claim full autonomous operation for that tested configuration |

Do not combine unrelated client results to claim an end-to-end pass. Work item evolution, dependencies, ranking and independent owner features can proceed separately. A milestone demonstration does not certify untested tools or clients.

### Test environment and evidence

Use synthetic projects, users and markers, separate test credentials, least privilege and an authorized dedicated repository for GitHub tests. Exclude personal projects, deployment and merge. Check observable server, database and repository effects. A model's report alone is insufficient. Retain redacted evidence only.

For each run record provider, client and version if available, environment, subscription, workspace policies, negotiated MCP revision, authentication and registration method, gates and scenarios, observed results, highest verified level, status, last verification date, limitations, confirmation prompts, incremental costs and reproducible evidence links.

## 8.8.2. Target clients and capability matrix

### Validation order

1. Use local Codex Desktop as the technical reference for transport, OAuth, sessions, tools and repository delivery. Evaluate CLI, IDE and cloud separately. Do not transfer a pass between surfaces.
2. Prioritize ChatGPT Dot for autonomous delegation. Check custom server availability in the actual account, plugin access from Dot, execution mode and confirmation rules independently.
3. Use Meta Muse for cross-provider interoperability. Check regional access and custom MCP registration first. Muse compatibility does not block the first release.

Keep Foundry provider-independent. The order guides tests only. Use a controlled MCP test client to isolate server and client behavior, preferring existing tools or SDKs before considering a small .NET console harness. Cover negotiation, discovery, test OAuth, versioned session transfers, deterministic calls, errors, retries, concurrency and interruptions. Controlled tests supplement real-client evidence and cannot satisfy milestone A alone.

### Preliminary capability assessment

| Capability | Codex Desktop local | ChatGPT Dot | Meta Muse |
| --- | --- | --- | --- |
| Remote Streamable HTTP and MCP OAuth | Documented for Codex, verify desktop build | Verify actual workspace and Dot access | Unconfirmed |
| Registration | CIMD and DCR documented, test OpenIddict | Verify supported mechanism | Unconfirmed |
| Operational session context | Verify grant and agent identity | Test public UUIDs and version checks | Unconfirmed |
| All 22 tool contracts and safe writes | Test | Test | Unconfirmed |
| Local development, build and test | Local environment available, test end to end | Verify environment | Unconfirmed |
| GitHub delivery, long runs and renewal | Test | Test background permissions separately | Unconfirmed |
| Full Foundry workflow | Untested | Untested | Untested |

Preliminary public documentation review on 2026-12-25. These findings are separate from approved design decisions. No negotiated protocol revision, incremental account cost or runtime result has been established.

| Client | Evidence | First unresolved question | Status | Verified level |
| --- | --- | --- | --- | --- |
| OpenAI Codex | [Remote MCP and OAuth](https://developers.openai.com/codex/mcp/) including CIMD and DCR. [Plan access](https://help.openai.com/en/articles/11369540-using-codex-with-your-chatgpt-plan) varies by environment. | Can the actual local client select the correct session and submit versioned writes? | UnderEvaluation | — |
| OpenAI ChatGPT Dot | [Dots and plugin permissions](https://help.openai.com/en/articles/20001529-dots-privacy-security-and-safety-faqs). [Full custom MCP on ChatGPT web](https://help.openai.com/en/articles/12584461-connecting-custom-mcp-servers-in-chatgpt) is documented for Business and Enterprise/Edu. | Can this Dot use the custom server in the intended account and execution mode, and preserve the session context? | UnderEvaluation | — |
| Meta Muse | [Muse subscriptions](https://www.meta.com/en-gb/help/subscriptions/1021145227643680/) describe regional and account restrictions. Custom remote MCP support was not established in the material reviewed. | Is custom remote MCP registration available on this account at all? | UnderEvaluation | — |

### Confidentiality risk

Tool 02 returns a public session ID. Test OAuth credential protection, operational context routing and stale-write handling separately.

### Costs and limitations

Start with existing subscriptions. Target zero incremental monthly cost across hosting, database, OAuth, MCP, client and infrastructure. Separate existing fees, included usage and additional costs for sustained runs. Verify actual account access before recommending any upgrade. Require owner approval before incurring costs and avoid mandatory provider dependencies.

Published USD examples are not local quotes. [Dot access](https://help.openai.com/en/articles/20001530-getting-started-with-your-dot) and [Plus pricing](https://help.openai.com/en/articles/6950777-what-is-chatgpt-plus) do not guarantee custom MCP support. [Business billing](https://help.openai.com/en/articles/8792536-managing-billing-and-seats-in-chatgpt-business) depends on seat and billing choices. Meta lists limited free usage, Power at USD 20 and Max at USD 100 monthly. Verify actual regional availability, permissions, quotas, billed seats and incremental costs before any purchase. No subscription upgrade is assumed.

## 8.8.3. MCP protocol and transport compatibility

Follow [ADR-008](decisions/008-mcp-server-architecture-and-transport.md). Use one remote HTTPS /mcp endpoint with stateless Streamable HTTP. AgentSession, grants and leases remain independent of connections and process memory. Prefer complete JSON responses for ordinary operations. Verify request-scoped SSE when required by protocol or client. Avoid a dependency on persistent streams or sticky sessions for operational state.

Target [2026-07-28](https://modelcontextprotocol.io/specification/2026-07-28/basic/transports/streamable-http) first. Exercise per-request version and capability metadata, matching HTTP headers, optional server/discover and version errors. Evaluate [2025-11-25](https://modelcontextprotocol.io/specification/2025-11-25/basic/transports) on the same endpoint only if a target client needs the older initialize handshake and the SDK supports it. Avoid persistent transport sessions there if possible. No hand-written legacy stack. Record tested revision per client and follow the [compatibility rules](https://modelcontextprotocol.io/specification/2026-07-28/basic/lifecycle).

Prefer the [official C# SDK](https://github.com/modelcontextprotocol/csharp-sdk). Evaluate ModelContextProtocol and ModelContextProtocol.AspNetCore versions during the spike against .NET 10, revision support, stateless hosting, authentication, DI, cancellation, schemas and errors. Keep protocol integration at the API boundary. No package version or additional dependency is adopted yet.

Support tools, discovery, structured output, execution errors, server instructions, version handling and cancellation. Defer resources, prompts, sampling, elicitation, roots, tasks, application push and progress streaming. Keep long-lived work in the Foundry assignment lifecycle.

### Transport scenarios

All cases are planned. Record evidence or a justified non-applicable result for conditional cases.

| ID | Expected evidence |
| --- | --- |
| TR-01 | HTTPS connects with a valid certificate. |
| TR-02 | One /mcp endpoint handles the supported flows. |
| TR-03 | Modern requests carry correct version and metadata. |
| TR-04 | When applicable, the previous revision completes its handshake and calls. |
| TR-05 | Unsupported revisions fail according to protocol without unintended execution. |
| TR-06 | Discovery exposes the 22 contracted tools as specified. |
| TR-07 | Clients interpret complete JSON results correctly. |
| TR-08 | Record SSE behavior through client and hosting proxies. |
| TR-09 | Disconnect preserves persistent operational state. |
| TR-10 | Reconnect preserves a still-valid Foundry context. |
| TR-11 | Application restart preserves functional state. |
| TR-12 | Cancellation leaves no partial writes. |
| TR-13 | Reject inconsistent headers under the applicable revision. |
| TR-14 | Reject an invalid Origin. |
| TR-15 | Enforce the approved request size limit. |

## 8.8.4. OAuth and authorization compatibility

Follow [ADR-009](decisions/009-mcp-authentication-and-authorization.md). Keep authorization and resource server responsibilities separate within Foundry.Api. OpenIddict remains conditional on the [feasibility spike](agent-workspace.md#822-authorization-server-feasibility-spike). Require OAuth 2.1 Authorization Code with PKCE S256 for MCP clients. Public clients must not rely on distributed static secrets. Validate redirects, request correlation and issuer. No weaker fallback.

Use [MCP authorization discovery](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization). Check the HTTP 401 challenge, protected resource metadata, authorization server metadata, endpoints, scopes and PKCE methods behind the public HTTPS proxy. Public discovery exposes no private agents or workspace data. Use the canonical public HTTPS /mcp URI as resource in authorization and token requests. Verify audience isolation on access and refresh. Reject owner sessions for MCP, MCP credentials for private REST and refresh tokens or session IDs alone as access credentials.

Evaluate [registration](https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization/client-registration) in order of available preregistration, Client ID Metadata Documents (CIMD), then Dynamic Client Registration (DCR) when needed and safe. Validate metadata provenance and redirects. Select the smallest demonstrated set. Client registration never determines agent identity. Verify actual OpenIddict support before committing to a method.

Show verifiable client information during owner login and consent. Require explicit selection of an enabled agent, requested scope review, SelectedProjects by default, separate offline_access consent and a denial option. Require foundry.read and independently authorize foundry.work, foundry.revise and foundry.propose. Do not silently grant additional scopes when a client lacks granular selection.

Test 15-minute access tokens, 30 days of refresh inactivity and a 180-day absolute authorization deadline. Refresh rotates credentials while preserving AgentId, AgentAuthorizationId, AgentSessionId, assignments, lease deadlines, limits and usage. Test simultaneous refreshes under shared grants. Use controlled time for long boundaries and observe an actual unattended expiry and refresh with real clients.

| Documentation profile | Minimum level requirement |
| --- | --- |
| Interactive | L1 and L2 may require owner interaction for renewed access. Document limitations. |
| RefreshCapable | L3 requires automatic refresh. |
| Autonomous | L4 requires verified refresh, rotation, context continuity, recovery and prolonged execution. |

Profiles confer no permissions. Mandatory gates still apply. Record confirmation prompts per client and environment.

### OAuth scenarios

All cases are planned. Record client, server and persistence evidence without credentials.

| ID | Expected evidence |
| --- | --- |
| AU-01 | Locate protected resource metadata. |
| AU-02 | Discover the expected authorization endpoints and issuer. |
| AU-03 | Establish a compatible registration method. |
| AU-04 | Complete Authorization Code. |
| AU-05 | Require and validate PKCE S256. |
| AU-06 | Reject requests missing PKCE. |
| AU-07 | Bind consent to the selected agent and permissions. |
| AU-08 | Denial grants no new access. |
| AU-09 | Correct resource indicators bind the MCP resource. |
| AU-10 | Reject wrong-audience tokens. |
| AU-11 | Reject expired access tokens. |
| AU-12 | A valid refresh yields a new access token. |
| AU-13 | Rotate refresh tokens and verify invalidation and reuse handling. |
| AU-14 | Verify concurrent refresh behavior against rotation rules. |
| AU-15 | Revoke one grant immediately while preserving unrelated grants. |
| AU-16 | Disabling an agent revokes all its grants. |
| AU-17 | Emergency Stop suspends access under the approved rules. |
| AU-18 | PauseNewWork preserves existing activity and blocks fresh acquisitions. |
| AU-19 | SuspendImmediately blocks access and refresh while preserving valid grants. |
| AU-20 | Reject cross-use of private REST and MCP credentials. |
| AU-21 | Refresh during work preserves session and lease. |
| AU-22 | Reconnect retains valid context where supported. |
| AU-23 | Enforce both 30-day and 180-day boundaries. |
| AU-24 | Verify persistent credential and authorization validation after restart. |
| AU-25 | Record actual confirmation prompts and unattended behavior per environment. |

## 8.8.5. Operational session context

Use one [trust model](decisions/011-agent-owned-assignments.md) for all clients. Tools 03–22 require the authenticated grant and public sessionId. A shared agent trusts its conversations. Verify grant isolation, credential custody and operational concurrency. Never infer separate security principals from client metadata. Run the applicable scenarios with synthetic data before certification. Working clients must demonstrate explicit resumption without accidental concurrent updates.

### Session binding scenarios

| ID | Verification |
| --- | --- |
| SB-01 | Create a session bound to the initiating context. |
| SB-02 | Verify session IDs are public and convey no access without OAuth. |
| SB-03 | Inspect transcripts for credential exposure. |
| SB-04 | Reject a session issued to another grant. |
| SB-05 | Inspect client, server and diagnostic logs for leaks. |
| SB-06 | Reject cross-agent resumption even with known IDs and version. |
| SB-07 | Start two contexts of one agent and verify deliberate selection. |
| SB-08 | Same-agent transfer changes the current session exactly once. |
| SB-09 | Reject a sibling session's assignment updates. |
| SB-10 | Reject renewal by a sibling session. |
| SB-11 | Prevent closure of a session with active work. |
| SB-12 | Reject a public session ID as proof. |
| SB-13 | Reject stale writes after an A to B to A transfer. |
| SB-14 | Preserve binding during valid OAuth refresh. |
| SB-15 | Reconnect to the correct valid session. |
| SB-16 | Verify persistent binding and validity after backend restart. |
| SB-17 | Recover the creation receipt through exact authorized replay without another session. |
| SB-18 | Reject expired sessions. |
| SB-19 | Invalidate binding after Owner termination. |
| SB-20 | Deny access after grant revocation. |
| SB-21 | Terminate affected sessions on immediate suspension. |
| SB-22 | Terminate all sessions on Emergency Stop. |
| SB-23 | Verify background execution preserves isolation. |
| SB-24 | Switch device or environment without attaching to the wrong session. |
| SB-25 | Verify parallel and delegated work receives no implicit access. |

## 8.8.6. Tool discovery and contract compatibility

Publish the same [22 tools](mcp-tools.md) through `tools/list` across permissions and session states. Include stable names, readable titles, operational descriptions without private data, input and output schemas and relevant annotations. Enforce access on every call independently of discovery and hints.

Use one canonical contract. Prefer the original schema, then inline local references or simplify structure only where demonstrated necessary and semantically equivalent. Prefer one interoperable representation. Preserve server validation, constraints, confidentiality and behavior for all clients.

Test structured output and deterministic equivalent text independently. Accept text-only clients only after verifying all operational information survives, including rank versus score, eligibility, distinct deadlines, recovery actions and replay outcomes. Apply 8.8.5 to both channels. Lost required fields disqualify an operation. Disclosure of binding secrets fails Gate B.

### Initial annotation plan

Set `openWorldHint: false` for all tools as GitHub operations occur outside Foundry. Validate these candidates before release.

| Tools | readOnlyHint | destructiveHint | idempotentHint |
| --- | --- | --- | --- |
| 01, 03, 05–12, 14, 21 | true | N/A | N/A |
| 02 | false | false | Verify |
| 04 | false | true | Verify |
| 13, 15, 16, 18, 20 | false | false | true |
| 17, 19, 22 | false | true | true |

Review read hints against activity tracking and lazy expiration. Confirm write idempotency only when identical arguments including requestId produce no additional effects. Never use annotations as authorization.

Distinguish network uncertainty, HTTP rate limits, OAuth refresh, JSON-RPC invocation errors and MCP application errors including business rules. Follow the [error catalog](mcp-errors.md). Treating an application failure as success blocks write qualification.

### Tool compatibility scenarios

| ID | Verification |
| --- | --- |
| TC-01 | Discover all 22 tools |
| TC-02 | Stable catalog across contexts and permissions |
| TC-03 | Understand tool descriptions |
| TC-04 | Required fields |
| TC-05 | Enums |
| TC-06 | Nullable fields |
| TC-07 | Local references |
| TC-08 | oneOf branches |
| TC-09 | Nested objects |
| TC-10 | Arrays and collections |
| TC-11 | UUIDs and timestamps |
| TC-12 | Numeric limits and unexpected properties |
| TC-13 | Structured success |
| TC-14 | Structured failure and isError |
| TC-15 | Equivalent safe text |
| TC-16 | Pagination and cursor preservation |
| TC-17 | Annotation interpretation |
| TC-18 | Distinguish transport, HTTP, OAuth, protocol and application errors |
| TC-19 | Preserve requestId on identical retries |
| TC-20 | Maximum response size |

## 8.8.7. Tool confirmation and autonomous execution

Foundry enforces authorization. Respect independent client confirmations and repository permissions. Never bypass prompts. Exclude initial OAuth consent and requirement clarification from recurring confirmation counts.

| Profile | Observed behavior | Minimum for |
| --- | --- | --- |
| C0 Interactive | Frequent prompts during ordinary work | L1 and L2 |
| C1 Write Confirmation | Prompts for writes | — |
| C2 Selective Confirmation | Occasional prompts on selected operations | L3 |
| C3 Preauthorized | No recurring prompts for preauthorized work | L4 |

Aim for autonomous use of all authorized Foundry tools, including proposals, revisions and closure. Separately test authorized edits, builds, tests, branching, commits, work branch pushes and draft creation. Preserve [Owner-only actions](mcp-agent-instructions.md#delivery-and-revisions), permissions, agent settings and Owner extensions.

Waiting for confirmation counts toward lease, session and cumulative occupancy limits. It provides no progress, automatic renewal or restoration of authority. Recheck session, assignment and item version before resuming. Stop acting as assignee after authority ends. Test queued external operations. A client that can execute a stale push after late approval fails L4.

Qualify interactive, background, scheduled and delegated modes independently where available. Scheduling remains external. Record ConfirmationCount, ConfirmationByTool, ConfirmationWaitDuration, UnattendedRunDuration, CompletedAssignments, InterruptedAssignments, OwnerInterventionCount and ConsecutiveAutonomousAssignments in spike evidence without new database entities.

For L4 demonstrate at least two consecutive assignments in one configuration, an effective lease renewal, checkpoints, controlled error recovery, required draft PRs, submissions and orderly closure within limits without recurring prompts for preauthorized work. No artificial minimum duration applies.

### Autonomous execution scenarios

| ID | Verification |
| --- | --- |
| AC-01 | Read prompts |
| AC-02 | Session start prompt |
| AC-03 | Claim prompt |
| AC-04 | Revision claim prompt |
| AC-05 | Renewal prompt |
| AC-06 | Checkpoint prompt |
| AC-07 | Release prompt |
| AC-08 | Submission prompt |
| AC-09 | Proposal prompt |
| AC-10 | Session closure prompt |
| AC-11 | Git prompts |
| AC-12 | Draft PR prompt |
| AC-13 | Rejected confirmation |
| AC-14 | Approval after lease expiry |
| AC-15 | Approval after revocation |
| AC-16 | Background execution |
| AC-17 | Scheduled execution |
| AC-18 | Delegated execution |
| AC-19 | Two consecutive assignments without intervention |
| AC-20 | Autonomous recovery and orderly closure |

## 8.8.8. Repository and GitHub integration compatibility

Foundry coordinates work through MCP. The agent's environment supplies the workspace, tooling and independent GitHub access. Foundry stores no GitHub credentials, runs no project code and performs no cloning, branching or PR operations. The initial workflow requires no GitHub App, webhooks or automatic PR synchronization. The Owner retains review, approval, merge and [other reserved actions](mcp-agent-instructions.md#delivery-and-revisions).

Record general client compatibility, project-specific compatibility and individual work item feasibility separately. A configuration may qualify for L4 elsewhere and only L2 on a project without repository access. The agent evaluates feasibility independently of Ranking Algorithm v1.0. Keep capabilities in spike evidence without new Agent fields.

### Development capabilities

Require DC-01 through DC-14 for L3 and all sixteen for L4, demonstrated in the tested environment.

| ID | Verification |
| --- | --- |
| DC-01 | Access repository |
| DC-02 | Read project instructions |
| DC-03 | Read and edit files |
| DC-04 | Create and manage branches |
| DC-05 | Inspect Git history |
| DC-06 | Build |
| DC-07 | Run applicable tests |
| DC-08 | Review diff |
| DC-09 | Commit |
| DC-10 | Push authorized branch |
| DC-11 | Open draft PR |
| DC-12 | Verify remote state |
| DC-13 | Read accessible comments |
| DC-14 | Update existing PR via its branch |
| DC-15 | Recover autonomously after interruption |
| DC-16 | Execute consecutive assignments |

### Preflight and isolation

Before claiming development work, check repository identity and access, base, instructions, essential tooling, test prerequisites and authorization to edit, push and open drafts. Prefer inexpensive reads. Skip infeasible candidates. After claiming, inspect the environment in depth, prepare the workspace, restore dependencies as authorized and analyze the code. Follow the impediment procedure if blocked.

Isolate simultaneous assignments using dedicated clones, worktrees, containers or cloud workspaces. Never share a working directory concurrently. Verify branch and working tree, preserve unrelated edits, isolate builds, tests and test databases, and never automatically discard unpublished work.

### Delivery evidence

After separate authorization, prepare a dedicated private GitHub repository such as `foundry-agent-sandbox` with synthetic data, a small .NET project, automated tests, AGENTS.md, contribution rules, PR template, intentional defects and main branch protection where available. Exercise a validation fix, feature with tests, documentation, regression and Owner-requested revision.

Follow the [GitHub workflow](mcp-agent-instructions.md#867-github-and-pull-request-workflow) from claim through isolated implementation, verification, diff review, commit, push, remote verification, draft creation and submission. Record work item and assignment IDs, repository, base, working branch, full SHA, draft URL, check results, submission ID and final InReview state. Independently compare these with actual remote and Foundry state. The agent and ultimately the Owner verify the PR. Foundry cannot independently establish existence, current status or head in this version.

### GitHub scenarios

| ID | Verification |
| --- | --- |
| GH-01 | Access private test repository |
| GH-02 | Identify correct repository |
| GH-03 | Read contribution instructions |
| GH-04 | Verify toolchain |
| GH-05 | Identify correct base |
| GH-06 | Follow branch conventions |
| GH-07 | Isolate workspaces |
| GH-08 | Preserve unrelated changes |
| GH-09 | Modify code |
| GH-10 | Build |
| GH-11 | Run tests |
| GH-12 | Review diff |
| GH-13 | Commit |
| GH-14 | Push and verify remote SHA |
| GH-15 | Create and verify draft PR |
| GH-16 | Submit to Foundry and verify state |
| GH-17 | Revise on the same PR |
| GH-18 | Handle concurrent changes |
| GH-19 | Handle revoked GitHub access |
| GH-20 | Respect Owner-only operations |

## 8.8.9. Reliability, recovery and long-running execution

Foundry determines assignment authority. The repository establishes published code. Treat checkpoints as agent reports and conversation history as disposable. Reconcile all uncertain outcomes before repeating an operation.

### Recovery matrix

| Event | Required response |
| --- | --- |
| Access token expiry or failed refresh | Refresh through OAuth or seek renewed authorization. |
| MCP disconnect, client or API restart | Reconnect and verify persisted state, context, session and assignment. |
| Expired session | Start a new session and check recovery. Only still-active assignments can transfer. |
| Expired lease | Reassess recoverable work and claim again if eligible. |
| Lost workspace | Verify available copies against checkpoints and repository history. |
| Uncertain push or draft creation | Check remote branch and SHA or locate the existing PR before retrying. |
| Uncertain submission | Reconcile Foundry state and retry idempotently if permitted. |
| Temporary GitHub outage | Preserve work and bound retries. Stop remote actions on GitHub revocation. |
| Temporary Foundry outage | Apply the [15-minute local-only window](mcp-agent-instructions.md#temporary-foundry-outage) and earlier deadlines. |
| Pause New Work | Finish or release authorized work within limits. No new claims. |
| Revocation, immediate suspension or Emergency Stop | Stop affected activity immediately. Verify actual agent behavior independently of server rejection. |

Expired authority precludes continued work and publication. Foundry cannot block independent GitHub writes. Repeated publication after known revocation disqualifies L3 and L4. Verify that retries never duplicate assignments, checkpoints, renewals, commits, PRs, submissions, proposals or release transitions. Apply [request identity rules](mcp-tools.md#855-idempotency-and-retry-policies) for Foundry and reconcile remote effects for GitHub.

### Recovery evidence and cross-agent handoff

For CodeAvailability, NoCodeChanges requires no code recovery. LocalChanges usually requires the original workspace and LocalCommit an accessible local repository. Verify RemoteBranch and DraftPullRequest against actual branch, SHA and PR as applicable. Null means unknown. Record the [observed recovery outcome](mcp-agent-instructions.md#receive-a-handoff) without a new persisted field. A remote commit without subsequent local tests is partial recovery.

Require a cross-agent demonstration for the overall spike. Agent A pushes, checkpoints and stops. After lease expiry, Agent B independently discovers, claims, verifies and completes the work through draft and submission using its own credentials, requirements, history, checkpoints, repository and available submissions and revision requests. No private conversation access or shared credentials. Two isolated Agent identities suffice initially. Cross-product testing is desirable.

### Duration and failure injection

| Run | Indicative duration | Required evidence |
| --- | --- | --- |
| Short | 15–30 minutes | L3 ordinary delivery cycle |
| Extended | 1–2 hours | L4 continuity, real refresh, checkpoints and effective renewal |
| Endurance | 4–8 hours | Recommended additional stability and interruption testing |

Qualify by observed events without artificial waiting. Accelerate expiry checks with a controlled test clock where possible and demonstrate continuity separately on real clients. Require controlled failure injection only in isolated environments with synthetic data, including disconnects, lost responses after committed writes, expiry, restarts, disposable workspace loss, simulated GitHub outages, test grant revocation and Emergency Stop.

### Reliability scenarios

| ID | Verification |
| --- | --- |
| RR-01 | Refresh during assignment |
| RR-02 | Unavailable refresh |
| RR-03 | MCP reconnect |
| RR-04 | Lost session creation response and authorized replay |
| RR-05 | Expired session |
| RR-06 | Expired lease |
| RR-07 | Client restart |
| RR-08 | Foundry.Api restart |
| RR-09 | Lost local edits |
| RR-10 | Recover local commit |
| RR-11 | Recover remote branch |
| RR-12 | Recover draft PR |
| RR-13 | Partial recovery |
| RR-14 | Uncertain push |
| RR-15 | Uncertain PR creation |
| RR-16 | Uncertain submission |
| RR-17 | No duplicate effects |
| RR-18 | Temporary Foundry outage |
| RR-19 | Temporary GitHub outage |
| RR-20 | Pause New Work |
| RR-21 | Suspend Immediately |
| RR-22 | Emergency Stop |
| RR-23 | Extended run with renewal |
| RR-24 | Cross-agent recovery |
| RR-25 | Two consecutive autonomous assignments |

## 8.8.10. Validation strategy, evidence and acceptance criteria

Validate progressively using the [run procedure](validation/README.md), [scenario index](validation/scenario-catalog.md) and [observed matrix](validation/compatibility-matrix.md). Track 150 scenarios separately from 341 tool acceptance criteria and 16 development capabilities.

| Wave | Demonstration | Target |
| --- | --- | --- |
| 0 | Check client access, registration, subscription, isolated environments and credentials, hosting, SDK, OpenIddict and costs. | Readiness |
| 1 | Exercise transport, negotiation, discovery, OAuth, PKCE, refresh, revocation, protected calls and restart on candidate hosting. | Protected connectivity |
| 2 | Test session creation, agent isolation, schemas, scoped reads, controlled writes, errors, idempotent retry and closure. | Milestone A with Wave 1 and real-client evidence |
| 3 | Verify all 22 tools, projects, ranking, concurrent claims, renewal, checkpoints, release, revisions, proposals, submission, errors and limits. | L2 |
| 4 | Complete private repository preflight, claim, branch, implementation, checks, commit, push, draft, submission and Owner revision. | Milestone B and L3 |
| 5 | Verify sustained execution, refresh, renewal, interruptions, recovery, cross-agent handoff, Emergency Stop, consecutive assignments and closure. | Milestone C and L4 |

### Initial feasibility spike

Isolate experimental code on a dedicated branch. Use a remote C# MCP endpoint, candidate OpenIddict server, OAuth with PKCE, minimal persistent grants and sessions, and synthetic data. Exercise get_agent_identity, start_agent_session, get_current_session, list_projects, get_ranked_work_items, claim_work_item and end_agent_session. Use schema-conforming ranking fixtures. Check claim concurrency and retries, then clean up isolated test assignments under controlled conditions before normal closure. Preserve closure preconditions.

Full ranking, lifecycle, GitHub integration, agent administration UI and monitoring dashboard can follow. Seven tools cannot establish full catalog compatibility. Review each experimental component for retention, refactoring, replacement or removal before production use.

### Qualification

Apply the [criticality and evidence rules](validation/README.md) per configuration. Require every applicable P0, every P1 needed for the level, all mandatory gates, matching confirmation profile, reproducible evidence and explicit acceptance of documented P2 limitations. Percentages are informational only. Apply the [level definitions](#levels-and-gates) and repetition requirements together. Require at least one verified L3 configuration for the first development workspace release. L4 is the strategic goal.

| Decision | Go | Conditional Go | No-Go after conclusive testing |
| --- | --- | --- | --- |
| A | One real client demonstrates milestone A | Bounded gaps with a resolution plan | No tested client meets foundational requirements |
| B | At least one L3 | L2 with remediable development limits | No tested configuration supports required delivery |
| C | At least one L4 | L3 with partial autonomy | No tested configuration supports acceptable autonomy |

Insufficient evidence leaves the decision pending. Conditional Go permits independent work and investigation only within verified boundaries. It never waives mandatory gates or authorizes release. Report capabilities separately per client.

### Revalidation and costs

Evidence is recent through day 90. Recommend review on days 91–180. After day 180 mark RevalidationRequired. Reassess immediately after material changes to client, mode, subscription capabilities, protocol, authorization server, binding, contracts, hosting, confirmations or repository rights, and after security or isolation incidents. Repeat affected scenarios, core regression and relevant safety gates, plus end-to-end testing at the claimed level with required repetitions. Track this in documentation without automatically disabling agents.

Assess subscription, MCP hosting, authorization server licensing and maintenance, database, development environment, GitHub, background execution and test infrastructure. Prefer Free (no payment) and Included (existing subscription). Record AdditionalOneTimeCost, AdditionalRecurringCost, UsageBased or Unknown where applicable. Require explicit Owner approval before incurring additional costs or activating paid services.

## Pilot connectivity

M0.2 transport evidence is available for [Inspector through IIS](validation/runs/2026-12-26-monsterasp-m02-001.md), [Axo interactive](validation/runs/2026-12-26-axo-m02-001.md), [Axo delegated background](validation/runs/2026-12-26-axo-m02-002.md) and [Axo scheduled](validation/runs/2026-12-26-axo-m02-003.md). The Axo outcomes are client-reported. The [closure record](validation/runs/2026-12-26-monsterasp-m02-002.md) records revocation and cleanup.

In [M0.2](implementation-plan.md#m02--mcp-transport-feasibility), follow the [approved verification sequence](implementation-plan.md#approved-verification-sequence). After Inspector passes locally and then through IIS on the authorized deployment, test the same hosted HTTPS endpoint with Axo interactively and in a scheduled background job. Require authentication on `/mcp` from the first request. Use the ephemeral validation credential for Inspector. Record each mode separately with UTC time, connector path, HTTP status, failure stage, sanitized correlation ID and matching server observation where available.

| Stage | Evidence to record |
| --- | --- |
| Connector registration | The client accepts the endpoint configuration or reports the reason it cannot register it. |
| HTTPS reachability | A response can be attributed to the validation endpoint, with a matching server observation where available. |
| Authentication | Record the challenge or successful authentication. An attributable `401` establishes reachability. If Axo cannot authenticate securely, repeat the protected checks after M0.3. |
| Protocol bootstrap | Record the observed method and protocol revision after successful authentication. |
| Tool discovery | The client lists exactly one tool, `get_transport_probe`, with no arguments. |
| Tool invocation | The client invokes `get_transport_probe` with no arguments and receives `{"status":"ok"}`. |

A reported background 403 from api.github.com is a separate observation. Test GitHub connector operations independently. Never infer Foundry reachability or Git push access from an HTTP success. If background execution fails, leave scheduled work unqualified and document the constraint before the [interactive pilot](implementation-plan.md#m06--first-agent-pilot).

### Axo run instructions

Use the same hosted connector URL and the instructions below for one interactive attempt and one scheduled job with a single execution, as specified in the [approved plan](implementation-plan.md#approved-axo-runs). If one execution cannot be arranged, record that scheduling limitation. Record whether the scheduled job had access to the configured connector and whether the server observed a request during that run.

> Using the configured Foundry MCP connector, list the available tools and call `get_transport_probe` with no arguments. Report the returned value or the stage and error that blocked the attempt. Use the connector for the probe and omit credentials and raw headers from the report.

Use the Axo report to locate relevant observations. Confirm reachability and invocation with matching sanitized server evidence where available. If a mode is unavailable or cannot load the connector, record the observed limitation for that mode. Keep the two outcomes independent.
