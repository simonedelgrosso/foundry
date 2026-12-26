# 8.5.7.5. Assignment management

Approved design · Implementation pending

All six tools require a live authorization, enabled Contributor, foundry.read and a grant-bound session ID. Examples use synthetic placeholders. Verify visibility and apply chronological lazy expiration before refreshing activity. Emergency Stop overrides all operations. Capture a single UTC reference per operation. Preserve full precision for claim-time ranking and eligibility events. Derive whole-second operational timestamps from that same reference.

### Shared lease and disclosure rules

For an active agent assignment, follow [Tool 03](identity-and-session.md#03-get_current_session). Apply the [assignment lifetime rules](../agent-workspace.md#874-assignment-duration-and-renewal-limits) and Tool 03 field semantics, including the capped lease and renewal window. Return current countdowns and the earliest effective limit with the approved tie precedence. Do not refresh another session or expose its deadlines. Return lease details only to the owning session while active. Other readers can see public assignment status and nominal deadline. Owner work has no lease.

Apply the [authorization sequence](../mcp-tools.md#authorization-sequence). Use [catalog errors](../mcp-errors.md) according to visibility. INVALID_INPUT covers invalid arguments. SESSION_REQUIRED covers a missing session ID reaching the application. SESSION_INVALID covers unknown or foreign session IDs. SESSION_EXPIRED and SESSION_ENDED require a recognized context on this authorization. Shared failures include AGENT_DISABLED and EMERGENCY_STOP_ACTIVE when disclosable, RATE_LIMIT_EXCEEDED, SERVICE_TEMPORARILY_UNAVAILABLE and INTERNAL_ERROR. Use RESOURCE_NOT_FOUND for a missing or hidden direct target. Never reveal hidden identifiers, counts, links, session context, credentials or security history.

### Optional selection rationale for Tools 13 and 18

Both claims accept selectionRationale. Omit it when unnecessary. If supplied, use 1–1,000 characters with at least one non-whitespace character. Reject explicit null, blank or oversized input with INVALID_INPUT when validation reaches the application. Trim outer whitespace after length validation. Store null for omission. Keep the normalized value in the idempotency comparison. Changing it under the same request ID yields REQUEST_ID_REUSED. A fresh request ID confirming an existing assignment cannot edit the original rationale.

Record the rationale and applicable [claim-time history](../agent-workspace.md#864-work-selection-and-assignment-history) atomically with a new assignment. The owner can inspect these fields in history. Do not echo them in the MCP receipt. They never influence selection or eligibility.

Apply the [claim controls](../agent-workspace.md#875-work-item-hoarding-and-claim-abuse) to fresh acquisitions in Tools 13 and 18 after authorized replay and existing same-session recognition. Check both rolling quotas, cycle cooldown and remaining occupancy atomically with the claim. Use the [claim errors](../mcp-errors.md#claim-controls). Limit the initial lifetime to remaining occupancy and the lease to the earlier of that deadline and four hours from claim. Recheck even for prior snapshot candidates.

Tools 13–18 return requirementsChangedSinceClaim by comparing the current authorized requirements version with the stored acquisition version, including on replay. A change prompts a fresh Tool 08 read before delivery. Checkpoint and renewal remain available under normal authority and deadline rules.

Tools 13 and 18 return the version observed on acquisition or confirmation. Tool 14 returns the current or final assignmentVersion for the same agent and null for other agents or Owner work. From a new session locate the visible active assignment through Tools 07 and 08, then read Tool 14 before [explicit resume](resume-assignment.md#22-resume_assignment). Reuse the observed version while the context remains valid. No read is required before every write. After a conflict or uncertain replay, read Tool 14 once if authorized. Stop on lost authority or unresolved context instead of repeatedly refreshing. An error is not a version source. A claim never transfers an existing assignment. Use the [version checks](../mcp-tools.md#assignment-context) for all assignment writes.

## 13. claim_work_item

M0.6 only — If selected at the [M0.3 Authentication Compatibility Gate](../decisions/009-mcp-authentication-and-authorization.md#authentication-compatibility-gate), the ADR-009 PAT exception replaces OAuth authentication and identity lookup with the verified PAT grant. All authorization checks still apply.

> Claim one eligible ordinary work item for this session. Wait for confirmation before starting work. A successful claim starts a lease of up to four hours. Reuse the same request ID on retry. Claiming again does not renew the lease.

Require foundry.work in addition to read. A ranking entry, position, snapshot or prior lookup is unnecessary. The only target is workItemId. Use the separate revision operation for owner change requests.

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
    "workItemId": {"type":"integer"},
    "expectedRequirementsVersion": {"type":"integer","minimum":1},
    "selectionRationale": {"type":"string","minLength":1,"maxLength":1000,"pattern":"\\S"}
  },
  "required": ["sessionId","requestId","workItemId"],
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
        "assignmentVersion": {"type":"integer","minimum":1},
        "requirementsChangedSinceClaim": {"type":"boolean"},
        "assignmentId": {"type":"integer"},
        "assignmentType": {"const":"Work"},
        "workItemId": {"type":"integer"},
        "claimedAt": {"type":"string","format":"date-time"},
        "initialExpiresAt": {"type":"string","format":"date-time"},
        "assignmentStatus": {"enum":["Active","Ended"]},
        "endedAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
        "endReason": {"anyOf":[{"type":"string"},{"type":"null"}]},
        "canAct": {"type":"boolean"},
        "lease": {
          "anyOf": [
            {
              "type": "object",
              "properties": {
                "lastRenewedAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "expiresAt": {"type":"string","format":"date-time"},
                "remainingSeconds": {"type":"integer","minimum":0},
                "effectiveExpiresAt": {"type":"string","format":"date-time"},
                "effectiveRemainingSeconds": {"type":"integer","minimum":0},
                "expirationConstraint": {"enum":["Lease","Session","Authorization","Maintenance","AssignmentLifetime"]},
                "recommendedRenewalAt": {"type":"string","format":"date-time"},
                "absoluteExpiresAt": {"type":"string","format":"date-time"},
                "absoluteRemainingSeconds": {"type":"integer","minimum":0},
                "renewalAvailableAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "canRenew": {"type":"boolean"},
                "renewalRecommended": {"type":"boolean"}
              },
              "required": [
                "lastRenewedAt",
                "expiresAt",
                "remainingSeconds",
                "effectiveExpiresAt",
                "effectiveRemainingSeconds",
                "expirationConstraint",
                "recommendedRenewalAt",
                "absoluteExpiresAt",
                "absoluteRemainingSeconds",
                "renewalAvailableAt",
                "canRenew",
                "renewalRecommended"
              ]
            },
            {"type":"null"}
          ]
        },
        "serverTime": {"type":"string","format":"date-time"},
        "requirementsVersion": {"type":"integer","minimum":1}
      },
      "required": [
        "requestId",
        "replayed",
        "assignmentVersion",
        "requirementsChangedSinceClaim",
        "assignmentId",
        "assignmentType",
        "workItemId",
        "claimedAt",
        "initialExpiresAt",
        "assignmentStatus",
        "endedAt",
        "endReason",
        "canAct",
        "lease",
        "serverTime",
        "requirementsVersion"
      ],
      "allOf": [
        {
          "if": {"properties":{"assignmentStatus":{"const":"Ended"}}},
          "then": {"properties":{"canAct":{"const":false},"lease":{"const":null}}}
        }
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
  "requestId": "886ea854-291a-43a8-88d3-a909954a2445",
  "workItemId": 142,
  "expectedRequirementsVersion": 7,
  "selectionRationale": "The backend test environment is available and this fix unblocks a dependent task."
}
```

```json
{
  "requestId": "886ea854-291a-43a8-88d3-a909954a2445",
  "assignmentVersion": 1,
  "requirementsChangedSinceClaim": false,
  "replayed": false,
  "assignmentId": 58,
  "assignmentType": "Work",
  "claimedAt": "2026-12-24T10:30:00Z",
  "workItemId": 142,
  "initialExpiresAt": "2026-12-24T14:30:00Z",
  "assignmentStatus": "Active",
  "endedAt": null,
  "endReason": null,
  "canAct": true,
  "lease": {
    "lastRenewedAt": null,
    "expiresAt": "2026-12-24T14:30:00Z",
    "remainingSeconds": 14400,
    "effectiveExpiresAt": "2026-12-24T14:30:00Z",
    "effectiveRemainingSeconds": 14400,
    "expirationConstraint": "Lease",
    "recommendedRenewalAt": "2026-12-24T11:30:00Z",
    "absoluteExpiresAt": "2026-12-25T10:30:00Z",
    "absoluteRemainingSeconds": 86400,
    "renewalAvailableAt": "2026-12-24T10:45:00Z",
    "canRenew": false,
    "renewalRecommended": false
  },
  "serverTime": "2026-12-24T10:30:00Z",
  "requirementsVersion": 7
}
```

### Requirements check

After reading Tool 08, supply expectedRequirementsVersion. Apply the [atomic version check](../mcp-tools.md#requirements-concurrency) before any new claim. Return WORK_ITEM_REQUIREMENTS_CHANGED on mismatch. The receipt includes requirementsVersion at acquisition, unchanged on replay.

### Transaction and replay

1. Verify current authority, input and session. Check the [write registry](../mcp-tools.md#855-idempotency-and-retry-policies) for this authorization, session and request ID. For an exact successful replay return the original assignment, claim time and initial expiry with replayed true. Recompute current state and authority. If ended return its end metadata, null lease and canAct false even if the same item was reclaimed. Never act on a replay without checking live authority.
2. Block new acquisitions during maintenance. For a fresh ID targeting this session's existing active ordinary claim, return that assignment unchanged with replayed false and register the success for this ID. Never reset a renewal, create history or consume another slot.
3. For a new acquisition atomically verify current [eligibility](../agent-workspace.md#5-agent-eligibility), assignment exclusivity, session capacity, [agent-wide capacity](../agent-workspace.md#873-agent-wide-assignment-capacity), scopes and workspace availability. Serialize against owner changes, competing claims and revocation. A revision assignment cannot satisfy an ordinary claim.
4. Save the new assignment, Open to InProgress transition, history, aging pause, session activity and successful request record together. Initialize the lease with no prior renewal. Remove the candidate from fresh rankings. Preserve existing snapshot semantics. Roll back failed writes without assigning substitute work. Independent expiry processing remains valid.

### Errors and recovery

Apply shared errors above. Missing work scope uses the authorization challenge. Use REQUEST_ID_REQUIRED, REQUEST_ID_REUSED or REQUEST_IN_PROGRESS for request identity conflicts. MAINTENANCE_MODE_ACTIVE blocks new claims. Return SESSION_HAS_ACTIVE_ASSIGNMENT for a busy session seeking another item, AGENT_CAPACITY_REACHED for an otherwise free session when the agent is full, WORK_ITEM_ALREADY_CLAIMED for a competing owner, WORK_ITEM_STATE_CHANGED for an incompatible status, WORK_ITEM_BLOCKED for unfinished prerequisites and WORK_ITEM_NOT_ELIGIBLE for other eligibility failures. Disclose these only after target access checks. Refresh the context or choose again according to the error catalog. Retry uncertain outcomes with identical arguments.

### Acceptance criteria

1. An eligible item outside the first rank succeeds.
2. Require work scope even for a visible item.
3. Hidden and absent targets are indistinguishable.
4. Reject blocked, disabled, incomplete and revision targets.
5. New claims fail while draining.
6. Two sessions racing for one item have one winner.
7. One session racing for two items gains only one assignment.
8. An identical retry adds no history and preserves timestamps.
9. A fresh ID for the same live ordinary claim preserves renewals.
10. A changed target under a reused ID conflicts.
11. After expiry a replay cannot revive the old assignment.
12. A later reclaim gets a new ID.
13. A transaction failure leaves no partial assignment or replay record.
14. The item disappears from fresh rankings and aging pauses.
15. Owner revocation cannot race a stale success into an unauthorized claim.
16. A direct claim stores the same visible rank, score and version as an unfiltered evaluation at claim time.
17. Earlier filtered ranks and stale snapshots cannot override the recorded values.
18. Omitted rationale is null. A valid rationale is immutable, and changing it on the same request ID conflicts.
19. Failed claims and retries never create or overwrite observations. Reclaiming after release records a new observation.
20. Enforce cooldown across sessions and grants. Resolve only the linked voluntary release wait without resetting occupancy.
21. Reject 29m59s of remaining occupancy. At 30 minutes cap both deadlines accordingly. Owner reopening starts a fresh cycle.
22. Count Work, Revision and recovery together across both windows. Enforce the last slot atomically and return the longer required delay. Never charge replays or failed claims.

## 14. get_assignment

> Inspect a specific current or historical assignment. Check canAct immediately before publishing work externally. A read does not renew a lease, transfer ownership or authorize a GitHub operation.

Require valid OAuth access, an enabled Contributor, foundry.read and the session ID bound to the current authorization. Draining permits this operation. Emergency Stop blocks it. Examples use synthetic placeholders. Apply lazy expiration before refreshing session activity. Successful reads refresh activity without renewing a lease or claiming work. No request ID is required. Follow the [read retry policy](../mcp-tools.md#855-idempotency-and-retry-policies). Resolve by assignmentId alone. An old ID always addresses its original assignment.

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionId": {"type":"string","format":"uuid"},
    "assignmentId": {"type":"integer"}
  },
  "required": ["sessionId","assignmentId"],
  "additionalProperties": false
}
```

### Output schema

```json
{
  "type": "object",
  "oneOf": [
    {"$ref":"#/$defs/Success"},
    {"$ref":"#/$defs/ApplicationError","not":{"required":["assignmentId"]}}
  ],
  "$defs": {
    "Success": {
      "not": {"required":["code"]},
      "type": "object",
      "properties": {
        "assignmentVersion": {"type":["integer","null"],"minimum":1},
        "requirementsChangedSinceClaim": {"type":"boolean"},
        "assignmentId": {"type":"integer"},
        "assignmentType": {"enum":["Work","Revision"]},
        "workItemId": {"type":"integer"},
        "projectId": {"type":"integer"},
        "projectName": {"type":"string"},
        "type": {"enum":["Task","Bug"]},
        "title": {"type":"string"},
        "assigneeType": {"enum":["Agent","Owner"]},
        "agent": {
          "anyOf": [
            {
              "type": "object",
              "properties": {"agentId":{"type":"integer"},"name":{"type":"string"}},
              "required": ["agentId","name"]
            },
            {"type":"null"}
          ]
        },
        "claimedAt": {"type":"string","format":"date-time"},
        "assignmentStatus": {"enum":["Active","Ended"]},
        "endedAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
        "endReason": {"anyOf":[{"type":"string"},{"type":"null"}]},
        "isOwningSession": {"type":"boolean"},
        "canAct": {"type":"boolean"},
        "expiresAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
        "remainingSeconds": {"anyOf":[{"type":"integer","minimum":0},{"type":"null"}]},
        "lease": {
          "anyOf": [
            {
              "type": "object",
              "properties": {
                "lastRenewedAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "expiresAt": {"type":"string","format":"date-time"},
                "remainingSeconds": {"type":"integer","minimum":0},
                "effectiveExpiresAt": {"type":"string","format":"date-time"},
                "effectiveRemainingSeconds": {"type":"integer","minimum":0},
                "expirationConstraint": {"enum":["Lease","Session","Authorization","Maintenance","AssignmentLifetime"]},
                "recommendedRenewalAt": {"type":"string","format":"date-time"},
                "absoluteExpiresAt": {"type":"string","format":"date-time"},
                "absoluteRemainingSeconds": {"type":"integer","minimum":0},
                "renewalAvailableAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "canRenew": {"type":"boolean"},
                "renewalRecommended": {"type":"boolean"}
              },
              "required": [
                "lastRenewedAt",
                "expiresAt",
                "remainingSeconds",
                "effectiveExpiresAt",
                "effectiveRemainingSeconds",
                "expirationConstraint",
                "recommendedRenewalAt",
                "absoluteExpiresAt",
                "absoluteRemainingSeconds",
                "renewalAvailableAt",
                "canRenew",
                "renewalRecommended"
              ]
            },
            {"type":"null"}
          ]
        },
        "hasCheckpoint": {"type":"boolean"},
        "lastCheckpointAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
        "revisionRequestId": {"anyOf":[{"type":"integer"},{"type":"null"}]},
        "serverTime": {"type":"string","format":"date-time"},
        "assignmentRelationship": {"enum":["CurrentSession","SameAgentOtherSession","OtherAgent","Owner"]}
      },
      "required": [
        "assignmentVersion",
        "requirementsChangedSinceClaim",
        "assignmentId",
        "assignmentType",
        "workItemId",
        "projectId",
        "projectName",
        "type",
        "title",
        "assigneeType",
        "agent",
        "claimedAt",
        "assignmentStatus",
        "endedAt",
        "endReason",
        "isOwningSession",
        "canAct",
        "expiresAt",
        "remainingSeconds",
        "lease",
        "hasCheckpoint",
        "lastCheckpointAt",
        "revisionRequestId",
        "serverTime",
        "assignmentRelationship"
      ],
      "allOf": [
        {
          "if": {"properties":{"hasCheckpoint":{"const":false}}},
          "then": {"properties":{"lastCheckpointAt":{"const":null}}},
          "else": {"properties":{"lastCheckpointAt":{"type":"string"}}}
        },
        {
          "if": {"properties":{"assignmentRelationship":{"const":"CurrentSession"}}},
          "then": {"properties":{"isOwningSession":{"const":true}}},
          "else": {"properties":{"isOwningSession":{"const":false},"canAct":{"const":false},"lease":{"const":null}}}
        },
        {
          "if": {"properties":{"assigneeType":{"const":"Owner"}}},
          "then": {"properties":{"assignmentRelationship":{"const":"Owner"},"agent":{"const":null}}},
          "else": {"properties":{"assignmentRelationship":{"not":{"const":"Owner"}}}}
        },
        {
          "if": {"properties":{"canAct":{"const":true}}},
          "then": {
            "properties": {"isOwningSession":{"const":true},"lease":{"type":"object"},"assignmentStatus":{"const":"Active"}}
          }
        },
        {
          "if": {"properties":{"assignmentStatus":{"const":"Ended"}}},
          "then": {"properties":{"canAct":{"const":false},"lease":{"const":null}}}
        }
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
{"sessionId":"19fbd129-dbf0-44d7-a720-f23d87172129","assignmentId":58}
```

```json
{
  "assignmentVersion": 1,
  "requirementsChangedSinceClaim": false,
  "assignmentId": 58,
  "assignmentType": "Work",
  "claimedAt": "2026-12-24T10:30:00Z",
  "workItemId": 142,
  "projectId": 3,
  "projectName": "Foundry",
  "type": "Bug",
  "title": "Fix expired session redirect",
  "assigneeType": "Agent",
  "agent": {"agentId":3,"name":"ChatGPT Dot"},
  "assignmentStatus": "Active",
  "endedAt": null,
  "endReason": null,
  "isOwningSession": true,
  "canAct": true,
  "expiresAt": "2026-12-24T14:30:00Z",
  "remainingSeconds": 8100,
  "lease": {
    "lastRenewedAt": null,
    "expiresAt": "2026-12-24T14:30:00Z",
    "remainingSeconds": 8100,
    "effectiveExpiresAt": "2026-12-24T14:30:00Z",
    "effectiveRemainingSeconds": 8100,
    "expirationConstraint": "Lease",
    "recommendedRenewalAt": "2026-12-24T11:30:00Z",
    "absoluteExpiresAt": "2026-12-25T10:30:00Z",
    "absoluteRemainingSeconds": 80100,
    "renewalAvailableAt": "2026-12-24T10:45:00Z",
    "canRenew": true,
    "renewalRecommended": true
  },
  "hasCheckpoint": true,
  "lastCheckpointAt": "2026-12-24T12:00:00Z",
  "revisionRequestId": null,
  "serverTime": "2026-12-24T12:15:00Z",
  "assignmentRelationship": "CurrentSession"
}
```

### Authority and interpretation

Return assignmentRelationship for the visible record, including ended assignments. Owner work maps to Owner. Otherwise compare the stored assignment binding with the caller. An exact session match gives CurrentSession, another session of the same agent gives SameAgentOtherSession, and a different agent gives OtherAgent. Only CurrentSession yields isOwningSession true. No relationship by itself grants authority. Test all four cases, including transfer through Tool 22. Never reveal the other session ID.

- Set isOwningSession from the current or final assignment session. The same agent in another session does not match. Owner work has null agent and false ownership. Use revisionRequestId only for corrections. Checkpoint indicators cover this assignment alone.
- canAct requires ownership, current project and item permissions, the proper scope (foundry.work or foundry.revise), an active InProgress assignment and time strictly before every applicable deadline. During draining existing work may continue until the deadline. Revalidate atomically on every write. No check can reserve future access.
- Expose expiresAt and remainingSeconds for a live agent lease. These nominal values match the nested lease when present. For ended or owner assignments both are null. Return only authorized operational end reasons. Never return another session's ID or private details.
- A visible expired, released, revoked, submitted or otherwise ended record returns success with Ended, endedAt, endReason, canAct false and null lease. A live assignment belonging to someone else also returns success with canAct false. Shared errors apply to invalid callers and inaccessible resources. Reserve assignment mutation errors for writes.

### Acceptance criteria

1. Current ordinary owners with work scope can act.
2. Revision ownership needs revise scope.
3. Sibling sessions of the same agent cannot act.
4. A reader sees visible status without acquiring authority.
5. Owner work has no lease.
6. At expiry materialize the end at the deadline.
7. A new assignment never changes the old ID's result.
8. Revoked, released and submitted records preserve end metadata.
9. Access loss hides the entire record.
10. During draining apply the earlier maintenance deadline.
11. Checkpoint indicators exclude unrelated assignments.
12. Reading never renews or refreshes the owning session of another caller.
13. Recheck rights before a later write.

## Shared write rules for Tools 15–18

Validate current authorization, visibility and session binding before replay. Follow the [write policy](../mcp-tools.md#855-idempotency-and-retry-policies). Commit effects, history and the successful request record atomically. Retry an uncertain operation with the same UUID v4 and normalized input. Preserve original IDs, historical result and operation time on replay, set replayed true and refresh serverTime and any live state. Never apply the effect twice. Apply the shared access, lease and error rules above. Resolve a completed request before checking preconditions for a new effect. Successful writes refresh session activity. Emergency Stop blocks access. Among these four operations only new claims are barred during draining. The registry checks completed requests before maintenance admission.

Tools 15–17 derive the assignment type from storage. Require foundry.work for Work or foundry.revise for Revision. Check current project and item permissions, the owning session, InProgress state and a live lease atomically with the write. At a deadline apply lazy expiration before permitting any new mutation. Use REQUEST_ID_REQUIRED, REQUEST_ID_REUSED and REQUEST_IN_PROGRESS for request identity errors. Missing scope uses the authorization challenge. For a new operation on an existing visible assignment, return ASSIGNMENT_NOT_OWNED for a different session, ASSIGNMENT_EXPIRED, ASSIGNMENT_REVOKED or ASSIGNMENT_RELEASED for the corresponding end, and WORK_ITEM_STATE_CHANGED for other incompatible states. A later assignment never makes an old ID valid.

For Tools 15, 16 and 18, assignmentStatus, canAct and lease reflect the referenced assignment now, including on replay. An ended assignment yields Ended, false and null. Use Tool 14 for a fresh authority check.

## 15. renew_assignment

Approved design · Implementation pending

> Explicitly renew your current assignment for up to four hours from server time within the assignment lifetime. Renew about once an hour. Reuse the same request ID if confirmation is lost. A retry cannot extend the lease again.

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
    "assignmentId": {"type":"integer"}
  },
  "required": ["sessionId","requestId","assignmentId","expectedAssignmentVersion"],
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
        "requirementsChangedSinceClaim": {"type":"boolean"},
        "assignmentId": {"type":"integer"},
        "workItemId": {"type":"integer"},
        "assignmentType": {"enum":["Work","Revision"]},
        "serverTime": {"type":"string","format":"date-time"},
        "renewedAt": {"type":"string","format":"date-time"},
        "renewedUntil": {"type":"string","format":"date-time"},
        "assignmentStatus": {"enum":["Active","Ended"]},
        "canAct": {"type":"boolean"},
        "lease": {
          "anyOf": [
            {
              "type": "object",
              "properties": {
                "lastRenewedAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "expiresAt": {"type":"string","format":"date-time"},
                "remainingSeconds": {"type":"integer","minimum":0},
                "effectiveExpiresAt": {"type":"string","format":"date-time"},
                "effectiveRemainingSeconds": {"type":"integer","minimum":0},
                "expirationConstraint": {"enum":["Lease","Session","Authorization","Maintenance","AssignmentLifetime"]},
                "recommendedRenewalAt": {"type":"string","format":"date-time"},
                "absoluteExpiresAt": {"type":"string","format":"date-time"},
                "absoluteRemainingSeconds": {"type":"integer","minimum":0},
                "renewalAvailableAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "canRenew": {"type":"boolean"},
                "renewalRecommended": {"type":"boolean"}
              },
              "required": [
                "lastRenewedAt",
                "expiresAt",
                "remainingSeconds",
                "effectiveExpiresAt",
                "effectiveRemainingSeconds",
                "expirationConstraint",
                "recommendedRenewalAt",
                "absoluteExpiresAt",
                "absoluteRemainingSeconds",
                "renewalAvailableAt",
                "canRenew",
                "renewalRecommended"
              ]
            },
            {"type":"null"}
          ]
        }
      },
      "required": [
        "requestId",
        "replayed",
        "requirementsChangedSinceClaim",
        "assignmentId",
        "workItemId",
        "assignmentType",
        "serverTime",
        "renewedAt",
        "renewedUntil",
        "assignmentStatus",
        "canAct",
        "lease"
      ],
      "allOf": [
        {
          "if": {"properties":{"assignmentStatus":{"const":"Ended"}}},
          "then": {"properties":{"canAct":{"const":false},"lease":{"const":null}}}
        }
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
  "requestId": "a020b101-8bb4-4480-922b-2b9f4b812315",
  "expectedAssignmentVersion": 1,
  "assignmentId": 58
}
```

```json
{
  "requestId": "a020b101-8bb4-4480-922b-2b9f4b812315",
  "requirementsChangedSinceClaim": false,
  "replayed": false,
  "assignmentId": 58,
  "workItemId": 142,
  "assignmentType": "Work",
  "serverTime": "2026-12-24T12:15:00Z",
  "renewedAt": "2026-12-24T12:15:00Z",
  "renewedUntil": "2026-12-24T16:15:00Z",
  "assignmentStatus": "Active",
  "canAct": true,
  "lease": {
    "lastRenewedAt": "2026-12-24T12:15:00Z",
    "expiresAt": "2026-12-24T16:15:00Z",
    "remainingSeconds": 14400,
    "effectiveExpiresAt": "2026-12-24T16:15:00Z",
    "effectiveRemainingSeconds": 14400,
    "expirationConstraint": "Lease",
    "recommendedRenewalAt": "2026-12-24T13:15:00Z",
    "absoluteExpiresAt": "2026-12-25T10:30:00Z",
    "absoluteRemainingSeconds": 80100,
    "renewalAvailableAt": "2026-12-24T12:30:00Z",
    "canRenew": false,
    "renewalRecommended": false
  }
}
```

### Execution and errors

Apply the shared write rules. Enforce the [assignment lifetime rules](../agent-workspace.md#874-assignment-duration-and-renewal-limits) at commit. Honor authorized replay first. For a live assignment reject an already capped lease with ASSIGNMENT_RENEWAL_LIMIT_REACHED before checking ASSIGNMENT_RENEWAL_TOO_EARLY. On success set LastRenewedAt to server time and ExpiresAt to min(server time plus four hours, AbsoluteExpiresAt). Never add time to the old deadline. Recompute the recommendation one hour from renewal. Preserve claim time, ownership, paused aging and checkpoints. Session, authorization or maintenance limits can shorten effective work time.

renewedAt and renewedUntil identify this renewal even if a later one supersedes it. The nested lease shows the latest state. Reject a supplied duration or expiry as INVALID_INPUT. Serialize with expiry, submission, release and revocation. A losing request cannot revive an ended assignment.

### Acceptance criteria

1. Renew both assignment types with their own scopes.
2. Reject an incorrect scope or sibling session.
3. A permitted early renewal starts from server time.
4. A retry five minutes later preserves the first deadline.
5. A second ID can renew again when eligible.
6. Replay after a later renewal separates historical and live time.
7. At exact expiry reject and recover once.
8. Apply a nearer authorization or draining deadline.
9. Reject caller-supplied duration.
10. A concurrent terminal action cannot be undone by renewal.
11. A failed transaction preserves the previous deadline.
12. Reject at 899 seconds after claim or renewal with one second remaining. Allow at 900 seconds. Preserve the clock on rejection and replay.
13. Cap the new lease at the absolute deadline. Refuse further extension while preserving other valid writes until expiry.
14. Owner extension alone preserves the lease. Verify the narrow cooldown exception below 15 minutes after lifting a binding cap.
15. At the absolute deadline return ASSIGNMENT_EXPIRED. Preserve MaximumDurationReached and recover Work and Revision correctly.
16. Recompute current lease fields on replay without repeating renewal or overwriting an intervening owner extension.

## 16. save_checkpoint

Approved design · Implementation pending

> Record a branch, commit or progress note for the current assignment. Optionally report where the code is available to help another session resume. This does not publish code, submit work or renew the lease.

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
    "branchName": {"type":"string","maxLength":255,"pattern":"\\S"},
    "commitSha": {"type":"string","pattern":"^(?:[a-fA-F0-9]{40}|[a-fA-F0-9]{64})$"},
    "progressNote": {"type":"string","maxLength":4000,"pattern":"\\S"},
    "codeAvailability": {"enum":["NoCodeChanges","LocalChanges","LocalCommit","RemoteBranch","DraftPullRequest"]}
  },
  "required": ["sessionId","requestId","assignmentId","expectedAssignmentVersion"],
  "additionalProperties": false,
  "anyOf": [{"required":["branchName"]},{"required":["commitSha"]},{"required":["progressNote"]}]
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
        "requirementsChangedSinceClaim": {"type":"boolean"},
        "assignmentId": {"type":"integer"},
        "workItemId": {"type":"integer"},
        "assignmentType": {"enum":["Work","Revision"]},
        "serverTime": {"type":"string","format":"date-time"},
        "checkpointId": {"type":"integer"},
        "checkpointAt": {"type":"string","format":"date-time"},
        "assignmentStatus": {"enum":["Active","Ended"]},
        "canAct": {"type":"boolean"},
        "lease": {
          "anyOf": [
            {
              "type": "object",
              "properties": {
                "lastRenewedAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "expiresAt": {"type":"string","format":"date-time"},
                "remainingSeconds": {"type":"integer","minimum":0},
                "effectiveExpiresAt": {"type":"string","format":"date-time"},
                "effectiveRemainingSeconds": {"type":"integer","minimum":0},
                "expirationConstraint": {"enum":["Lease","Session","Authorization","Maintenance","AssignmentLifetime"]},
                "recommendedRenewalAt": {"type":"string","format":"date-time"},
                "absoluteExpiresAt": {"type":"string","format":"date-time"},
                "absoluteRemainingSeconds": {"type":"integer","minimum":0},
                "renewalAvailableAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "canRenew": {"type":"boolean"},
                "renewalRecommended": {"type":"boolean"}
              },
              "required": [
                "lastRenewedAt",
                "expiresAt",
                "remainingSeconds",
                "effectiveExpiresAt",
                "effectiveRemainingSeconds",
                "expirationConstraint",
                "recommendedRenewalAt",
                "absoluteExpiresAt",
                "absoluteRemainingSeconds",
                "renewalAvailableAt",
                "canRenew",
                "renewalRecommended"
              ]
            },
            {"type":"null"}
          ]
        }
      },
      "required": [
        "requestId",
        "replayed",
        "requirementsChangedSinceClaim",
        "assignmentId",
        "workItemId",
        "assignmentType",
        "serverTime",
        "checkpointId",
        "checkpointAt",
        "assignmentStatus",
        "canAct",
        "lease"
      ],
      "allOf": [
        {
          "if": {"properties":{"assignmentStatus":{"const":"Ended"}}},
          "then": {"properties":{"canAct":{"const":false},"lease":{"const":null}}}
        }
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
  "requestId": "a020b101-8bb4-4480-922b-2b9f4b812316",
  "expectedAssignmentVersion": 1,
  "assignmentId": 58,
  "branchName": "fix/session-redirect",
  "commitSha": "a1b2c3d4a1b2c3d4a1b2c3d4a1b2c3d4a1b2c3d4",
  "progressNote": "Redirect implemented and committed locally. Integration checks pending.",
  "codeAvailability": "LocalCommit"
}
```

```json
{
  "requestId": "a020b101-8bb4-4480-922b-2b9f4b812316",
  "requirementsChangedSinceClaim": false,
  "replayed": false,
  "assignmentId": 58,
  "workItemId": 142,
  "assignmentType": "Work",
  "serverTime": "2026-12-24T12:15:00Z",
  "checkpointId": 124,
  "checkpointAt": "2026-12-24T12:15:00Z",
  "assignmentStatus": "Active",
  "canAct": true,
  "lease": {
    "lastRenewedAt": "2026-12-24T11:30:00Z",
    "expiresAt": "2026-12-24T15:30:00Z",
    "remainingSeconds": 11700,
    "effectiveExpiresAt": "2026-12-24T15:30:00Z",
    "effectiveRemainingSeconds": 11700,
    "expirationConstraint": "Lease",
    "recommendedRenewalAt": "2026-12-24T12:30:00Z",
    "absoluteExpiresAt": "2026-12-25T10:30:00Z",
    "absoluteRemainingSeconds": 80100,
    "renewalAvailableAt": "2026-12-24T11:45:00Z",
    "canRenew": true,
    "renewalRecommended": false
  }
}
```

### Execution and errors

Apply the shared write rules. Require at least one of branchName, commitSha or progressNote. Optional codeAvailability describes [where the code was saved](../agent-workspace.md#checkpoint-code-availability). It cannot replace those fields. Omit it for unknown availability. Reject explicit null or unrecognized values. Recommend branch and commit references for published work without making them mandatory. Include availability in request identity. Replaying a checkpoint preserves its original declaration. Trim surrounding whitespace in branch and note, preserving internal line breaks in notes. Reject empty, whitespace-only or explicit null fields. Accept full 40- or 64-digit hexadecimal commit IDs. Validate syntax locally without contacting the repository. Never include secrets.

Enforce [checkpoint frequency](../agent-workspace.md#checkpoint-frequency) after authorized replay. Return CHECKPOINT_RATE_LIMIT_REACHED when either window is full. Append one timestamped checkpoint for each distinct successful intention. Omitted values are null in that checkpoint, with no carry-forward. Preserve previous records. Tool 03 and Tool 14 report the latest timestamp for this assignment. Tool 08 can expose the latest authorized checkpoint across assignments. Resolve equal timestamps by highest checkpoint ID. Return the original ID and time on replay. Never change renewal timing, work status or assignment ownership.

Use INVALID_ENUM_VALUE for unknown availability names, INVALID_INPUT for missing or blank content and INVALID_COMMIT_SHA for malformed commit IDs reaching application validation.

### Acceptance criteria

1. Accept each field by itself and all together.
2. Reject empty, null and whitespace-only content.
3. Reject malformed or abbreviated hashes.
4. A note-only checkpoint stores no prior branch.
5. Retain earlier checkpoints for history.
6. Replay preserves the ID and timestamp.
7. Different IDs may save identical content twice.
8. Keep lease and renewal guidance unchanged.
9. Deny foreign, expired or superseded assignments.
10. Allow valid revision checkpoints while draining.
11. Rollback preserves the prior checkpoint and count.
12. Accept all five availability values with useful checkpoint content. Omission stores null even after an earlier declaration.
13. Reject availability alone, explicit null, unknown names and numbers.
14. Reject changed availability under a reused request ID. Preserve the original value and deadline on replay.
15. Admit five creations in 15 minutes and 12 in one hour. Race the final slot and verify the longer wait and exact window boundaries.
16. Replay a previous success at capacity. Preserve release and submission access. No exemption applies to handoff notes.

## 17. release_assignment

M0.6 only — If selected at the [M0.3 Authentication Compatibility Gate](../decisions/009-mcp-authentication-and-authorization.md#authentication-compatibility-gate), the ADR-009 PAT exception replaces OAuth authentication and identity lookup with the verified PAT grant. All authorization checks still apply.

On successful release, atomically clear the assignment and return the live session to Active (idle). A failed release or replay cannot clear another assignment.

Approved design · Implementation pending

> Voluntarily end your assignment without submission. Optionally explain the release and report an operational impediment for owner review. Ordinary work returns to Open and revision work returns to review. Save any useful checkpoint first.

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
    "reason": {"type":"string","maxLength":2000,"pattern":"\\S"},
    "impediment": {
      "type": "object",
      "properties": {
        "category": {"enum":["AgentSpecific","WorkItemSpecific"]},
        "type": {
          "enum": [
            "MissingRequirements",
            "ConflictingRequirements",
            "OwnerDecisionRequired",
            "EnvironmentUnavailable",
            "MissingAccess",
            "ExternalDependency",
            "TechnicalIssue",
            "Other"
          ]
        },
        "description": {"type":"string","maxLength":4000,"pattern":"\\S"}
      },
      "required": ["category","type","description"],
      "additionalProperties": false
    }
  },
  "required": ["sessionId","requestId","assignmentId","expectedAssignmentVersion"],
  "additionalProperties": false
}
```

### Output schema

```json
{
  "type": "object",
  "oneOf": [{"$ref":"#/$defs/Success"},{"$ref":"#/$defs/ApplicationError","not":{"required":["requestId"]}}],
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
        "requirementsChangedSinceClaim": {"type":"boolean"},
        "assignmentId": {"type":"integer"},
        "workItemId": {"type":"integer"},
        "assignmentType": {"enum":["Work","Revision"]},
        "serverTime": {"type":"string","format":"date-time"},
        "releasedAt": {"type":"string","format":"date-time"},
        "endReason": {"const":"Released"},
        "resultingStatus": {"enum":["Open","InReview"]},
        "revisionRequestId": {"anyOf":[{"type":"integer"},{"type":"null"}]},
        "impedimentId": {"type":["integer","null"]}
      },
      "required": [
        "requestId",
        "replayed",
        "requirementsChangedSinceClaim",
        "assignmentId",
        "workItemId",
        "assignmentType",
        "serverTime",
        "releasedAt",
        "endReason",
        "resultingStatus",
        "revisionRequestId",
        "impedimentId"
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
  "requestId": "a020b101-8bb4-4480-922b-2b9f4b812317",
  "expectedAssignmentVersion": 1,
  "assignmentId": 58,
  "reason": "Handing off the remaining browser checks.",
  "impediment": {
    "category": "AgentSpecific",
    "type": "EnvironmentUnavailable",
    "description": "The browser runtime required for the mandatory redirect check is unavailable."
  }
}
```

```json
{
  "requestId": "a020b101-8bb4-4480-922b-2b9f4b812317",
  "requirementsChangedSinceClaim": false,
  "replayed": false,
  "assignmentId": 58,
  "workItemId": 142,
  "assignmentType": "Work",
  "serverTime": "2026-12-24T12:15:00Z",
  "releasedAt": "2026-12-24T12:15:00Z",
  "endReason": "Released",
  "resultingStatus": "Open",
  "revisionRequestId": null,
  "impedimentId": 31
}
```

### Execution and errors

Apply the shared write rules. Trim a supplied explanation and record it in assignment history. Omission stores null. Reject explicit null or blank text with INVALID_INPUT. No checkpoint is required. End the assignment once, free the slot and leave the session Active. Preserve branches, PRs, submissions and checkpoints.

- Work returns to Open with null revisionRequestId. Resume accumulated aging only when eligible.
- Revision returns to InReview with the same unresolved revisionRequestId, original request time and paused aging. Restore queue visibility when available.

An optional impediment is independent of reason. Accept either, both or neither. Require category, type and a nonblank description when present. Trim surrounding whitespace, exclude secrets and reject invalid fields with INVALID_INPUT or unknown enums with INVALID_ENUM_VALUE. No client-supplied identity, target, time or resolution is accepted.

Include the normalized report in the request fingerprint. Commit the [impediment](../agent-workspace.md#operational-impediments), release, history and replay record together. Return impedimentId or null. A retry preserves the original ID even after owner resolution. Changing the report under the same request ID yields REQUEST_ID_REUSED. Validation failure, rollback or a lost race with expiry never creates a detached report.

Record the transition at releasedAt. A voluntary release is excluded from recovery. resultingStatus describes the transition at release, even if a later claim changed the item. An identical retry succeeds after closure of the assignment. A fresh request for the released ID yields ASSIGNMENT_RELEASED.

### Acceptance criteria

1. Allow omission of reason and checkpoint.
2. Record an authorized explanation once.
3. Reject a blank reason.
4. Release ordinary work to Open and reevaluate aging.
5. Restore an unresolved revision without changing its time.
6. Free capacity without closing the session.
7. Exclude voluntary release from recovery.
8. Preserve PR and checkpoint history.
9. Concurrent submission and release yield one terminal result.
10. Replay after reassignment leaves the successor untouched.
11. Reject a new release at exact expiry.
12. Accept a report with or without a release reason and preserve legacy requests without a report.
13. Reject incomplete, blank, unknown or caller-resolved reports without releasing live work.
14. Identical concurrent retries record one release and report. Changed input conflicts.
15. A failed transaction leaves neither a report nor a partial release.
16. Work and Revision follow ordinary release rules even with open reports.

## 18. claim_revision

Approved design · Implementation pending

> Claim an available owner change request using its revision request ID. Review the previous delivery, owner guidance and GitHub comments before correcting the existing PR where possible.

Require foundry.revise in addition to read. A different authorized agent may take over. Resolve the submission, work item and project from the request. No prior assignment ID or ordinary eligibility is required.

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
    "revisionRequestId": {"type":"integer"},
    "expectedRequirementsVersion": {"type":"integer","minimum":1},
    "selectionRationale": {"type":"string","minLength":1,"maxLength":1000,"pattern":"\\S"}
  },
  "required": ["sessionId","requestId","revisionRequestId"],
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
        "assignmentVersion": {"type":"integer","minimum":1},
        "requirementsChangedSinceClaim": {"type":"boolean"},
        "assignmentId": {"type":"integer"},
        "assignmentType": {"const":"Revision"},
        "workItemId": {"type":"integer"},
        "claimedAt": {"type":"string","format":"date-time"},
        "initialExpiresAt": {"type":"string","format":"date-time"},
        "assignmentStatus": {"enum":["Active","Ended"]},
        "endedAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
        "endReason": {"anyOf":[{"type":"string"},{"type":"null"}]},
        "canAct": {"type":"boolean"},
        "lease": {
          "anyOf": [
            {
              "type": "object",
              "properties": {
                "lastRenewedAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "expiresAt": {"type":"string","format":"date-time"},
                "remainingSeconds": {"type":"integer","minimum":0},
                "effectiveExpiresAt": {"type":"string","format":"date-time"},
                "effectiveRemainingSeconds": {"type":"integer","minimum":0},
                "expirationConstraint": {"enum":["Lease","Session","Authorization","Maintenance","AssignmentLifetime"]},
                "recommendedRenewalAt": {"type":"string","format":"date-time"},
                "absoluteExpiresAt": {"type":"string","format":"date-time"},
                "absoluteRemainingSeconds": {"type":"integer","minimum":0},
                "renewalAvailableAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "canRenew": {"type":"boolean"},
                "renewalRecommended": {"type":"boolean"}
              },
              "required": [
                "lastRenewedAt",
                "expiresAt",
                "remainingSeconds",
                "effectiveExpiresAt",
                "effectiveRemainingSeconds",
                "expirationConstraint",
                "recommendedRenewalAt",
                "absoluteExpiresAt",
                "absoluteRemainingSeconds",
                "renewalAvailableAt",
                "canRenew",
                "renewalRecommended"
              ]
            },
            {"type":"null"}
          ]
        },
        "serverTime": {"type":"string","format":"date-time"},
        "revisionRequestId": {"type":"integer"},
        "requestedAt": {"type":"string","format":"date-time"},
        "message": {"anyOf":[{"type":"string"},{"type":"null"}]},
        "previousSubmission": {
          "type": "object",
          "properties": {
            "submissionId": {"type":"integer"},
            "previousAgent": {
              "anyOf": [
                {
                  "type": "object",
                  "properties": {"agentId":{"type":"integer"},"name":{"type":"string"}},
                  "required": ["agentId","name"]
                },
                {"type":"null"}
              ]
            },
            "pullRequestUrl": {"type":"string","format":"uri"},
            "commitSha": {"type":"string"},
            "summary": {"type":"string"},
            "verificationNotes": {"type":"string"},
            "submittedAt": {"type":"string","format":"date-time"}
          },
          "required": [
            "submissionId",
            "previousAgent",
            "pullRequestUrl",
            "commitSha",
            "summary",
            "verificationNotes",
            "submittedAt"
          ]
        },
        "requirementsVersion": {"type":"integer","minimum":1}
      },
      "required": [
        "requestId",
        "replayed",
        "assignmentVersion",
        "requirementsChangedSinceClaim",
        "assignmentId",
        "assignmentType",
        "workItemId",
        "claimedAt",
        "initialExpiresAt",
        "assignmentStatus",
        "endedAt",
        "endReason",
        "canAct",
        "lease",
        "serverTime",
        "revisionRequestId",
        "requestedAt",
        "message",
        "previousSubmission",
        "requirementsVersion"
      ],
      "allOf": [
        {
          "if": {"properties":{"assignmentStatus":{"const":"Ended"}}},
          "then": {"properties":{"canAct":{"const":false},"lease":{"const":null}}}
        }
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
  "requestId": "a020b101-8bb4-4480-922b-2b9f4b812318",
  "revisionRequestId": 41,
  "expectedRequirementsVersion": 7,
  "selectionRationale": "The existing PR is accessible and the requested filter behavior can be verified locally."
}
```

```json
{
  "requestId": "a020b101-8bb4-4480-922b-2b9f4b812318",
  "assignmentVersion": 1,
  "requirementsChangedSinceClaim": false,
  "replayed": false,
  "assignmentId": 79,
  "workItemId": 151,
  "assignmentType": "Revision",
  "serverTime": "2026-12-24T12:15:00Z",
  "claimedAt": "2026-12-24T12:15:00Z",
  "initialExpiresAt": "2026-12-24T16:15:00Z",
  "assignmentStatus": "Active",
  "endedAt": null,
  "endReason": null,
  "canAct": true,
  "lease": {
    "lastRenewedAt": null,
    "expiresAt": "2026-12-24T16:15:00Z",
    "remainingSeconds": 14400,
    "effectiveExpiresAt": "2026-12-24T16:15:00Z",
    "effectiveRemainingSeconds": 14400,
    "expirationConstraint": "Lease",
    "recommendedRenewalAt": "2026-12-24T13:15:00Z",
    "absoluteExpiresAt": "2026-12-25T12:15:00Z",
    "absoluteRemainingSeconds": 86400,
    "renewalAvailableAt": "2026-12-24T12:30:00Z",
    "canRenew": false,
    "renewalRecommended": false
  },
  "revisionRequestId": 41,
  "requestedAt": "2026-12-24T10:05:00Z",
  "message": "Keep the selected type when clearing the search.",
  "previousSubmission": {
    "submissionId": 71,
    "previousAgent": {"agentId":3,"name":"ChatGPT Dot"},
    "pullRequestUrl": "https://github.com/example/foundry/pull/42",
    "commitSha": "a1b2c3d4a1b2c3d4a1b2c3d4a1b2c3d4a1b2c3d4",
    "summary": "Added filter state.",
    "verificationNotes": "Unit checks passed.",
    "submittedAt": "2026-12-24T09:00:00Z"
  },
  "requirementsVersion": 7
}
```

### Transaction, replay and errors

After reading Tool 08, supply expectedRequirementsVersion for the item resolved from the request. Apply the [atomic version check](../mcp-tools.md#requirements-concurrency) before acquisition. Return WORK_ITEM_REQUIREMENTS_CHANGED on mismatch. Preserve the acquired requirementsVersion in the receipt.

Use the shared write registry and [ordinary claim guarantees](#13-claim_work_item) with Revision as the assignment type. Recheck a currently unresolved request on the reviewed submission, InReview status, visibility, item enablement, valid repository, requirements, prerequisites, exclusivity, a free session slot and spare agent-wide capacity shared with ordinary claims. No ranking or aging bonus applies.

Atomically create the assignment, transition to InProgress, start the occupancy-capped lease and remove the request from available results. Keep it unresolved until successful correction. Preserve the request and previous submission. Release, revocation or expiry restores the same request when eligible. A repeated live claim of this request by its owning session preserves the original claim and lease. As in Tool 13, a fresh request ID for that same live claim records a successful no-op with replayed false. A completed request ID returns replayed true. Replay after resolution reports the old assignment as ended without reopening it.

Use shared access and request ID errors. For new acquisitions apply MAINTENANCE_MODE_ACTIVE, SESSION_HAS_ACTIVE_ASSIGNMENT, AGENT_CAPACITY_REACHED, REVISION_ALREADY_CLAIMED, REVISION_NO_LONGER_PENDING, WORK_ITEM_BLOCKED or WORK_ITEM_NOT_ELIGIBLE as applicable. Never disclose hidden requests through conflicts.

### Acceptance criteria

1. Allow an authorized agent other than the original author.
2. Reject work scope alone.
3. Hidden and absent requests are indistinguishable.
4. Reject a resolved or replaced request.
5. Reject disabled, incomplete or blocked work.
6. An existing ordinary assignment consumes capacity.
7. Concurrent claims yield one winner.
8. A same-session retry preserves the deadline.
9. Claiming removes availability without resolving the request.
10. Return prior PR context even when guidance is null.
11. Keep aging paused through release and requeue.
12. Replay after submission cannot reopen work.
13. Block new claims during maintenance.
14. Preserve an optional rationale through retries without recording rank, score or algorithm version.
15. Reject blank or oversized explanations. A valid explanation never changes revision order or eligibility.
16. Preserve cooldown and occupancy across reclaims of the same request. A new owner request has a fresh item budget while shared claim quotas still apply.
