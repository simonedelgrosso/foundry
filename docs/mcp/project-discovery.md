# 8.5.7.2. Project discovery

Approved design · Implementation pending

Require valid OAuth access, an enabled Contributor, foundry.read and the confidential handle bound to the current authorization. Draining permits this operation. Emergency Stop blocks it. Never echo or log the handle. Examples use synthetic placeholders. Apply lazy expiration before refreshing session activity. Successful reads refresh activity without renewing a lease or claiming work. No request ID is required. Follow the [read retry policy](../mcp-tools.md#855-idempotency-and-retry-policies).

Use [current project visibility](../agent-workspace.md#825-scopes-and-permissions) for every page, lookup and count. SelectedProjects includes only selected active agent-enabled projects. AllEnabledProjects includes future active enabled projects automatically. Exclude hidden projects entirely. Readers see the same authorized discovery data even without claim permissions.

Compute counts in one consistent evaluation after processing deadlines. eligibleWorkItemCount counts ordinary ranking candidates. pendingRevisionCount counts unclaimed requests available in the separate revision queue. A claimed revision remains unresolved but leaves the available count.

## 05. list_projects

> List visible projects with priority and available work and revision counts. Filter by text, project priority or queue availability. This read refreshes session activity without reserving work or extending a lease.

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionHandle": {"type":"string","minLength":43,"maxLength":43,"pattern":"^[A-Za-z0-9_-]{43}$"},
    "pageSize": {"type":"integer","minimum":1,"maximum":100,"default":20},
    "cursor": {"type":"string","minLength":1,"maxLength":4096},
    "search": {"type":"string"},
    "priorities": {"type":"array","items":{"enum":["Low","Medium","High"]},"minItems":1,"maxItems":50},
    "hasEligibleWorkItems": {"type":"boolean"},
    "hasPendingRevisions": {"type":"boolean"}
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
              "projectId": {"type":"integer"},
              "name": {"type":"string"},
              "priority": {"enum":["Low","Medium","High"]},
              "eligibleWorkItemCount": {"type":"integer","minimum":0},
              "pendingRevisionCount": {"type":"integer","minimum":0}
            },
            "required": ["projectId","name","priority","eligibleWorkItemCount","pendingRevisionCount"]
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
  "priorities": ["High"],
  "hasEligibleWorkItems": true
}
```

```json
{
  "items": [{"projectId":3,"name":"Foundry","priority":"High","eligibleWorkItemCount":1,"pendingRevisionCount":1}],
  "totalCount": 1,
  "pageSize": 20,
  "hasMore": false,
  "nextCursor": null
}
```

### Query and errors

Use the [query rules](../mcp-tools.md#852-pagination-filtering-and-search). First page defaults to 20 items (1–100). Continue with only the handle and opaque cursor. Live cursors last 30 minutes. Recheck visibility and invalidate on visibility changes. Return authorized filtered totals before pagination. Empty results use an empty array, zero total, false hasMore and null nextCursor. Combine filters with AND and values in each nonempty enum array with OR. Deduplicate values. Normalize search to 2–200 characters and match all literal terms across fields without regard to case or accents. Search name and description. Sort by name ascending then project ID ascending. For either availability flag, true means a positive corresponding count and false means zero. Omission imposes no count condition. Include projects with no work by default.

Apply the [authorization sequence](../mcp-tools.md#authorization-sequence). Use [catalog errors](../mcp-errors.md) according to visibility. INVALID_INPUT covers invalid arguments. SESSION_REQUIRED covers a missing handle reaching the application. SESSION_INVALID covers unknown or foreign handles. SESSION_EXPIRED and SESSION_ENDED require a recognized context on this authorization. Shared failures include AGENT_DISABLED and EMERGENCY_STOP_ACTIVE when disclosable, RATE_LIMIT_EXCEEDED, SERVICE_TEMPORARILY_UNAVAILABLE and INTERNAL_ERROR. Additional errors include INVALID_PAGE_SIZE, INVALID_SEARCH_TEXT, INVALID_ENUM_VALUE, INVALID_CURSOR, CURSOR_EXPIRED and CURSOR_INVALIDATED. Restart the original query after cursor failure.

### Acceptance criteria

1. An empty selection returns zero results.
2. New enabled projects appear only under the applicable access policy.
3. Archived or disabled projects never affect totals.
4. Readers see counts without gaining claim rights.
5. A claimed revision leaves the pending count.
6. False filters select zero counts.
7. Combine literal search, priorities and both flags.
8. Equal names use ID order across pages.
9. Reject invalid filters and mixed cursor arguments.
10. Access changes invalidate cursors without leaking prior results.
11. Activity refresh leaves leases unchanged.

## 06. get_project

> Read one accessible project's description, category, priority, repository URL and work counts. Use the project ID from discovery. This read refreshes session activity without changing assignments.

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionHandle": {"type":"string","minLength":43,"maxLength":43,"pattern":"^[A-Za-z0-9_-]{43}$"},
    "projectId": {"type":"integer"}
  },
  "required": ["sessionHandle","projectId"],
  "additionalProperties": false
}
```

### Output schema

```json
{
  "type": "object",
  "oneOf": [
    {"$ref":"#/$defs/Success"},
    {"$ref":"#/$defs/ApplicationError","not":{"required":["projectId"]}}
  ],
  "$defs": {
    "Success": {
      "not": {"required":["code"]},
      "type": "object",
      "properties": {
        "projectId": {"type":"integer"},
        "name": {"type":"string"},
        "priority": {"enum":["Low","Medium","High"]},
        "eligibleWorkItemCount": {"type":"integer","minimum":0},
        "pendingRevisionCount": {"type":"integer","minimum":0},
        "description": {"type":"string"},
        "category": {"enum":["Other","Web","Mobile","Desktop","Game","Embedded"]},
        "repositoryUrl": {"anyOf":[{"type":"string","format":"uri"},{"type":"null"}]},
        "workItemCountsByStatus": {
          "type": "object",
          "properties": {
            "proposed": {"type":"integer","minimum":0},
            "open": {"type":"integer","minimum":0},
            "inProgress": {"type":"integer","minimum":0},
            "inReview": {"type":"integer","minimum":0},
            "done": {"type":"integer","minimum":0},
            "cancelled": {"type":"integer","minimum":0},
            "rejected": {"type":"integer","minimum":0}
          },
          "required": ["proposed","open","inProgress","inReview","done","cancelled","rejected"]
        }
      },
      "required": [
        "projectId",
        "name",
        "priority",
        "eligibleWorkItemCount",
        "pendingRevisionCount",
        "description",
        "category",
        "repositoryUrl",
        "workItemCountsByStatus"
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
{"sessionHandle":"BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBA","projectId":3}
```

```json
{
  "projectId": 3,
  "name": "Foundry",
  "priority": "High",
  "eligibleWorkItemCount": 1,
  "pendingRevisionCount": 1,
  "description": "Personal software development workspace",
  "category": "Web",
  "repositoryUrl": "https://github.com/example/foundry",
  "workItemCountsByStatus": {"proposed":1,"open":2,"inProgress":1,"inReview":1,"done":4,"cancelled":0,"rejected":0}
}
```

### Interpretation and errors

Use the existing project categories. Return null for an unconfigured repository. Expose only an authorized repository locator without credentials. Include all seven status counts, even zeroes. Count each visible item in exactly one current status. Eligibility and pending revisions are overlapping indicators, never additional statuses. No embedded work item list or repository access.

Apply the [authorization sequence](../mcp-tools.md#authorization-sequence). Use [catalog errors](../mcp-errors.md) according to visibility. INVALID_INPUT covers invalid arguments. SESSION_REQUIRED covers a missing handle reaching the application. SESSION_INVALID covers unknown or foreign handles. SESSION_EXPIRED and SESSION_ENDED require a recognized context on this authorization. Shared failures include AGENT_DISABLED and EMERGENCY_STOP_ACTIVE when disclosable, RATE_LIMIT_EXCEEDED, SERVICE_TEMPORARILY_UNAVAILABLE and INTERNAL_ERROR. Use RESOURCE_NOT_FOUND for both inaccessible and missing project IDs.

### Acceptance criteria

1. Return all project details and the configured repository URL.
2. An absent repository is null.
3. Empty projects include seven zero counts.
4. Status counts include proposal and historical states.
5. Summary counts agree with Tool 05 for the same evaluation.
6. A blocked Open item contributes to Open but not eligibility.
7. Missing and hidden IDs are indistinguishable.
8. Reject absent or noninteger IDs.
9. Revocation takes effect on the next lookup.
10. Draining permits authorized reads without lease renewal.
