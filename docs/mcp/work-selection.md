# 8.5.7.4. Work selection

Approved design · Implementation pending

Require valid OAuth access, an enabled Contributor, foundry.read and the confidential handle bound to the current authorization. Draining permits this operation. Emergency Stop blocks it. Never echo or log the handle. Examples use synthetic placeholders. Apply lazy expiration before refreshing session activity. Successful reads refresh activity without renewing a lease or claiming work. No request ID is required. Follow the [read retry policy](../mcp-tools.md#855-idempotency-and-retry-policies). First pages accept pageSize (1–100, default 20). Continue with only sessionHandle and cursor, including when the initial request required a target ID. Apply [cursor and visibility rules](../mcp-tools.md#852-pagination-filtering-and-search) on every page. Return filtered totalCount before pagination. Empty results use [], zero, false and null for items, totalCount, hasMore and nextCursor respectively.

Apply the [shared filters](../mcp-tools.md#852-pagination-filtering-and-search) before totals. Without projectId use all currently accessible projects. Search full work item titles, descriptions and completion criteria using all normalized terms (2–200 characters). AND across filters, OR within nonempty arrays, deduplicate values. All choices remain voluntary. Reads neither consume session capacity nor guarantee availability. Recheck all conditions atomically on claim.

### Shared errors

Apply the [authorization sequence](../mcp-tools.md#authorization-sequence). Use [catalog errors](../mcp-errors.md) according to visibility. INVALID_INPUT covers invalid arguments. SESSION_REQUIRED covers a missing handle reaching the application. SESSION_INVALID covers unknown or foreign handles. SESSION_EXPIRED and SESSION_ENDED require a recognized context on this authorization. Shared failures include AGENT_DISABLED and EMERGENCY_STOP_ACTIVE when disclosable, RATE_LIMIT_EXCEEDED, SERVICE_TEMPORARILY_UNAVAILABLE and INTERNAL_ERROR. Use RESOURCE_NOT_FOUND for a missing or hidden direct target. Never reveal hidden identifiers, counts, links, session context, credentials or security history. Use INVALID_PAGE_SIZE, INVALID_ENUM_VALUE, INVALID_CURSOR, CURSOR_EXPIRED or CURSOR_INVALIDATED as applicable. Restart the original query after a cursor failure. INVALID_SEARCH_TEXT covers invalid normalized searches. Only Tool 10 uses SNAPSHOT_EXPIRED. Additional restrictions for Tool 12 follow below.

For Tools 10–12 filter out candidates under individual cooldown or below minimum remaining occupancy per the [claim controls](../agent-workspace.md#875-work-item-hoarding-and-claim-abuse). Apply before totals, numbering and paging, after scoring for Tool 10. Preserve existing snapshots. Agent-wide claim quotas and concurrent capacity never suppress candidates.

## 10. get_ranked_work_items

> Compare eligible work across accessible projects using Foundry ranking v1.0. Choose any suitable candidate. Inspect its current details before claiming. The snapshot does not reserve work.

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionHandle": {"type":"string","minLength":43,"maxLength":43,"pattern":"^[A-Za-z0-9_-]{43}$"},
    "pageSize": {"type":"integer","minimum":1,"maximum":100,"default":20},
    "cursor": {"type":"string","minLength":1,"maxLength":4096},
    "projectId": {"type":"integer"},
    "types": {"type":"array","items":{"enum":["Task","Bug"]},"minItems":1,"maxItems":50},
    "search": {"type":"string"},
    "priorities": {"type":"array","items":{"enum":["Low","Medium","High"]},"minItems":1,"maxItems":50},
    "urgencies": {"type":"array","items":{"enum":["Low","Medium","High"]},"minItems":1,"maxItems":50},
    "difficulties": {"type":"array","items":{"enum":["Low","Medium","High"]},"minItems":1,"maxItems":50}
  },
  "required": ["sessionHandle"],
  "additionalProperties": false,
  "if": {"required":["cursor"]},
  "then": {"maxProperties":2}
}
```

### Output schema

```json
{
  "type": "object",
  "oneOf": [
    {"$ref":"#/$defs/Success"},
    {"$ref":"#/$defs/ApplicationError","not":{"required":["items"]}}
  ],
  "$defs": {
    "Success": {
      "not": {"required":["code"]},
      "type": "object",
      "properties": {
        "items": {
          "type": "array",
          "items": {
            "type": "object",
            "properties": {
              "workItemId": {"type":"integer"},
              "projectId": {"type":"integer"},
              "projectName": {"type":"string"},
              "type": {"enum":["Task","Bug"]},
              "title": {"type":"string"},
              "priority": {"enum":["Low","Medium","High"]},
              "effectivePriority": {"enum":["Low","Medium","High"]},
              "urgency": {"enum":["Low","Medium","High"]},
              "effectiveUrgency": {"enum":["Low","Medium","High"]},
              "difficulty": {"enum":["Low","Medium","High"]},
              "rank": {"type":"integer","minimum":1},
              "score": {"type":"number","minimum":0,"maximum":100,"multipleOf":0.01},
              "eligibleSeconds": {"type":"integer","minimum":0},
              "unblockingImpact": {"type":"number","minimum":0},
              "descriptionPreview": {"anyOf":[{"type":"string","maxLength":200},{"type":"null"}]},
              "descriptionTruncated": {"type":"boolean"}
            },
            "required": [
              "workItemId",
              "projectId",
              "projectName",
              "type",
              "title",
              "priority",
              "effectivePriority",
              "urgency",
              "effectiveUrgency",
              "difficulty",
              "rank",
              "score",
              "eligibleSeconds",
              "unblockingImpact",
              "descriptionPreview",
              "descriptionTruncated"
            ]
          }
        },
        "totalCount": {"type":"integer","minimum":0},
        "pageSize": {"type":"integer","minimum":1,"maximum":100},
        "hasMore": {"type":"boolean"},
        "nextCursor": {"anyOf":[{"type":"string","maxLength":4096},{"type":"null"}]},
        "algorithmVersion": {"type":"string"},
        "calculatedAt": {"type":"string","format":"date-time"}
      },
      "required": ["items","totalCount","pageSize","hasMore","nextCursor","algorithmVersion","calculatedAt"]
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
{"sessionHandle":"BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBA","priorities":["Medium"],"types":["Bug"]}
```

```json
{
  "items": [
    {
      "workItemId": 142,
      "projectId": 3,
      "projectName": "Foundry",
      "type": "Bug",
      "title": "Fix expired session redirect",
      "priority": "Medium",
      "effectivePriority": "High",
      "urgency": "Medium",
      "effectiveUrgency": "Medium",
      "difficulty": "Low",
      "rank": 1,
      "score": 68.5,
      "eligibleSeconds": 777600,
      "unblockingImpact": 1,
      "descriptionPreview": "Retain the requested route after login.",
      "descriptionTruncated": false
    }
  ],
  "totalCount": 1,
  "pageSize": 20,
  "hasMore": false,
  "nextCursor": null,
  "algorithmVersion": "1.0",
  "calculatedAt": "2026-12-24T12:15:00.1234567Z"
}
```

### Evaluation and continuation

Readers may inspect ranking with no claim scope. Evaluate [ranking v1.0](../ranking-algorithm.md) once across visible eligible work at a single full-precision UTC instant in Agent mode. Resolve the full relevant graph before filtering. Use original ratings in filters, retain effective ratings, uncapped eligible seconds and raw impact. Expose scores rounded to two decimals and raw impact to six. Apply all approved tie-breakers, using official uncapped six-decimal impact. Exclude individual cooldown and occupancy restrictions before numbering. Filter without rescoring, then number consecutively from one across all pages. The example matches Medium even though the inherited priority is High.

Show at most 200 description characters and flag truncation. Missing text maps to null and false under the common summary convention. Preserve snapshot membership, order, ranks, scores, version and evaluation time across pages for ten minutes from creation. Include metadata even for zero matches. A later claim can leave an unavailable candidate in the snapshot. Restart for fresh data. Reject expired snapshots with SNAPSHOT_EXPIRED and invalidate on visibility changes.

### Acceptance criteria

1. Readers see only authorized eligible items.
2. Resolve dependencies outside the filter.
3. Original ratings select inherited candidates.
4. Aging and impact can exceed scoring caps.
5. Use rounded scores and full tie-break order.
6. Keep positions consecutive across pages.
7. A later claim leaves snapshot order intact.
8. Recheck availability at claim time.
9. Return version and time for an empty page.
10. Expire at exactly ten minutes without sliding.
11. Revoke access immediately even inside a snapshot.
12. Reject cursor reuse with changed filters.
13. Exclude restricted items in fresh snapshots without rescoring or affecting another agent. Preserve rankings when shared quotas fill.
14. Retain snapshots only for multi-page results. Enforce session, agent, workspace and storage budgets without evicting valid cursors.
15. Reduce page length to fit the response budget while retaining complete rows, consecutive ranks and stable snapshot membership.

## 11. list_pending_revisions

> Find available owner requests for changes, oldest first. Inspect the prior delivery and owner guidance before choosing a revision. The original author is not required to perform the correction.

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionHandle": {"type":"string","minLength":43,"maxLength":43,"pattern":"^[A-Za-z0-9_-]{43}$"},
    "pageSize": {"type":"integer","minimum":1,"maximum":100,"default":20},
    "cursor": {"type":"string","minLength":1,"maxLength":4096},
    "projectId": {"type":"integer"},
    "types": {"type":"array","items":{"enum":["Task","Bug"]},"minItems":1,"maxItems":50},
    "search": {"type":"string"}
  },
  "required": ["sessionHandle"],
  "additionalProperties": false,
  "if": {"required":["cursor"]},
  "then": {"maxProperties":2}
}
```

### Output schema

```json
{
  "type": "object",
  "oneOf": [
    {"$ref":"#/$defs/Success"},
    {"$ref":"#/$defs/ApplicationError","not":{"required":["items"]}}
  ],
  "$defs": {
    "Success": {
      "not": {"required":["code"]},
      "type": "object",
      "properties": {
        "items": {
          "type": "array",
          "items": {
            "type": "object",
            "properties": {
              "workItemId": {"type":"integer"},
              "projectId": {"type":"integer"},
              "projectName": {"type":"string"},
              "type": {"enum":["Task","Bug"]},
              "title": {"type":"string"},
              "revisionRequestId": {"type":"integer"},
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
              "message": {"anyOf":[{"type":"string"},{"type":"null"}]},
              "requestedAt": {"type":"string","format":"date-time"}
            },
            "required": [
              "workItemId",
              "projectId",
              "projectName",
              "type",
              "title",
              "revisionRequestId",
              "submissionId",
              "previousAgent",
              "pullRequestUrl",
              "message",
              "requestedAt"
            ]
          }
        },
        "totalCount": {"type":"integer","minimum":0},
        "pageSize": {"type":"integer","minimum":1,"maximum":100},
        "hasMore": {"type":"boolean"},
        "nextCursor": {"anyOf":[{"type":"string","maxLength":4096},{"type":"null"}]}
      },
      "required": ["items","totalCount","pageSize","hasMore","nextCursor"]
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
{"sessionHandle":"BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBA","projectId":3}
```

```json
{
  "items": [
    {
      "workItemId": 151,
      "projectId": 3,
      "projectName": "Foundry",
      "type": "Bug",
      "title": "Preserve filter state",
      "revisionRequestId": 41,
      "submissionId": 71,
      "previousAgent": {"agentId":3,"name":"ChatGPT Dot"},
      "pullRequestUrl": "https://github.com/example/foundry/pull/42",
      "message": "Keep the selected type when clearing the search.",
      "requestedAt": "2026-12-24T10:05:00Z"
    }
  ],
  "totalCount": 1,
  "pageSize": 20,
  "hasMore": false,
  "nextCursor": null
}
```

### Queue rules

Use a live 30-minute cursor. Sort by requestedAt then revisionRequestId, both ascending. Include available unresolved requests against reviewed submissions in InReview only. Apply project and item enablement, repository, requirements, dependency and assignment checks for revisions, independently of ordinary Open eligibility. Neither session capacity nor foundry.revise is required to read. A new revision claim requires both capacity and scope.

Use the author of the referenced submission for previousAgent, null if no agent author. Include complete optional owner guidance as message, null if absent. GitHub comments alone cannot create a queue entry. No GitHub fetch, scoring or aging occurs. While claimed remove the request from results. Release, revocation or expiry restores the same unresolved request at its original time if still available. Resubmission resolves it. Apply shared errors above.

### Acceptance criteria

1. Readers can inspect the queue.
2. A different agent sees the original submitter and PR.
3. Optional guidance can be null.
4. GitHub comments alone create no entries.
5. Claiming hides the unresolved request.
6. Expired or released work retains its original position when restored.
7. Exclude blocked and disabled items.
8. Resolve ties by ascending revision request ID.
9. Exclude resolved and hidden records from totals.
10. Changing filters requires a fresh query.
11. The revision queue never contributes a ranking bonus.
12. Apply item restrictions to the specific revision request only.

## 12. list_recoverable_work_items

> Find your agent's interrupted work that is available for a fresh claim. Check any prior checkpoint and repository state before resuming. No ownership transfers automatically.

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionHandle": {"type":"string","minLength":43,"maxLength":43,"pattern":"^[A-Za-z0-9_-]{43}$"},
    "pageSize": {"type":"integer","minimum":1,"maximum":100,"default":20},
    "cursor": {"type":"string","minLength":1,"maxLength":4096},
    "projectId": {"type":"integer"},
    "types": {"type":"array","items":{"enum":["Task","Bug"]},"minItems":1,"maxItems":50},
    "search": {"type":"string"},
    "assignmentTypes": {"type":"array","items":{"enum":["Work","Revision"]},"minItems":1,"maxItems":50},
    "hasCheckpoint": {"type":"boolean"}
  },
  "required": ["sessionHandle"],
  "additionalProperties": false,
  "if": {"required":["cursor"]},
  "then": {"maxProperties":2}
}
```

### Output schema

```json
{
  "type": "object",
  "oneOf": [
    {"$ref":"#/$defs/Success"},
    {"$ref":"#/$defs/ApplicationError","not":{"required":["items"]}}
  ],
  "$defs": {
    "Success": {
      "not": {"required":["code"]},
      "type": "object",
      "properties": {
        "items": {
          "type": "array",
          "items": {
            "type": "object",
            "properties": {
              "workItemId": {"type":"integer"},
              "projectId": {"type":"integer"},
              "projectName": {"type":"string"},
              "type": {"enum":["Task","Bug"]},
              "title": {"type":"string"},
              "previousAssignmentId": {"type":"integer"},
              "assignmentType": {"enum":["Work","Revision"]},
              "interruptedAt": {"type":"string","format":"date-time"},
              "interruptionReason": {"type":"string"},
              "hasCheckpoint": {"type":"boolean"},
              "lastCheckpointAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
              "revisionRequestId": {"anyOf":[{"type":"integer"},{"type":"null"}]}
            },
            "required": [
              "workItemId",
              "projectId",
              "projectName",
              "type",
              "title",
              "previousAssignmentId",
              "assignmentType",
              "interruptedAt",
              "interruptionReason",
              "hasCheckpoint",
              "lastCheckpointAt",
              "revisionRequestId"
            ],
            "allOf": [
              {
                "if": {"properties":{"hasCheckpoint":{"const":false}}},
                "then": {"properties":{"lastCheckpointAt":{"const":null}}},
                "else": {"properties":{"lastCheckpointAt":{"type":"string"}}}
              }
            ]
          }
        },
        "totalCount": {"type":"integer","minimum":0},
        "pageSize": {"type":"integer","minimum":1,"maximum":100},
        "hasMore": {"type":"boolean"},
        "nextCursor": {"anyOf":[{"type":"string","maxLength":4096},{"type":"null"}]}
      },
      "required": ["items","totalCount","pageSize","hasMore","nextCursor"]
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
  "sessionHandle": "BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBA",
  "assignmentTypes": ["Work"],
  "hasCheckpoint": true
}
```

```json
{
  "items": [
    {
      "workItemId": 142,
      "projectId": 3,
      "projectName": "Foundry",
      "type": "Bug",
      "title": "Fix expired session redirect",
      "previousAssignmentId": 58,
      "assignmentType": "Work",
      "interruptedAt": "2026-12-24T11:30:00Z",
      "interruptionReason": "Expired",
      "hasCheckpoint": true,
      "lastCheckpointAt": "2026-12-24T10:45:00Z",
      "revisionRequestId": null
    }
  ],
  "totalCount": 1,
  "pageSize": 20,
  "hasMore": false,
  "nextCursor": null
}
```

### Recovery rules and errors

Require foundry.work for ordinary candidates or foundry.revise for revisions in addition to read. With neither, reject for insufficient scope before exposing results. With one scope silently exclude the other type, including from counts. An explicit filter selecting only an unauthorized type yields zero matches. Follow the shared errors above and the [scope rules](../agent-workspace.md#825-scopes-and-permissions).

Use a live 30-minute cursor. Derive candidates from the latest relevant interrupted assignment of the bound agent across its sessions. Return at most one row per item. A superseding assignment displaces the prior interruption. Require current visibility, no active assignee and current ordinary eligibility or an available matching revision. Exclude voluntary releases, submissions, deliberate owner revocations excluding recovery and resolved revisions. Include expired or otherwise involuntarily interrupted work even without a checkpoint. Expose only an authorized operational reason, never security history.

Order by interruptedAt descending then previousAssignmentId descending. Use checkpoint availability on that interrupted assignment only. False selects items without checkpoints. Omit the filter for both. revisionRequestId is null for Work. Reading remains possible while busy or draining. A new claim requires both session and agent capacity, normal mode, appropriate scope and fresh live checks. A successful claim creates a new assignment ID. No reservation, priority boost or automatic continuation applies.

### Acceptance criteria

1. Reject readers without either claim scope.
2. Filter rows and totals independently per scope.
3. Include qualifying work from earlier sessions of this agent only.
4. Exclude a superseded interruption.
5. Require current visibility and availability.
6. Exclude releases and deliberate owner revocations.
7. An expired revision retains its request ID.
8. Include items without checkpoints.
9. False selects missing checkpoints only.
10. Order tied interruptions by descending assignment ID.
11. No automatic claim or ranking change occurs.
12. Reject stale claims after competing acquisition.
13. Exclude restricted recoveries until the cooldown and occupancy checks both pass.
