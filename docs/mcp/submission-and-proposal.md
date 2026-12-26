# 8.5.7.6. Submission and proposal

Approved design · Implementation pending

Require OAuth, an enabled Contributor, foundry.read and the bound a live session ID. Resolve identity from the connection. Apply lazy expiration before refreshing activity. Successful writes refresh session activity. Emergency Stop blocks access. Never log credentials or embed them in work descriptions. Examples use synthetic placeholders.

Validate current authorization, visibility and session binding before replay. Follow the [write policy](../mcp-tools.md#855-idempotency-and-retry-policies). Commit effects, history and the successful request record atomically. Retry an uncertain operation with the same UUID v4 and normalized input. Preserve original IDs, historical result and operation time on replay, set replayed true and refresh serverTime and any live state. Never apply the effect twice.

Apply the [authorization sequence](../mcp-tools.md#authorization-sequence). Use [catalog errors](../mcp-errors.md) according to visibility. INVALID_INPUT covers invalid arguments. SESSION_REQUIRED covers a missing session ID reaching the application. SESSION_INVALID covers unknown or foreign session IDs. SESSION_EXPIRED and SESSION_ENDED require a recognized context on this authorization. Shared failures include AGENT_DISABLED and EMERGENCY_STOP_ACTIVE when disclosable, RATE_LIMIT_EXCEEDED, SERVICE_TEMPORARILY_UNAVAILABLE and INTERNAL_ERROR. Use RESOURCE_NOT_FOUND for a missing or hidden direct target. Never reveal hidden identifiers, counts, links, session context, credentials or security history. Use REQUEST_ID_REQUIRED, REQUEST_ID_REUSED and REQUEST_IN_PROGRESS for request identity errors. Missing scope uses the authorization challenge. For a new operation on an existing visible assignment, return ASSIGNMENT_NOT_OWNED for a different session, ASSIGNMENT_EXPIRED, ASSIGNMENT_REVOKED or ASSIGNMENT_RELEASED for the corresponding end, and WORK_ITEM_STATE_CHANGED for other incompatible states. A later assignment never makes an old ID valid.

## 19. submit_work_item

M0.6 only — If selected at the [M0.3 Authentication Compatibility Gate](../decisions/009-mcp-authentication-and-authorization.md#authentication-compatibility-gate), the ADR-009 PAT exception replaces OAuth authentication and identity lookup with the verified PAT grant. All authorization checks still apply.

> Submit an initial draft PR or a correction for owner review. Verify your assignment before publishing through GitHub. Provide the PR URL, delivered commit, summary and verification notes. Success ends your assignment and frees the session.

Require foundry.work for Work or foundry.revise for Revision, derived from the stored assignment. Existing work can be submitted during draining before the effective deadline.

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionId": {"type":"string","format":"uuid"},
    "requestId": {
      "type": "string",
      "format": "uuid",
      "pattern": "^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-4[0-9a-fA-F]{3}-[89abAB][0-9a-fA-F]{3}-[0-9a-fA-F]{12}$"
    },
    "expectedAssignmentVersion": {"type":"integer","minimum":1},
    "assignmentId": {"type":"integer"},
    "expectedRequirementsVersion": {"type":"integer","minimum":1},
    "pullRequestUrl": {"type":"string","maxLength":2048,"format":"uri","pattern":"^https://github[.]com/[^/?#]+/[^/?#]+/pull/[1-9][0-9]*/?$"},
    "commitSha": {"type":"string","pattern":"^(?:[a-fA-F0-9]{40}|[a-fA-F0-9]{64})$"},
    "summary": {"type":"string","maxLength":8000,"pattern":"\\S"},
    "verificationNotes": {"type":"string","maxLength":8000,"pattern":"\\S"}
  },
  "required": ["sessionId","requestId","assignmentId","expectedAssignmentVersion","expectedRequirementsVersion","pullRequestUrl","commitSha","summary","verificationNotes"],
  "additionalProperties": false
}
```

### Output schema

```json
{
  "type": "object",
  "oneOf": [
    {"$ref":"#/$defs/Success"},
    {"$ref":"#/$defs/ApplicationError","not":{"required":["requestId"]}}
  ],
  "$defs": {
    "Success": {
      "not": {"required":["code"]},
      "type": "object",
      "properties": {
        "requestId": {
          "type": "string",
          "format": "uuid",
          "pattern": "^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-4[0-9a-fA-F]{3}-[89abAB][0-9a-fA-F]{3}-[0-9a-fA-F]{12}$"
        },
        "replayed": {"type":"boolean"},
        "assignmentId": {"type":"integer"},
        "workItemId": {"type":"integer"},
        "assignmentType": {"enum":["Work","Revision"]},
        "serverTime": {"type":"string","format":"date-time"},
        "submissionId": {"type":"integer"},
        "submittedAt": {"type":"string","format":"date-time"},
        "resultingStatus": {"const":"InReview"},
        "endReason": {"const":"Submitted"},
        "resolvedRevisionRequestId": {"anyOf":[{"type":"integer"},{"type":"null"}]}
      },
      "required": [
        "requestId",
        "replayed",
        "assignmentId",
        "workItemId",
        "assignmentType",
        "serverTime",
        "submissionId",
        "submittedAt",
        "resultingStatus",
        "endReason",
        "resolvedRevisionRequestId"
      ]
    },
    "ApplicationError": {
      "type": "object",
      "properties": {
        "code": {"type":"string","pattern":"^[A-Z][A-Z0-9_]*$"},
        "message": {"type":"string","minLength":1},
        "category": {
          "enum": [
            "Validation",
            "Authorization",
            "NotFound",
            "Session",
            "Conflict",
            "BusinessRule",
            "Pagination",
            "RateLimit",
            "Internal"
          ]
        },
        "retryable": {"type":"boolean"},
        "recoveryAction": {
          "enum": [
            "CorrectInput",
            "ContactOwner",
            "Stop",
            "StartNewSession",
            "CompleteCurrentAssignment",
            "SelectAnotherWorkItem",
            "RefreshContext",
            "RecoverWork",
            "RestartQuery",
            "WaitAndRetry"
          ]
        },
        "suggestedTools": {"type":"array","items":{"type":"string","minLength":1},"maxItems":3,"uniqueItems":true},
        "retryAfterSeconds": {"type":["integer","null"],"minimum":0},
        "details": {"type":["object","null"]},
        "correlationId": {"type":"string","minLength":1}
      },
      "required": [
        "code",
        "message",
        "category",
        "retryable",
        "recoveryAction",
        "suggestedTools",
        "retryAfterSeconds",
        "details",
        "correlationId"
      ]
    }
  }
}
```

### Example request and result

```json
{
  "sessionId": "19fbd129-dbf0-44d7-a720-f23d87172129",
  "requestId": "a020b101-8bb4-4480-922b-2b9f4b812319",
  "expectedAssignmentVersion": 1,
  "assignmentId": 79,
  "expectedRequirementsVersion": 7,
  "pullRequestUrl": "https://github.com/example/foundry/pull/42",
  "commitSha": "abababababababababababababababababababab",
  "summary": "Preserved the selected type when clearing search.",
  "verificationNotes": "Unit tests passed. Browser checks pending."
}
```

```json
{
  "requestId": "a020b101-8bb4-4480-922b-2b9f4b812319",
  "replayed": false,
  "assignmentId": 79,
  "workItemId": 151,
  "assignmentType": "Revision",
  "serverTime": "2026-12-24T12:15:00Z",
  "submissionId": 82,
  "submittedAt": "2026-12-24T12:15:00Z",
  "resultingStatus": "InReview",
  "endReason": "Submitted",
  "resolvedRevisionRequestId": 41
}
```

### Validation and external effects

Check Tool 14 before publishing. Open or update the draft PR outside Foundry. Prefer the existing PR for a correction. After uncertain GitHub results, reconcile the branch and PR before retrying. Never open another PR solely because a Foundry response was lost.

Require an absolute HTTPS github.com pull request URL with a positive PR number. Parse and compare the owner and repository segments to the configured project repository, normalizing repository case and an optional repository .git suffix. Reject credentials, other hosts, encoded separators, dot segments, queries, fragments and unrelated paths. The schema checks shape only. Require a full hexadecimal commit ID (40 or 64 digits). Trim outer whitespace from summary and verification notes. Require both, including outstanding or skipped checks where relevant. Foundry cannot independently confirm the PR, draft state, commit membership, tests or CI.

### Transaction, recovery and errors

Check the authorized replay record before testing live assignment status. For a new operation revalidate current project and item permissions, session ownership, InProgress state and unexpired assignment at commit. Require expectedAssignmentVersion and apply the [assignment context check](../mcp-tools.md#assignment-context) before a fresh delivery. For both delivery types atomically compare required expectedRequirementsVersion with the current version after replay and authority checks. Reject stale delivery with WORK_ITEM_REQUIREMENTS_CHANGED. Leave the live assignment, lease and pending request intact. Reread Tool 08, reconcile changes and use a new request ID. Include the version in request identity. A revision must still match its unresolved request. Atomically preserve author and submission data, mark the assignment Submitted, end its lease, move the item to InReview, append history and free capacity. In that transaction clear the current assignment and return the live session to Active (idle). Never repeat this transition on replay. Keep aging paused and dependents blocked. Only the owner accepts the result after merge.

Initial delivery returns null resolvedRevisionRequestId. For a correction retain the reviewed submission, set ResubmissionId to the new submission ID and ResolvedAt to submittedAt, and clear the pending flag. Further feedback starts another cycle. Preserve one final delivery per assignment even after registry cleanup. For an authorized equivalent retry return the existing receipt with replayed true. Reject a different delivery on that closed assignment with WORK_ITEM_STATE_CHANGED. The receipt reflects the delivery, not subsequent review activity.

Apply shared errors. Use INVALID_PULL_REQUEST_URL, INVALID_COMMIT_SHA or INVALID_INPUT for invalid delivery data reaching application validation. Use REVISION_NO_LONGER_PENDING for a stale correction. A failed operation must not partially resolve a request or record a delivery.

### Acceptance criteria

1. An initial submission moves work to InReview and frees the slot. For both delivery types reject missing, nonpositive and stale versions, race an edit and verify authorized replay after a later edit.
2. A correction links both submissions and resolves exactly one request.
3. Reject the wrong scope or session.
4. Reject a stale revision request.
5. Reject unrelated repositories and deceptive URL paths.
6. Reject malformed hashes or blank evidence.
7. Allow honest notes about skipped tests.
8. Expiry at commit wins over a stale precheck.
9. An exact retry after closure returns one delivery.
10. A different delivery cannot overwrite it.
11. Concurrent release and submission commit only once.
12. Rollback preserves the pending request and assignment.
13. Allow draining before the deadline.
14. Never merge a PR or mark work Done.

## 20. propose_work_item

> Propose a task or bug for owner review. Search existing work first, including pending, rejected and cancelled items. Explain the need and how to verify completion. Suggestions do not set owner ratings or create dependencies.

Require foundry.propose in addition to read. A valid session may be idle or working on another item. No assignment, lease or source work item is required.

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionId": {"type":"string","format":"uuid"},
    "requestId": {
      "type": "string",
      "format": "uuid",
      "pattern": "^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-4[0-9a-fA-F]{3}-[89abAB][0-9a-fA-F]{3}-[0-9a-fA-F]{12}$"
    },
    "projectId": {"type":"integer"},
    "type": {"enum":["Task","Bug"]},
    "title": {"type":"string","pattern":"\\S","maxLength":255},
    "description": {"type":"string","maxLength":20000,"pattern":"\\S"},
    "completionCriteria": {"type":"string","maxLength":10000,"pattern":"\\S"},
    "proposalRationale": {"type":"string","maxLength":4000,"pattern":"\\S"},
    "sourceWorkItemId": {"type":"integer"},
    "suggestedPriority": {"enum":["Low","Medium","High"]},
    "suggestedUrgency": {"enum":["Low","Medium","High"]},
    "suggestedDifficulty": {"enum":["Low","Medium","High"]}
  },
  "required": [
    "sessionId",
    "requestId",
    "projectId",
    "type",
    "title",
    "description",
    "completionCriteria",
    "proposalRationale"
  ],
  "additionalProperties": false
}
```

### Output schema

```json
{
  "type": "object",
  "oneOf": [
    {"$ref":"#/$defs/Success"},
    {"$ref":"#/$defs/ApplicationError","not":{"required":["requestId"]}}
  ],
  "$defs": {
    "Success": {
      "not": {"required":["code"]},
      "type": "object",
      "properties": {
        "requestId": {
          "type": "string",
          "format": "uuid",
          "pattern": "^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-4[0-9a-fA-F]{3}-[89abAB][0-9a-fA-F]{3}-[0-9a-fA-F]{12}$"
        },
        "replayed": {"type":"boolean"},
        "workItemId": {"type":"integer"},
        "projectId": {"type":"integer"},
        "createdAt": {"type":"string","format":"date-time"},
        "resultingStatus": {"const":"Proposed"},
        "serverTime": {"type":"string","format":"date-time"}
      },
      "required": ["requestId","replayed","workItemId","projectId","createdAt","resultingStatus","serverTime"]
    },
    "ApplicationError": {
      "type": "object",
      "properties": {
        "code": {"type":"string","pattern":"^[A-Z][A-Z0-9_]*$"},
        "message": {"type":"string","minLength":1},
        "category": {
          "enum": [
            "Validation",
            "Authorization",
            "NotFound",
            "Session",
            "Conflict",
            "BusinessRule",
            "Pagination",
            "RateLimit",
            "Internal"
          ]
        },
        "retryable": {"type":"boolean"},
        "recoveryAction": {
          "enum": [
            "CorrectInput",
            "ContactOwner",
            "Stop",
            "StartNewSession",
            "CompleteCurrentAssignment",
            "SelectAnotherWorkItem",
            "RefreshContext",
            "RecoverWork",
            "RestartQuery",
            "WaitAndRetry"
          ]
        },
        "suggestedTools": {"type":"array","items":{"type":"string","minLength":1},"maxItems":3,"uniqueItems":true},
        "retryAfterSeconds": {"type":["integer","null"],"minimum":0},
        "details": {"type":["object","null"]},
        "correlationId": {"type":"string","minLength":1}
      },
      "required": [
        "code",
        "message",
        "category",
        "retryable",
        "recoveryAction",
        "suggestedTools",
        "retryAfterSeconds",
        "details",
        "correlationId"
      ]
    }
  }
}
```

### Example request and result

```json
{
  "sessionId": "19fbd129-dbf0-44d7-a720-f23d87172129",
  "requestId": "a020b101-8bb4-4480-922b-2b9f4b812320",
  "projectId": 3,
  "type": "Task",
  "title": "Cover session redirects in the browser suite",
  "description": "Add a regression test for redirecting after sign-in.",
  "completionCriteria": "The test verifies the original internal route after session expiry.",
  "proposalRationale": "The redirect fix currently has only unit coverage.",
  "sourceWorkItemId": 142,
  "suggestedPriority": "Medium"
}
```

```json
{
  "requestId": "a020b101-8bb4-4480-922b-2b9f4b812320",
  "replayed": false,
  "workItemId": 170,
  "projectId": 3,
  "createdAt": "2026-12-24T12:15:00Z",
  "resultingStatus": "Proposed",
  "serverTime": "2026-12-24T12:15:00Z"
}
```

### Validation and behavior

Require an accessible active agent-enabled project. No repository is necessary for planning. Trim required text and reject blanks. Apply the existing 255-character title limit. Omit unused optional inputs. Resolve a supplied source using current visibility. It may reference a visible item in another project as context only. Never infer a dependency or reveal that link to a caller lacking access to either side.

Preserve the complete original proposal, rationale, suggestions, source, timestamp and authenticated session attribution. Atomically create the Proposed item and its creation history. Suggestions never substitute for owner ratings. Do not enable agent work, claim a slot, change an existing assignment or lease, start aging or enter ranking. Agents cannot edit the proposal. The owner can approve, reject or reconsider it under the same item ID.

### Replay and errors

After authorized durable replay checks, enforce [proposal quotas](../agent-workspace.md#877-work-item-proposal-limits) atomically for new creations. Check pending capacity before frequency. Apply [proposal errors](../mcp-errors.md#proposal-limits) without disclosing budget usage. Existing assignments and other authorized activity remain unaffected.

Use requestId as the durable creation request ID. Retain the identity and normalized request comparison with the proposal beyond the seven-day registry. Recheck access and disclose no foreign receipt. A permitted retry returns the original creation result even after owner review. If the originating session has ended, do not replay its receipt into a different session. Reconcile through visible work item search before deciding whether a new proposal is needed. Query the item for current status. Identical titles with distinct IDs are allowed. The owner evaluates semantic duplicates.

Apply shared caller, request and visibility errors. Assignment errors do not apply. Reject new proposals during draining with MAINTENANCE_MODE_ACTIVE. Use INVALID_ENUM_VALUE for unknown types or suggestions and INVALID_INPUT for missing or invalid content. No caller-supplied status, actual rating, dependency or attribution is accepted.

### Acceptance criteria

1. An idle authorized session may propose without a repository.
2. A busy session keeps its assignment and deadline.
3. Require propose scope.
4. Reject archived, disabled or hidden targets without leakage.
5. Visible source links create no dependency.
6. An invisible source is indistinguishable from a missing one.
7. Reject blank rationale and overlong titles.
8. Accept both Task and Bug and optional suggestions.
9. Reject direct owner rating and status fields.
10. Keep proposals outside eligibility and ranking.
11. Concurrent retries create one item and transition.
12. Durable replay after approval returns the original receipt.
13. Changed payload under the same ID conflicts.
14. Duplicate titles alone never block a new proposal.
15. Maintenance blocks creation.
16. Share rolling quotas across grants and projects. Test exact one-hour and 24-hour boundaries, reduced limits and the longer required wait.
17. Race two agents for the final project or workspace slot. Commit one proposal, one creation event and one receipt.
18. At capacity replay a permitted success before checking quotas. Reject changed input. Failed writes leave all proposal counts unchanged.
19. Exclude owner proposals. Approval and rejection free pending capacity without refunding creation quota. Reconsideration can exceed a limit.
20. Archive and restore a project without resetting time windows. Preserve pending usage from disabled and archived agents in active projects.
21. Hide global counts and sibling details. Refusals preserve active work and unrelated operations.
