# 8.5.7.7. Workspace overview

Approved design · Implementation pending

## 21. get_workspace_overview

> Orient yourself after starting or resuming a session. Check current work, effective permissions and the first few recoverable items, revisions and ranked candidates. Use the dedicated tools for full results. The overview neither chooses nor reserves work.

Require valid OAuth access, an enabled Contributor, foundry.read and the confidential handle bound to the current authorization. Draining permits this operation. Emergency Stop blocks it. Never echo or log the handle. Examples use synthetic placeholders. Apply lazy expiration before refreshing session activity. Successful reads refresh activity without renewing a lease or claiming work. No request ID is required. Follow the [read retry policy](../mcp-tools.md#855-idempotency-and-retry-policies). No filters, page size, cursor or detail options are accepted.

### Input schema

```json
{
  "type": "object",
  "properties": {"sessionHandle":{"type":"string","minLength":43,"maxLength":43,"pattern":"^[A-Za-z0-9_-]{43}$"}},
  "required": ["sessionHandle"],
  "additionalProperties": false
}
```

### Output schema

```json
{
  "type": "object",
  "oneOf": [
    {"$ref":"#/$defs/Success"},
    {"$ref":"#/$defs/ApplicationError","not":{"required":["agent"]}}
  ],
  "$defs": {
    "Success": {
      "not": {"required":["code"]},
      "type": "object",
      "properties": {
        "agent": {
          "type": "object",
          "required": ["agentId","name"],
          "properties": {"agentId":{"type":"integer"},"name":{"type":"string"}}
        },
        "permissions": {
          "type": "object",
          "required": [
            "canStartSession",
            "canReadProjects",
            "canReadWorkItems",
            "canClaimWorkItems",
            "canClaimRevisions",
            "canProposeWorkItems"
          ],
          "properties": {
            "canStartSession": {"type":"boolean"},
            "canReadProjects": {"type":"boolean"},
            "canReadWorkItems": {"type":"boolean"},
            "canClaimWorkItems": {"type":"boolean"},
            "canClaimRevisions": {"type":"boolean"},
            "canProposeWorkItems": {"type":"boolean"}
          }
        },
        "availability": {
          "type": "object",
          "required": ["restrictions",
            "canStartSession",
            "canReadProjects",
            "canReadWorkItems",
            "canClaimWorkItems",
            "canClaimRevisions",
            "canProposeWorkItems"
          ],
          "properties": {
            "restrictions": {"type":"array","uniqueItems":true,"items":{"type":"string","minLength":1}},
            "canStartSession": {"type":"boolean"},
            "canReadProjects": {"type":"boolean"},
            "canReadWorkItems": {"type":"boolean"},
            "canClaimWorkItems": {"type":"boolean"},
            "canClaimRevisions": {"type":"boolean"},
            "canProposeWorkItems": {"type":"boolean"}
          }
        },
        "session": {
          "type": "object",
          "properties": {
            "sessionId": {"type":"string","format":"uuid"},
            "status": {"enum":["Active","Working"]},
            "effectiveExpiresAt": {"type":"string","format":"date-time"},
            "remainingSeconds": {"type":"integer","minimum":0},
            "expirationConstraint": {"enum":["Inactivity","Authorization"]},
            "canAcceptAssignment": {"type":"boolean"}
          },
          "required": [
            "sessionId",
            "status",
            "effectiveExpiresAt",
            "remainingSeconds",
            "expirationConstraint",
            "canAcceptAssignment"
          ]
        },
        "currentAssignment": {
          "anyOf": [
            {
              "type": "object",
              "properties": {
                "assignmentId": {"type":"integer"},
                "assignmentType": {"enum":["Work","Revision"]},
                "workItemId": {"type":"integer"},
                "projectId": {"type":"integer"},
                "title": {"type":"string"},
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
                "assignmentId",
                "assignmentType",
                "workItemId",
                "projectId",
                "title",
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
        "workspace": {
          "type": "object",
          "properties": {
            "mode": {"enum":["Normal","Draining"]},
            "maintenanceDeadline": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
            "maintenanceRemainingSeconds": {"anyOf":[{"type":"integer","minimum":0},{"type":"null"}]}
          },
          "required": ["mode","maintenanceDeadline","maintenanceRemainingSeconds"],
          "allOf": [
            {
              "if": {"properties":{"mode":{"not":{"const":"Draining"}}}},
              "then": {
                "properties": {"maintenanceDeadline":{"const":null},"maintenanceRemainingSeconds":{"const":null}}
              },
              "else": {
                "properties": {"maintenanceDeadline":{"type":"string"},"maintenanceRemainingSeconds":{"type":"integer"}}
              }
            }
          ]
        },
        "accessibleProjectCount": {"type":"integer","minimum":0},
        "rankedWorkItems": {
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
                  "difficulty": {"enum":["Low","Medium","High"]},
                  "rank": {"type":"integer","minimum":1},
                  "score": {"type":"number","minimum":0,"maximum":100,"multipleOf":0.01}
                },
                "required": ["workItemId","projectId","projectName","type","title","difficulty","rank","score"]
              },
              "maxItems": 5
            },
            "totalCount": {"type":"integer","minimum":0},
            "hasMore": {"type":"boolean"}
          },
          "required": ["items","totalCount","hasMore"]
        },
        "pendingRevisions": {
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
                  "requestedAt": {"type":"string","format":"date-time"},
                  "previousAgent": {
                    "anyOf": [
                      {
                        "type": "object",
                        "properties": {"agentId":{"type":"integer"},"name":{"type":"string"}},
                        "required": ["agentId","name"]
                      },
                      {"type":"null"}
                    ]
                  }
                },
                "required": ["workItemId","projectId","projectName","type","title","requestedAt","previousAgent"]
              },
              "maxItems": 5
            },
            "totalCount": {"type":"integer","minimum":0},
            "hasMore": {"type":"boolean"}
          },
          "required": ["items","totalCount","hasMore"]
        },
        "recoverableWorkItems": {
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
                  "interruptedAt": {"type":"string","format":"date-time"},
                  "interruptionReason": {"type":"string"},
                  "hasCheckpoint": {"type":"boolean"}
                },
                "required": [
                  "workItemId",
                  "projectId",
                  "projectName",
                  "type",
                  "title",
                  "interruptedAt",
                  "interruptionReason",
                  "hasCheckpoint"
                ]
              },
              "maxItems": 5
            },
            "totalCount": {"type":"integer","minimum":0},
            "hasMore": {"type":"boolean"}
          },
          "required": ["items","totalCount","hasMore"]
        },
        "contractVersion": {"type":"string"},
        "rankingAlgorithmVersion": {"type":"string"},
        "serverTime": {"type":"string","format":"date-time"}
      },
      "required": [
        "agent",
        "permissions",
        "availability",
        "session",
        "currentAssignment",
        "workspace",
        "accessibleProjectCount",
        "rankedWorkItems",
        "pendingRevisions",
        "contractVersion",
        "rankingAlgorithmVersion",
        "serverTime"
      ],
      "allOf": [
        {
          "if": {"properties":{"session":{"properties":{"status":{"const":"Active"}}}}},
          "then": {"properties":{"currentAssignment":{"const":null}}},
          "else": {
            "properties": {
              "currentAssignment": {"type":"object"},
              "session": {"properties":{"canAcceptAssignment":{"const":false}}}
            }
          }
        },
        {
          "if": {"properties":{"workspace":{"properties":{"mode":{"const":"Draining"}}}}},
          "then": {"properties":{"availability":{"properties":{"canStartSession":{"const":false},"canClaimWorkItems":{"const":false},"canClaimRevisions":{"const":false},"canProposeWorkItems":{"const":false}}},"session":{"properties":{"canAcceptAssignment":{"const":false}}}}}
        },
        {
          "if": {
            "properties": {
              "availability": {"properties":{"canClaimWorkItems":{"const":false},"canClaimRevisions":{"const":false}}}
            }
          },
          "then": {"properties":{"session":{"properties":{"canAcceptAssignment":{"const":false}}}}}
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
{"sessionHandle":"BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBA"}
```

```json
{
  "agent": {"agentId":3,"name":"ChatGPT Dot"},
  "permissions": {
    "canStartSession": true,
    "canReadProjects": true,
    "canReadWorkItems": true,
    "canClaimWorkItems": true,
    "canClaimRevisions": false,
    "canProposeWorkItems": false
  },
  "availability": {
    "restrictions": [],
    "canStartSession": true,
    "canReadProjects": true,
    "canReadWorkItems": true,
    "canClaimWorkItems": true,
    "canClaimRevisions": false,
    "canProposeWorkItems": false
  },
  "session": {
    "sessionId": "19fbd129-dbf0-44d7-a720-f23d87172129",
    "status": "Active",
    "effectiveExpiresAt": "2026-12-25T00:15:00Z",
    "remainingSeconds": 43200,
    "expirationConstraint": "Inactivity",
    "canAcceptAssignment": true
  },
  "currentAssignment": null,
  "workspace": {"mode":"Normal","maintenanceDeadline":null,"maintenanceRemainingSeconds":null},
  "accessibleProjectCount": 1,
  "rankedWorkItems": {
    "items": [
      {
        "workItemId": 142,
        "projectId": 3,
        "projectName": "Foundry",
        "type": "Bug",
        "title": "Fix expired session redirect",
        "difficulty": "Low",
        "rank": 1,
        "score": 68.5
      }
    ],
    "totalCount": 1,
    "hasMore": false
  },
  "pendingRevisions": {
    "items": [
      {
        "workItemId": 151,
        "projectId": 3,
        "projectName": "Foundry",
        "type": "Bug",
        "title": "Preserve filter state",
        "requestedAt": "2026-12-24T10:05:00Z",
        "previousAgent": {"agentId":4,"name":"Review agent"}
      }
    ],
    "totalCount": 1,
    "hasMore": false
  },
  "recoverableWorkItems": {"items":[],"totalCount":0,"hasMore":false},
  "contractVersion": "1.0.0",
  "rankingAlgorithmVersion": "1.0",
  "serverTime": "2026-12-24T12:15:00Z"
}
```

### One authorized view

Apply the [claim controls](../agent-workspace.md#875-work-item-hoarding-and-claim-abuse) to selection totals and previews exactly as Tools 10–12 do. Evaluate all sections at serverTime with one consistent view after chronological expiration and one activity refresh. Use the [identity and session rules](identity-and-session.md). Never open another session, renew a lease or expose the handle. Return Tool 01 permissions and availability independently of session capacity. Apply [operational restrictions](../mcp-tools.md#operational-availability). Apply [Tool 03 capacity](identity-and-session.md#capacity) to session.canAcceptAssignment. Recompute it after expiry across all grants. A full agent returns false even in an idle session. This does not alter general scope flags, discovery results or authorized queue totals. Never return global capacity figures. This value never determines recovery visibility. A Working session cannot acquire another assignment even when its general claim capability is true. Show null currentAssignment when Active. Otherwise show the compact current assignment with Tool 03 effective deadline and renewal guidance. Use Tool 14 before publishing.

Count all accessible projects as in [Tool 05](project-discovery.md#05-list_projects), including empty projects. Use list_projects to inspect them. Apply the same project access, current eligibility and ordering as the corresponding [selection tools](work-selection.md). Do not invoke separate mutations or expose partial data from different authorization states.

| Section | Contents and next lookup |
| --- | --- |
| rankedWorkItems | First five eligible candidates in unfiltered ranking order. Evaluate at serverTime with rankingAlgorithmVersion. Use get_ranked_work_items for full summaries and pagination. |
| pendingRevisions | First five available requests, oldest first. Readers can inspect them without revise scope. Use list_pending_revisions for request IDs, PRs and guidance. |
| recoverableWorkItems | First five available interruptions of this agent, newest first. Use list_recoverable_work_items for the previous assignment ID, claim type and recovery checks. |

Return exactly min(5, totalCount) rows per included section. Set hasMore when totalCount exceeds the returned length. Return an empty array, zero and false for authorized empty sections. Do not return cursors, descriptions or persistent navigation snapshots. Each dedicated query starts a fresh evaluation. A work item may appear in recovery and another queue. Never sum section totals as a distinct work count.

### Scope and failure handling

Omit the entire recovery property when neither foundry.work nor foundry.revise is granted. With one scope filter to the authorized assignment type before counting or limiting. With both, combine eligible recovery candidates in the shared order. During draining, preserve permitted reads and show maintenance timing. Disable general new session, claim and proposal capabilities. Scope-based recovery visibility remains independent of that temporary restriction.

Apply the [authorization sequence](../mcp-tools.md#authorization-sequence). Use [catalog errors](../mcp-errors.md) according to visibility. INVALID_INPUT covers invalid arguments. SESSION_REQUIRED covers a missing handle reaching the application. SESSION_INVALID covers unknown or foreign handles. SESSION_EXPIRED and SESSION_ENDED require a recognized context on this authorization. Shared failures include AGENT_DISABLED and EMERGENCY_STOP_ACTIVE when disclosable, RATE_LIMIT_EXCEEDED, SERVICE_TEMPORARILY_UNAVAILABLE and INTERNAL_ERROR. If a required lookup fails, fail the overview consistently rather than reporting false zeroes. Recheck access before disclosure. No GitHub operation, automatic recovery or assignment selection occurs.

### Acceptance criteria

1. An idle reader sees rankings and revisions without a recovery key.
2. Work-only grants expose ordinary recovery totals and rows only.
3. Revise-only grants expose revision recovery only.
4. Combined scopes use the common recovery order.
5. Authorized empty recovery returns an empty object-shaped collection.
6. Empty selections disclose zero projects and no candidates.
7. Hidden projects never affect counts or ranks.
8. Precisely five results set hasMore false, six set it true.
9. Compare all previews with dedicated queries at the same instant.
10. Allow the same eligible item in recovery and ranking.
11. Working sessions show current assignment and cannot gain a second slot.
12. An expired lease frees the slot before evaluation.
13. Draining preserves reads and shows the deadline.
14. Revocation or Emergency Stop prevents stale disclosure.
15. Reject filters, cursors and foreign handles.
16. No persistent snapshot, lease renewal or claim is created.
17. A failed lookup cannot masquerade as an empty queue.
18. Match filtered queue totals and previews at the same instant even when aggregate claim quotas are exhausted.
