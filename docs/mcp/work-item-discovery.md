# 8.5.7.3. Work item discovery

Approved design · Implementation pending

## 07. list_work_items

M0.6 only — If selected at the [M0.3 Authentication Compatibility Gate](../decisions/009-mcp-authentication-and-authorization.md#authentication-compatibility-gate), the ADR-009 PAT exception replaces OAuth authentication and identity lookup with the verified PAT grant. All authorization checks still apply.

> Search and filter work items in one accessible project or across all visible projects. Include proposals and past work when checking for duplicates. This read refreshes session activity without claiming work or extending a lease.

Require valid OAuth access, an enabled Contributor, foundry.read and the session ID bound to the current authorization. Draining permits this operation. Emergency Stop blocks it. Examples use synthetic placeholders. Apply lazy expiration before refreshing session activity. Successful reads refresh activity without renewing a lease or claiming work. No request ID is required. Follow the [read retry policy](../mcp-tools.md#855-idempotency-and-retry-policies).

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionId": {"type":"string","format":"uuid"},
    "pageSize": {"type":"integer","minimum":1,"maximum":100,"default":20},
    "cursor": {"type":"string","minLength":1,"maxLength":4096},
    "projectId": {"type":"integer"},
    "types": {"type":"array","items":{"enum":["Task","Bug"]},"minItems":1,"maxItems":50},
    "statuses": {
      "type": "array",
      "items": {"enum":["Proposed","Open","InProgress","InReview","Done","Cancelled","Rejected"]},
      "minItems": 1, "maxItems": 50
    },
    "priorities": {"type":"array","items":{"enum":["Low","Medium","High"]},"minItems":1,"maxItems":50},
    "urgencies": {"type":"array","items":{"enum":["Low","Medium","High"]},"minItems":1,"maxItems":50},
    "difficulties": {"type":"array","items":{"enum":["Low","Medium","High"]},"minItems":1,"maxItems":50},
    "isBlocked": {"type":"boolean"},
    "isEligible": {"type":"boolean"},
    "search": {"type":"string"}
  },
  "required": ["sessionId"],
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
              "descriptionPreview": {"anyOf":[{"type":"string","maxLength":200},{"type":"null"}]},
              "descriptionTruncated": {"type":"boolean"},
              "status": {"enum":["Proposed","Open","InProgress","InReview","Done","Cancelled","Rejected"]},
              "priority": {"anyOf":[{"enum":["Low","Medium","High"]},{"type":"null"}]},
              "urgency": {"anyOf":[{"enum":["Low","Medium","High"]},{"type":"null"}]},
              "difficulty": {"anyOf":[{"enum":["Low","Medium","High"]},{"type":"null"}]},
              "isBlocked": {"type":"boolean"},
              "isEligible": {"type":"boolean"},
              "isAgentEnabled": {"type":"boolean"},
              "hasPendingRevision": {"type":"boolean"},
              "createdAt": {"type":"string","format":"date-time"}
            },
            "required": [
              "workItemId",
              "projectId",
              "projectName",
              "type",
              "title",
              "descriptionPreview",
              "descriptionTruncated",
              "status",
              "priority",
              "urgency",
              "difficulty",
              "isBlocked",
              "isEligible",
              "isAgentEnabled",
              "hasPendingRevision",
              "createdAt"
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
  "sessionId": "19fbd129-dbf0-44d7-a720-f23d87172129",
  "projectId": 3,
  "types": ["Bug","Task"],
  "statuses": ["Open","Proposed","Rejected"],
  "search": "session redirect"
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
      "descriptionPreview": "Retain the requested route after login.",
      "descriptionTruncated": false,
      "status": "Open",
      "priority": "High",
      "urgency": "Medium",
      "difficulty": "Low",
      "isBlocked": false,
      "isEligible": true,
      "isAgentEnabled": true,
      "hasPendingRevision": false,
      "createdAt": "2026-12-24T10:00:00Z"
    }
  ],
  "totalCount": 1,
  "pageSize": 20,
  "hasMore": false,
  "nextCursor": null
}
```

### Query semantics

Use the [query rules](../mcp-tools.md#852-pagination-filtering-and-search). First page defaults to 20 items (1–100). Continue with only the session ID and opaque cursor. Live cursors last 30 minutes. Recheck visibility and invalidate on visibility changes. Return authorized filtered totals before pagination. Empty results use an empty array, zero total, false hasMore and null nextCursor. Combine filters with AND and values in each nonempty enum array with OR. Deduplicate values. Normalize search to 2–200 characters and match all literal terms across fields without regard to case or accents. Order by createdAt descending, then workItemId descending. Do not rank or sort by relevance. Without projectId search every currently authorized active agent-enabled project. Without statuses include all seven states, including rejected proposals and cancelled work. Include disabled items within visible projects for duplicate checks.

Search the full title, description and completion criteria, including text outside the preview. Filter ratings on original values. A proposal suggestion never becomes an actual rating through discovery. Return null where an owner rating is absent and exclude it from filters requiring that rating. Use the stored rating when present.

Compute isBlocked from dependencies and isEligible from ordinary eligibility using the full relevant graph before filtering. The revision queue is separate. hasPendingRevision reflects an unresolved request even while assigned. Snapshot all flags and totals consistently within each request.

Return the first 200 characters at most, setting descriptionTruncated only if text was omitted. Missing descriptions produce null and false. Read the full work item before acting on requirements.

### Errors

Apply the [authorization sequence](../mcp-tools.md#authorization-sequence). Use [catalog errors](../mcp-errors.md) according to visibility. INVALID_INPUT covers invalid arguments. SESSION_REQUIRED covers a missing session ID reaching the application. SESSION_INVALID covers unknown or foreign session IDs. SESSION_EXPIRED and SESSION_ENDED require a recognized context on this authorization. Shared failures include AGENT_DISABLED and EMERGENCY_STOP_ACTIVE when disclosable, RATE_LIMIT_EXCEEDED, SERVICE_TEMPORARILY_UNAVAILABLE and INTERNAL_ERROR. Additional errors include INVALID_PAGE_SIZE, INVALID_SEARCH_TEXT, INVALID_ENUM_VALUE, INVALID_CURSOR, CURSOR_EXPIRED and CURSOR_INVALIDATED. Restart the original query after cursor failure. Explicit hidden and nonexistent project IDs yield the same RESOURCE_NOT_FOUND. A valid query matching nothing succeeds even if filters contradict each other.

### Acceptance criteria

1. Default results span authorized projects and all states.
2. Explicit project selection narrows results.
3. Missing and inaccessible projects are indistinguishable.
4. A reader sees eligible items without gaining claim rights.
5. Proposals remain searchable without promoting suggestions.
6. AND across filters and OR within arrays handle duplicates.
7. Reject empty arrays, numeric enums and unknown fields.
8. False differs from an omitted boolean.
9. Blocked and eligible true yield zero results.
10. Search finds terms across fields and beyond the preview.
11. Verify absent, 200-character and 201-character descriptions.
12. Tied creation times use descending IDs.
13. Reject a cursor combined with filters or page size.
14. Expired and foreign cursors require a fresh query.
15. Access removal excludes rows and totals immediately.
16. Valid reads during draining preserve lease deadlines.

## 08. get_work_item

M0.6 only — If selected at the [M0.3 Authentication Compatibility Gate](../decisions/009-mcp-authentication-and-authorization.md#authentication-compatibility-gate), the ADR-009 PAT exception replaces OAuth authentication and identity lookup with the verified PAT grant. All authorization checks still apply.

Approved design · Implementation pending

> Read the full requirements, dependencies, current coordination state and ranking explanation for one visible item. Check this context before choosing work. Reading does not reserve the item.

Require valid OAuth access, an enabled Contributor, foundry.read and the session ID bound to the current authorization. Draining permits this operation. Emergency Stop blocks it. Examples use synthetic placeholders. Apply lazy expiration before refreshing session activity. Successful reads refresh activity without renewing a lease or claiming work. No request ID is required. Follow the [read retry policy](../mcp-tools.md#855-idempotency-and-retry-policies).

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionId": {"type":"string","format":"uuid"},
    "workItemId": {"type":"integer"}
  },
  "required": ["sessionId","workItemId"],
  "additionalProperties": false
}
```

### Output schema

```json
{
  "type": "object",
  "oneOf": [{"$ref":"#/$defs/Success"},{"$ref":"#/$defs/ApplicationError","not":{"required":["workItemId"]}}],
  "$defs": {
    "Success": {
      "not": {"required":["code"]},
      "type": "object",
      "properties": {
        "workItemId": {"type":"integer"},
        "projectId": {"type":"integer"},
        "projectName": {"type":"string"},
        "type": {"enum":["Task","Bug"]},
        "title": {"type":"string"},
        "projectPriority": {"enum":["Low","Medium","High"]},
        "repositoryUrl": {"anyOf":[{"type":"string","format":"uri"},{"type":"null"}]},
        "description": {"anyOf":[{"type":"string"},{"type":"null"}]},
        "completionCriteria": {"anyOf":[{"type":"string"},{"type":"null"}]},
        "priority": {"anyOf":[{"enum":["Low","Medium","High"]},{"type":"null"}]},
        "effectivePriority": {"anyOf":[{"enum":["Low","Medium","High"]},{"type":"null"}]},
        "urgency": {"anyOf":[{"enum":["Low","Medium","High"]},{"type":"null"}]},
        "effectiveUrgency": {"anyOf":[{"enum":["Low","Medium","High"]},{"type":"null"}]},
        "difficulty": {"anyOf":[{"enum":["Low","Medium","High"]},{"type":"null"}]},
        "status": {"enum":["Proposed","Rejected","Open","InProgress","InReview","Done","Cancelled"]},
        "isAgentEnabled": {"type":"boolean"},
        "isBlocked": {"type":"boolean"},
        "isEligible": {"type":"boolean"},
        "rankingExclusionReasons": {
          "type": "array",
          "uniqueItems": true,
          "items": {"enum": ["ReclaimCooldown", "CumulativeOccupancyLimit"]}
        },
        "ineligibilityReasons": {
          "type": "array",
          "items": {
            "enum": [
              "InvalidRepository",
              "ItemDisabled",
              "NotOpen",
              "Blocked",
              "MissingDescription",
              "MissingCompletionCriteria"
            ]
          }
        },
        "dependencies": {
          "type": "array", "maxItems": 50,
          "items": {
            "type": "object",
            "properties": {
              "workItemId": {"type":"integer"},
              "title": {"type":"string"},
              "status": {"enum":["Proposed","Rejected","Open","InProgress","InReview","Done","Cancelled"]}
            },
            "required": ["workItemId","title","status"]
          }
        },
        "ranking": {
          "anyOf": [
            {
              "type": "object",
              "properties": {
                "rank": {"type":"integer","minimum":1},
                "score": {"type":"number","minimum":0,"maximum":100,"multipleOf":0.01},
                "eligibleSeconds": {"type":"integer","minimum":0},
                "unblockingImpact": {"type":"number","minimum":0},
                "algorithmVersion": {"type":"string"},
                "calculatedAt": {"type":"string","format":"date-time"},
                "points": {
                  "type": "object",
                  "properties": {
                    "priority": {"type":"number","minimum":0},
                    "urgency": {"type":"number","minimum":0},
                    "projectPriority": {"type":"number","minimum":0},
                    "impact": {"type":"number","minimum":0},
                    "age": {"type":"number","minimum":0},
                    "difficulty": {"type":"number","minimum":0}
                  },
                  "required": ["priority","urgency","projectPriority","impact","age","difficulty"]
                },
                "inheritance": {
                  "type": "object",
                  "properties": {
                    "prioritySourceIds": {"type":"array","items":{"type":"integer"}},
                    "urgencySourceIds": {"type":"array","items":{"type":"integer"}}
                  },
                  "required": ["prioritySourceIds","urgencySourceIds"]
                },
                "impactContributions": {
                  "type": "array",
                  "items": {
                    "type": "object",
                    "properties": {
                      "dependentId": {"type":"integer"},
                      "unfinishedPrerequisites": {"type":"integer","minimum":0},
                      "rawImpact": {"type":"number","minimum":0}
                    },
                    "required": ["dependentId","unfinishedPrerequisites","rawImpact"]
                  }
                }
              },
              "required": [
                "rank",
                "score",
                "eligibleSeconds",
                "unblockingImpact",
                "algorithmVersion",
                "calculatedAt",
                "points",
                "inheritance",
                "impactContributions"
              ]
            },
            {"type":"null"}
          ]
        },
        "currentAssignment": {
          "anyOf": [
            {
              "type": "object",
              "properties": {
                "assignmentId": {"type":"integer"},
                "assignmentType": {"enum":["Work","Revision"]},
                "assigneeType": {"enum":["Owner","Agent"]},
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
                "expiresAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "remainingSeconds": {"anyOf":[{"type":"integer","minimum":0},{"type":"null"}]},
                "assignmentRelationship": {"enum":["CurrentSession","SameAgentOtherSession","OtherAgent","Owner"]}
              },
              "required": [
                "assignmentId",
                "assignmentType",
                "assigneeType",
                "agent",
                "claimedAt",
                "expiresAt",
                "remainingSeconds",
                "assignmentRelationship"
              ],
              "allOf": [
                {
                  "if": {"properties":{"assigneeType":{"const":"Owner"}}},
                  "then": {"properties":{"assignmentRelationship":{"const":"Owner"},"agent":{"const":null}}},
                  "else": {"properties":{"assignmentRelationship":{"not":{"const":"Owner"}}}}
                }
              ]
            },
            {"type":"null"}
          ]
        },
        "latestCheckpoint": {
          "anyOf": [
            {
              "type": "object",
              "properties": {
                "checkpointId": {"type":"integer"},
                "assignmentId": {"type":"integer"},
                "checkpointAt": {"type":"string","format":"date-time"},
                "branchName": {"anyOf":[{"type":"string"},{"type":"null"}]},
                "commitSha": {"anyOf":[{"type":"string"},{"type":"null"}]},
                "progressNote": {"anyOf":[{"type":"string"},{"type":"null"}]},
                "codeAvailability": {"enum":["NoCodeChanges","LocalChanges","LocalCommit","RemoteBranch","DraftPullRequest",null]}
              },
              "required": ["checkpointId","assignmentId","checkpointAt","branchName","commitSha","progressNote","codeAvailability"]
            },
            {"type":"null"}
          ]
        },
        "latestSubmission": {
          "anyOf": [
            {
              "type": "object",
              "properties": {
                "submissionId": {"type":"integer"},
                "assignmentId": {"type":"integer"},
                "author": {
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
                "assignmentId",
                "author",
                "pullRequestUrl",
                "commitSha",
                "summary",
                "verificationNotes",
                "submittedAt"
              ]
            },
            {"type":"null"}
          ]
        },
        "pendingRevision": {
          "anyOf": [
            {
              "type": "object",
              "properties": {
                "revisionRequestId": {"type":"integer"},
                "submissionId": {"type":"integer"},
                "message": {"anyOf":[{"type":"string"},{"type":"null"}]},
                "requestedAt": {"type":"string","format":"date-time"},
                "resolvedAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "resubmissionId": {"anyOf":[{"type":"integer"},{"type":"null"}]}
              },
              "required": ["revisionRequestId","submissionId","message","requestedAt","resolvedAt","resubmissionId"]
            },
            {"type":"null"}
          ]
        },
        "createdAt": {"type":"string","format":"date-time"},
        "completedAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
        "cancelledAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
        "serverTime": {"type":"string","format":"date-time"},
        "requirementsVersion": {"type":"integer","minimum":1},
        "openImpediments": {
          "type": "array",
          "items": {
            "type": "object",
            "properties": {
              "impedimentId": {"type":"integer"},
              "assignmentId": {"type":"integer"},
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
              "description": {"type":"string","pattern":"\\S"},
              "reportedAt": {"type":"string","format":"date-time"}
            },
            "required": ["impedimentId","assignmentId","category","type","description","reportedAt"]
          }
        }
      },
      "required": [
        "workItemId",
        "projectId",
        "projectName",
        "type",
        "title",
        "projectPriority",
        "repositoryUrl",
        "description",
        "completionCriteria",
        "priority",
        "effectivePriority",
        "urgency",
        "effectiveUrgency",
        "difficulty",
        "status",
        "isAgentEnabled",
        "isBlocked",
        "isEligible",
        "ineligibilityReasons",
        "rankingExclusionReasons",
        "dependencies",
        "ranking",
        "currentAssignment",
        "latestCheckpoint",
        "latestSubmission",
        "pendingRevision",
        "createdAt",
        "completedAt",
        "cancelledAt",
        "serverTime",
        "requirementsVersion",
        "openImpediments"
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
{"sessionId":"19fbd129-dbf0-44d7-a720-f23d87172129","workItemId":142}
```

```json
{
  "workItemId": 142,
  "projectId": 3,
  "projectName": "Foundry",
  "type": "Bug",
  "title": "Fix expired session redirect",
  "projectPriority": "High",
  "repositoryUrl": "https://github.com/example/foundry",
  "description": "Retain the requested route after login.",
  "completionCriteria": "Return to the requested internal route after authentication.",
  "priority": "Medium",
  "effectivePriority": "High",
  "urgency": "Medium",
  "effectiveUrgency": "Medium",
  "difficulty": "Low",
  "status": "Open",
  "isAgentEnabled": true,
  "isBlocked": false,
  "isEligible": true,
  "ineligibilityReasons": [],
  "rankingExclusionReasons": [],
  "dependencies": [{"workItemId":137,"title":"Handle session expiration","status":"Done"}],
  "ranking": {
    "rank": 1,
    "score": 68.5,
    "eligibleSeconds": 777600,
    "unblockingImpact": 1,
    "algorithmVersion": "1.0",
    "calculatedAt": "2026-12-24T12:15:00.1234567Z",
    "points": {"priority":35,"urgency":15,"projectPriority":10,"impact":2.5,"age":1,"difficulty":5},
    "inheritance": {"prioritySourceIds":[150],"urgencySourceIds":[]},
    "impactContributions": [{"dependentId":150,"unfinishedPrerequisites":1,"rawImpact":1}]
  },
  "currentAssignment": null,
  "latestCheckpoint": null,
  "latestSubmission": null,
  "pendingRevision": null,
  "createdAt": "2026-12-10T10:00:00Z",
  "completedAt": null,
  "cancelledAt": null,
  "serverTime": "2026-12-24T12:15:00Z",
  "requirementsVersion": 7,
  "openImpediments": [
    {
      "impedimentId": 29,
      "assignmentId": 53,
      "category": "AgentSpecific",
      "type": "EnvironmentUnavailable",
      "description": "The browser runtime required for the mandatory redirect check is unavailable.",
      "reportedAt": "2026-12-14T08:00:00Z"
    }
  ]
}
```

### Interpretation

Return openImpediments as an array of currently unresolved [operational reports](../agent-workspace.md#operational-impediments), newest first by reportedAt then descending impedimentId. Use an empty array when none exist. Include both categories for authorized readers. Evaluate whether each obstacle applies to the present environment. Keep these records separate from ineligibilityReasons and dependency blocking.

Return the current positive requirementsVersion for every visible item, even if it is ineligible. Pass it as expectedRequirementsVersion to Tool 13 or 18 after reading the requirements. For a non-null currentAssignment derive assignmentRelationship using [Tool 14](assignment-management.md#14-get_assignment). Test all four relationships and a null assignment. See [requirements concurrency](../mcp-tools.md#requirements-concurrency).

- Resolve the project from the item. Include historical and proposal states. Use full requirements, never excerpts. Missing planning fields and unset owner ratings are null. Never substitute agent suggestions. Return direct prerequisites only, sorted by ID. An unfinished prerequisite blocks work.
- Evaluate [ordinary eligibility](../agent-workspace.md#5-agent-eligibility) after visibility checks. Report every failing condition, with an empty list exactly when eligible. A missing or invalid repository yields InvalidRepository. Hidden projects never produce reasons.
- Always return rankingExclusionReasons with every applicable individual exclusion for the requesting agent (ReclaimCooldown, CumulativeOccupancyLimit), empty when none apply. Keep isEligible and ineligibilityReasons intrinsic. General quotas, capacity and lack of claim scope are not individual exclusions.
- For eligible items with no individual exclusions evaluate the unfiltered visible Agent ranking at full-precision UTC calculatedAt. Otherwise ranking is null. Follow [v1.0](../ranking-algorithm.md) including six scored components and inheritance as a separate explanation. List each direct participating dependent supplying the maximum once per uplift, empty without uplift. Follow visible item details recursively to trace original sources. Never expand all paths in one response. Show every direct impact contribution before saturation. Report components and impact to six decimals, score to two. The example totals 68.50. Never add a separate inheritance bonus.
- Use null when a related record is absent. Return the latest available checkpoint across assignments, latest submission including verification notes and unresolved revision even while claimed. Retain source IDs for attribution. Show the current assignee without a session ID. Owner work has no agent lease. Agent countdown uses serverTime. Use Tool 14 for authority to act. Never fetch GitHub data.

### Errors

Apply the [authorization sequence](../mcp-tools.md#authorization-sequence). Use [catalog errors](../mcp-errors.md) according to visibility. INVALID_INPUT covers invalid arguments. SESSION_REQUIRED covers a missing session ID reaching the application. SESSION_INVALID covers unknown or foreign session IDs. SESSION_EXPIRED and SESSION_ENDED require a recognized context on this authorization. Shared failures include AGENT_DISABLED and EMERGENCY_STOP_ACTIVE when disclosable, RATE_LIMIT_EXCEEDED, SERVICE_TEMPORARILY_UNAVAILABLE and INTERNAL_ERROR. Use RESOURCE_NOT_FOUND for a missing or hidden direct target. Never reveal hidden identifiers, counts, links, session context, credentials or security history.

### Acceptance criteria

1. Resolve the project without a caller-supplied parent.
2. Hide inaccessible targets like missing ones.
3. Return complete long requirements and nullable planning fields.
4. Report simultaneous eligibility failures.
5. Summarize direct prerequisites without recursion.
6. Match the unfiltered visible ranking at the same instant. Verify each individual exclusion and both together produce null ranking while preserving intrinsic eligibility. Verify an empty exclusion array with exhausted general capacity.
7. Verify inherited priority and fractional contribution math.
8. Exclude ineligible items from scoring.
9. Show an active revision and latest submission together.
10. Preserve a previous checkpoint for a successor.
11. Do not leak another session's context.
12. Expired assignments disappear without lease extension.
13. An eligible item can have open reports without being blocked.
14. Resolution removes only the matching report from the current view.
15. Show the latest checkpoint's declared codeAvailability or null if unreported. A missing checkpoint remains null.
16. Include all 50 direct prerequisites at the boundary. Return an explicit size error if a complete detail cannot fit.

## 09. get_work_item_history

Approved design · Implementation pending

> Inspect the authorized timeline of a work item, optionally restricted to event categories. Use this to understand prior attempts, deliveries and owner feedback without changing the item.

Require valid OAuth access, an enabled Contributor, foundry.read and the session ID bound to the current authorization. Draining permits this operation. Emergency Stop blocks it. Examples use synthetic placeholders. Apply lazy expiration before refreshing session activity. Successful reads refresh activity without renewing a lease or claiming work. No request ID is required. Follow the [read retry policy](../mcp-tools.md#855-idempotency-and-retry-policies). First pages accept pageSize (1–100, default 20). Continue with only sessionId and cursor, including when the initial request required a target ID. Apply [cursor and visibility rules](../mcp-tools.md#852-pagination-filtering-and-search) on every page. Return filtered totalCount before pagination. Empty results use [], zero, false and null for items, totalCount, hasMore and nextCursor respectively.

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionId": {"type":"string","format":"uuid"},
    "pageSize": {"type":"integer","minimum":1,"maximum":100,"default":20},
    "cursor": {"type":"string","minLength":1,"maxLength":4096},
    "workItemId": {"type":"integer"},
    "categories": {
      "type": "array",
      "items": {"enum":["StatusTransition","Assignment","Checkpoint","Submission","Revision","Proposal"]},
      "minItems": 1, "maxItems": 50
    }
  },
  "required": ["sessionId"],
  "additionalProperties": false,
  "if": {"required":["cursor"]},
  "then": {"maxProperties":2},
  "else": {"required":["workItemId"]}
}
```

### Output schema

```json
{
  "type": "object",
  "oneOf": [{"$ref":"#/$defs/Success"},{"$ref":"#/$defs/ApplicationError","not":{"required":["items"]}}],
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
              "eventId": {"type":"integer"},
              "occurredAt": {"type":"string","format":"date-time"},
              "actorType": {"enum":["Owner","Agent","System"]},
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
              "category": {"enum":["StatusTransition","Assignment","Checkpoint","Submission","Revision","Proposal"]},
              "details": {"type":"object"}
            },
            "required": ["eventId","occurredAt","actorType","agent","category","details"],
            "oneOf": [
              {
                "properties": {
                  "category": {"const":"StatusTransition"},
                  "details": {
                    "type": "object",
                    "properties": {
                      "previousStatus": {
                        "anyOf": [
                          {"enum":["Proposed","Rejected","Open","InProgress","InReview","Done","Cancelled"]},
                          {"type":"null"}
                        ]
                      },
                      "newStatus": {"enum":["Proposed","Rejected","Open","InProgress","InReview","Done","Cancelled"]},
                      "reason": {"anyOf":[{"type":"string"},{"type":"null"}]}
                    },
                    "required": ["previousStatus","newStatus","reason"]
                  }
                }
              },
              {
                "if": {"properties":{"details":{"properties":{"action":{"const":"ImpedimentResolved"}}}}},
                "then": {"properties":{"actorType":{"const":"Owner"},"agent":{"type":"null"}}},
                "properties": {
                  "category": {"const":"Assignment"},
                  "details": {
                    "type": "object",
                    "properties": {
                      "assignmentId": {"type":"integer"},
                      "assignmentType": {"enum":["Work","Revision"]},
                      "action": {
                        "enum": [
                          "Claimed",
                          "SessionTransferred",
                          "Renewed",
                          "Released",
                          "Expired",
                          "MaximumDurationReached",
                          "AgentSuspended",
                          "DisasterRecovery",
                          "Revoked",
                          "Submitted",
                          "Completed",
                          "Interrupted",
                          "ImpedimentResolved"
                        ]
                      },
                      "reason": {"anyOf":[{"type":"string"},{"type":"null"}]},
                      "impediment": {
                        "type": "object",
                        "properties": {
                          "impedimentId": {"type":"integer"},
                          "assignmentId": {"type":"integer"},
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
                          "description": {"type":"string","pattern":"\\S"},
                          "reportedAt": {"type":"string","format":"date-time"}
                        },
                        "required": ["impedimentId","assignmentId","category","type","description","reportedAt"]
                      },
                      "resolvedImpedimentId": {"type":"integer"}
                    },
                    "required": ["assignmentId","assignmentType","action","reason"],
                    "allOf": [
                      {
                        "if": {"properties":{"action":{"const":"ImpedimentResolved"}}},
                        "then": {"required":["resolvedImpedimentId"]},
                        "else": {"not":{"required":["resolvedImpedimentId"]}}
                      },
                      {"if":{"required":["impediment"]},"then":{"properties":{"action":{"const":"Released"}}}}
                    ]
                  }
                }
              },
              {
                "properties": {
                  "category": {"const":"Checkpoint"},
                  "details": {
                    "type": "object",
                    "properties": {
                      "checkpointId": {"type":"integer"},
                      "assignmentId": {"type":"integer"},
                      "checkpointAt": {"type":"string","format":"date-time"},
                      "branchName": {"anyOf":[{"type":"string"},{"type":"null"}]},
                      "commitSha": {"anyOf":[{"type":"string"},{"type":"null"}]},
                      "progressNote": {"anyOf":[{"type":"string"},{"type":"null"}]},
                      "codeAvailability": {"enum":["NoCodeChanges","LocalChanges","LocalCommit","RemoteBranch","DraftPullRequest",null]}
                    },
                    "required": ["checkpointId","assignmentId","checkpointAt","branchName","commitSha","progressNote","codeAvailability"]
                  }
                }
              },
              {
                "properties": {
                  "category": {"const":"Submission"},
                  "details": {
                    "type": "object",
                    "properties": {
                      "submissionId": {"type":"integer"},
                      "assignmentId": {"type":"integer"},
                      "author": {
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
                      "assignmentId",
                      "author",
                      "pullRequestUrl",
                      "commitSha",
                      "summary",
                      "verificationNotes",
                      "submittedAt"
                    ]
                  }
                }
              },
              {
                "properties": {
                  "category": {"const":"Revision"},
                  "details": {
                    "type": "object",
                    "properties": {
                      "revisionRequestId": {"type":"integer"},
                      "submissionId": {"type":"integer"},
                      "message": {"anyOf":[{"type":"string"},{"type":"null"}]},
                      "requestedAt": {"type":"string","format":"date-time"},
                      "resolvedAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                      "resubmissionId": {"anyOf":[{"type":"integer"},{"type":"null"}]}
                    },
                    "required": ["revisionRequestId","submissionId","message","requestedAt","resolvedAt","resubmissionId"]
                  }
                }
              },
              {
                "properties": {
                  "category": {"const":"Proposal"},
                  "details": {
                    "type": "object",
                    "properties": {
                      "decision": {"enum":["Approved","Rejected"]},
                      "rejectionReason": {"anyOf":[{"type":"string"},{"type":"null"}]},
                      "duplicateOfWorkItemId": {"anyOf":[{"type":"integer"},{"type":"null"}]},
                      "notes": {"anyOf":[{"type":"string"},{"type":"null"}]}
                    },
                    "required": ["decision","rejectionReason","duplicateOfWorkItemId","notes"]
                  }
                }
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
  "sessionId": "19fbd129-dbf0-44d7-a720-f23d87172129",
  "workItemId": 142,
  "categories": ["StatusTransition"]
}
```

```json
{
  "items": [
    {
      "eventId": 901,
      "occurredAt": "2026-12-10T10:00:00Z",
      "actorType": "Owner",
      "agent": null,
      "category": "StatusTransition",
      "details": {"previousStatus":null,"newStatus":"Open","reason":null}
    }
  ],
  "totalCount": 1,
  "pageSize": 20,
  "hasMore": false,
  "nextCursor": null
}
```

### Timeline and disclosure

Under Assignment, expose each SessionTransferred event with assignment ID, type, agent and timestamp. Keep previous and new session IDs in Owner history only. A Released event may include the original impediment with its assignmentId and reportedAt matching the event. Omit it for releases without reports and for all other actions. Owner resolution adds a separate ImpedimentResolved event with resolvedImpedimentId, the original assignment ID and type, actorType Owner, null agent and occurredAt equal to ResolvedAt. Preserve the release event unchanged. Both events obey the same visibility, filter and pagination rules.

Use a live 30-minute cursor bound to the item. Order by occurredAt descending then unique timeline eventId descending, including across categories. Preserve distinct transition and assignment events even at equal timestamps. Use actual effective expiration time. Combine categories by OR, deduplicate values and reject empty arrays. Omission selects all six categories.

Return complete authorized details per event. Creation has null previousStatus. Actor identifies who performed the action, with agent populated only for Agent. Keep submission authors distinct from the current assignee. Use only retained checkpoint data. Revision messages carry Foundry feedback. Reconsideration appears as a transition. Use null for unavailable or private notes and inaccessible duplicate targets. Never include security logs or raw authorization identifiers. Apply disclosure before counts and pagination.

### Errors

Apply the [authorization sequence](../mcp-tools.md#authorization-sequence). Use [catalog errors](../mcp-errors.md) according to visibility. INVALID_INPUT covers invalid arguments. SESSION_REQUIRED covers a missing session ID reaching the application. SESSION_INVALID covers unknown or foreign session IDs. SESSION_EXPIRED and SESSION_ENDED require a recognized context on this authorization. Shared failures include AGENT_DISABLED and EMERGENCY_STOP_ACTIVE when disclosable, RATE_LIMIT_EXCEEDED, SERVICE_TEMPORARILY_UNAVAILABLE and INTERNAL_ERROR. Use RESOURCE_NOT_FOUND for a missing or hidden direct target. Never reveal hidden identifiers, counts, links, session context, credentials or security history. Use INVALID_PAGE_SIZE, INVALID_ENUM_VALUE, INVALID_CURSOR, CURSOR_EXPIRED or CURSOR_INVALIDATED as applicable. Restart the original query after a cursor failure. Recheck access to the parent on continuation.

### Acceptance criteria

1. Require the first-page work item ID.
2. Check all six payload variants and reject category mismatches.
3. Preserve concurrent event order with unique IDs.
4. Filter categories before totals.
5. Represent an initial transition with no prior state.
6. Keep releases, expirations and repeated deliveries distinct.
7. Return full authorized notes and checkpoint fields.
8. Hide inaccessible duplicate links and private notes.
9. Return an empty page for no matching events.
10. Reject mixed continuation arguments.
11. Invalidate navigation after visibility changes.
12. Preserve lease deadlines.
13. Preserve the original release report and one linked owner resolution after repeated resolution attempts.
14. Deny agent resolution and exclude reports and counts after access removal.
15. Each checkpoint event retains its own [code availability](../agent-workspace.md#checkpoint-code-availability), including null for older records.
