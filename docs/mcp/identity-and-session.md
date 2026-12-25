# 8.5.7.1. Identity and session

Handle placement is provisional throughout these contracts. Apply the [confidential session binding gate](../mcp-client-compatibility.md#885-session-handle-confidentiality-and-context-isolation) before publication.

[Tool catalog and shared contracts](../mcp-tools.md) · [Error catalog](../mcp-errors.md) · Contract 1.0.0 draft

## 01. get_agent_identity

Approved design · Implementation and client verification pending

> Returns your authenticated Foundry agent identity, effective permissions, project access mode, authorization expiration, workspace availability and contract versions. Use this tool to understand your capabilities before starting an operational session. No session handle is required. This tool does not create a session, claim work or renew an assignment.

### Access and behavior

Require a valid OAuth access token, current authorization, enabled Contributor and `foundry.read`. Recheck every call. Allow identity lookup during Maintenance Mode, including before session creation. Deny access during Emergency Stop. No session handle or request ID is needed. Derive identity solely from OAuth.

This read may produce authorized diagnostics. It never creates or refreshes an operational session, changes grants, claims work or extends a lease. Apply the [read retry policy](../mcp-tools.md#855-idempotency-and-retry-policies).

### Input schema

The only valid argument object is `{}`.

```json
{"type":"object","properties":{},"additionalProperties":false}
```

### Output schema

Use the [shared time and output conventions](../mcp-tools.md#851-common-contract-conventions). All listed fields are required. Clients tolerate additive fields.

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
      "required": [
        "agent",
        "authorization",
        "permissions",
        "availability",
        "workspace",
        "contractVersion",
        "rankingAlgorithmVersion",
        "serverTime"
      ],
      "properties": {
        "agent": {
          "type": "object",
          "required": ["agentId","name"],
          "properties": {"agentId":{"type":"integer"},"name":{"type":"string"}}
        },
        "authorization": {
          "type": "object",
          "required": ["scopes","projectAccessMode","expiresAt","remainingSeconds"],
          "properties": {
            "scopes": {"type":"array","items":{"type":"string"},"uniqueItems":true,"contains":{"const":"foundry.read"}},
            "projectAccessMode": {"enum":["SelectedProjects","AllEnabledProjects"]},
            "expiresAt": {"type":"string","format":"date-time"},
            "remainingSeconds": {"type":"integer","minimum":0}
          }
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
        "workspace": {
          "type": "object",
          "required": ["mode","maintenanceDeadline","maintenanceRemainingSeconds"],
          "properties": {
            "mode": {"enum":["Normal","Draining","Maintenance"]},
            "maintenanceDeadline": {"type":["string","null"],"format":"date-time"},
            "maintenanceRemainingSeconds": {"type":["integer","null"],"minimum":0}
          },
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
        "contractVersion": {"type":"string"},
        "rankingAlgorithmVersion": {"type":"string"},
        "serverTime": {"type":"string","format":"date-time"}
      },
      "allOf": [
        {
          "if": {"properties":{"workspace":{"properties":{"mode":{"enum":["Draining","Maintenance"]}}}}},
          "then": {"properties":{"availability":{"properties":{"canStartSession":{"const":false},"canClaimWorkItems":{"const":false},"canClaimRevisions":{"const":false},"canProposeWorkItems":{"const":false}}}}}
        },
        {
          "if": {"properties":{"workspace":{"properties":{"mode":{"const":"Maintenance"}}}}},
          "then": {"properties":{"availability":{"properties":{"canReadProjects":{"const":false},"canReadWorkItems":{"const":false}}}}}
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

### Example result

```json
{
  "agent": {"agentId": 3, "name": "ChatGPT Dot"},
  "authorization": {
    "scopes": ["foundry.read", "foundry.revise"],
    "projectAccessMode": "SelectedProjects",
    "expiresAt": "2027-06-22T10:00:00Z",
    "remainingSeconds": 15552000
  },
  "permissions": {
    "canStartSession": true,
    "canReadProjects": true,
    "canReadWorkItems": true,
    "canClaimWorkItems": false,
    "canClaimRevisions": true,
    "canProposeWorkItems": false
  },
  "availability": {
    "restrictions": [],
    "canStartSession": true,
    "canReadProjects": true,
    "canReadWorkItems": true,
    "canClaimWorkItems": false,
    "canClaimRevisions": true,
    "canProposeWorkItems": false
  },
  "workspace": {
    "mode": "Normal",
    "maintenanceDeadline": null,
    "maintenanceRemainingSeconds": null
  },
  "contractVersion": "1.0.0",
  "rankingAlgorithmVersion": "1.0",
  "serverTime": "2026-12-24T10:00:00Z"
}
```

### Interpretation and isolation

Return only the bound agent's ID and name. Exclude role, owner notes, other agents, other grants, access history, secrets, internal identifiers, infrastructure details and project IDs or counts. Use `list_projects` after opening a session. Include only effective Foundry application scopes. Exclude `offline_access` and token lifetimes. Expiration and remaining seconds refer to the absolute authorization deadline measured against server time.

Only Draining returns a UTC deadline and nonnegative remaining seconds. Normal and Maintenance return null for both timing fields. Emergency Stop never produces a success mode.

| Permission | Required scope after access checks |
| --- | --- |
| canStartSession | foundry.read |
| canReadProjects, canReadWorkItems | foundry.read |
| canClaimWorkItems | foundry.work |
| canClaimRevisions | foundry.revise |
| canProposeWorkItems | foundry.propose |

The permissions object reflects scopes independently of operating conditions. The availability object repeats the six flags after applying [operational restrictions](../mcp-tools.md#operational-availability) and lists restrictions. No availability flag may exceed permission. Each operation still checks session, visibility, capacity and resource state. Read permission can coexist with zero accessible projects. Claim permission does not imply available work. Omit assignment-specific capabilities.

### Errors

Reject missing, invalid, expired or revoked credentials at authentication. Missing read scope yields HTTP 403 with the insufficient_scope challenge. Apply protocol validation before execution. Application errors include `INVALID_INPUT` if validation reaches the tool, `AGENT_DISABLED` and `EMERGENCY_STOP_ACTIVE` when disclosable, plus `RATE_LIMIT_EXCEEDED`, `SERVICE_TEMPORARILY_UNAVAILABLE` and `INTERNAL_ERROR`.

### Acceptance criteria

1. A valid authorization resolves its own agent.
2. Lookup succeeds without an operational session.
3. Unexpected properties, including an alternate agent ID, are rejected.
4. A reader cannot claim or propose work.
5. Read plus revise permits revision claims only among work mutations.
6. Empty SelectedProjects succeeds without project disclosure.
7. Draining returns timing and disables starts, claims and proposals. Maintenance clears timing and disables workspace reads too. Permissions stay unchanged.
8. Emergency Stop denies access.
9. Revocation overrides previous success.
10. Disabled agents cannot access identity.
11. Existing session activity stays unchanged.
12. Active lease deadlines stay unchanged.
13. Near expiration, remaining seconds agree with the authorization deadline and server clock.
14. No secrets or owner-private data appear in either response representation.

## 02. start_agent_session

Approved design · Implementation and client verification pending

> Starts a new independent operational session for the authenticated Foundry agent. A session is required to access workspace data and perform work. Optionally provide a descriptive name and purpose. The confidential session handle is returned once and must be retained for subsequent operations. Starting a session does not claim work. Multiple independent sessions are supported.

### Access and input

Require a valid OAuth token, active authorization, enabled Contributor and `foundry.read`. Readers and connections with no selected projects may start sessions. No existing handle is required. Block new sessions during maintenance and Emergency Stop.

```json
{
  "type": "object",
  "required": [
    "requestId"
  ],
  "properties": {
    "requestId": {
      "type": "string",
      "format": "uuid",
      "pattern": "^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-4[0-9a-fA-F]{3}-[89abAB][0-9a-fA-F]{3}-[0-9a-fA-F]{12}$"
    },
    "name": {
      "type": "string",
      "maxLength": 100,
      "pattern": "^[^\\r\\n]*$"
    },
    "purpose": {
      "type": "string",
      "maxLength": 1000
    }
  },
  "additionalProperties": false
}
```

A UUID v4 request ID alone suffices. Encourage a name when the objective is known. Validate raw lengths before trimming outer whitespace. Reject explicit nulls, multiline names and oversized input. Allow multiline purposes. Store omitted or trimmed empty descriptions as null. Never truncate. Both fields are immutable, non-unique and confer no permissions.

For unnamed sessions, the owner UI may show a fallback using start time and a short session ID fragment, extending it on collision. Keep the stored name null and never use the handle for display.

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
      "required": [
        "requestId",
        "replayed",
        "session",
        "sessionHandle",
        "agent",
        "contractVersion",
        "rankingAlgorithmVersion",
        "serverTime"
      ],
      "properties": {
        "requestId": {
          "type": "string",
          "format": "uuid",
          "pattern": "^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-4[0-9a-fA-F]{3}-[89abAB][0-9a-fA-F]{3}-[0-9a-fA-F]{12}$"
        },
        "replayed": {
          "const": false
        },
        "session": {
          "type": "object",
          "required": [
            "sessionId",
            "name",
            "purpose",
            "status",
            "startedAt",
            "lastActivityAt",
            "inactivityExpiresAt",
            "effectiveExpiresAt",
            "expirationConstraint",
            "remainingSeconds"
          ],
          "properties": {
            "sessionId": {
              "type": "string",
              "format": "uuid"
            },
            "name": {
              "type": [
                "string",
                "null"
              ],
              "maxLength": 100
            },
            "purpose": {
              "type": [
                "string",
                "null"
              ],
              "maxLength": 1000
            },
            "status": {
              "const": "Active"
            },
            "startedAt": {
              "type": "string",
              "format": "date-time"
            },
            "lastActivityAt": {
              "type": "string",
              "format": "date-time"
            },
            "inactivityExpiresAt": {
              "type": "string",
              "format": "date-time"
            },
            "effectiveExpiresAt": {
              "type": "string",
              "format": "date-time"
            },
            "expirationConstraint": {
              "enum": [
                "Inactivity",
                "Authorization"
              ]
            },
            "remainingSeconds": {
              "type": "integer",
              "minimum": 0
            }
          }
        },
        "sessionHandle": {
          "type": "string",
          "minLength": 43,
          "maxLength": 43,
          "pattern": "^[A-Za-z0-9_-]{43}$"
        },
        "agent": {
          "type": "object",
          "required": [
            "agentId",
            "name"
          ],
          "properties": {
            "agentId": {
              "type": "integer"
            },
            "name": {
              "type": "string"
            }
          }
        },
        "contractVersion": {
          "type": "string"
        },
        "rankingAlgorithmVersion": {
          "type": "string"
        },
        "serverTime": {
          "type": "string",
          "format": "date-time"
        }
      }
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

### Example request and structured result

```json
{
  "requestId": "b473e816-53a4-4aeb-9671-595a816db009",
  "name": "Foundry backend development",
  "purpose": "Select an eligible backend work item and prepare a draft pull request."
}
```

The repeated A characters below are a synthetic placeholder.

```json
{
  "requestId": "b473e816-53a4-4aeb-9671-595a816db009",
  "replayed": false,
  "session": {
    "sessionId": "19fbd129-dbf0-44d7-a720-f23d87172129",
    "name": "Foundry backend development",
    "purpose": "Select an eligible backend work item and prepare a draft pull request.",
    "status": "Active",
    "startedAt": "2026-12-24T10:00:00Z",
    "lastActivityAt": "2026-12-24T10:00:00Z",
    "inactivityExpiresAt": "2026-12-24T22:00:00Z",
    "effectiveExpiresAt": "2026-12-24T22:00:00Z",
    "expirationConstraint": "Inactivity",
    "remainingSeconds": 43200
  },
  "sessionHandle": "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA",
  "agent": {
    "agentId": 3,
    "name": "ChatGPT Dot"
  },
  "contractVersion": "1.0.0",
  "rankingAlgorithmVersion": "1.0",
  "serverTime": "2026-12-24T10:00:00Z"
}
```

### Execution and timing

1. Check authentication, agent, authorization and scope. Validate and normalize input and resolve idempotency before admitting new sessions.
2. Check workspace availability. Serialize fresh admission by AgentId, apply lazy expiration across grants and enforce [session capacity](../agent-workspace.md#872-concurrent-session-limits) atomically with creation. At or above the limit return AGENT_SESSION_LIMIT_REACHED. Otherwise generate an independent UUID and confidential handle. Initialize both activity timestamps to the same UTC second.
3. Commit the session, handle digest and successful request record atomically. Return the bound agent's ID and name, versions and initial Active session. Creation never selects a project, ranks, claims, recovers work or opens a PR.

Inactivity expires 12 hours after last activity. Effective expiry is the earlier of inactivity and authorization expiry. Set `expirationConstraint` to Authorization on ties or earlier authorization expiry, otherwise Inactivity. Return nonnegative whole seconds until effective expiry relative to server time. For example, an authorization ending two hours after creation limits the session to 7,200 seconds.

Distinct request IDs support concurrent sessions even with identical descriptions or another active assignment. Opening a session grants no additional [agent-wide capacity](../agent-workspace.md#873-agent-wide-assignment-capacity).

### Handle delivery and replay

Generate 256 random bits as specified in [session identity](../agent-workspace.md#833-session-identity-and-context). Encode as 43 case-sensitive unpadded Base64URL characters without a prefix. Persist only the SHA-256 digest. Deliver the handle once in structured content only. Text may confirm creation and refer to the structured result. Never echo the handle there or in logs.

Verify structured access, private retention, user visibility, transcript and log exposure, subsequent calls and conversation isolation with actual clients in the spike. Delivery compatibility remains unverified.

Apply the [shared retry policy](../mcp-tools.md#855-idempotency-and-retry-policies). Serialize competing requests. A completed duplicate returns SESSION_HANDLE_UNRECOVERABLE. Success always has replayed false. A lost handle requires a fresh request ID. Previous sessions and assignments keep their deadlines.

### Errors

Transport authentication and insufficient scope rules apply. See the [catalog](../mcp-errors.md) for INVALID_INPUT, REQUEST_ID_REQUIRED, REQUEST_ID_REUSED, REQUEST_IN_PROGRESS, SESSION_HANDLE_UNRECOVERABLE, AGENT_SESSION_LIMIT_REACHED, MAINTENANCE_MODE_ACTIVE, AGENT_DISABLED, EMERGENCY_STOP_ACTIVE, RATE_LIMIT_EXCEEDED, SERVICE_TEMPORARILY_UNAVAILABLE and INTERNAL_ERROR. Respect disclosure restrictions.

### Acceptance criteria

1. Minimal valid input creates an Active session without an assignment.
2. Provided descriptions are normalized and saved.
3. Missing descriptions are null.
4. Whitespace-only descriptions normalize to null.
5. Reject names over 100 characters.
6. Reject purposes over 1,000 characters.
7. Reject multiline names.
8. Reject missing or invalid request IDs.
9. Reject caller-supplied agent IDs.
10. Readers can start sessions.
11. Empty project selections permit creation.
12. Two sessions for one agent keep independent contexts.
13. Concurrent identical requests create one session.
14. Completed retries cannot retrieve the handle.
15. Changed input under the same ID conflicts.
16. Near authorization expiry, effective time is capped accordingly.
17. Only the handle digest persists.
18. Diagnostics and companion text omit the handle.
19. Maintenance blocks new sessions.
20. Emergency Stop denies access.
21. Transaction failure leaves no partial session.
22. Creation processes expired prior sessions lazily.
23. With default settings admit five sessions across grants, including readers, disconnected clients and lost handles. Deny a sixth without disclosing capacity or sibling details.
24. Race two distinct requests for the last slot across grants. Admit exactly one and leave other agents unaffected.
25. At capacity a completed duplicate still returns SESSION_HANDLE_UNRECOVERABLE and consumes no slot. Changed input still conflicts.
26. Count neither expired nor terminated sessions. Reuse a slot exactly at the effective expiry deadline.
27. Reduce five active sessions to a limit of two. Preserve existing sessions and work. Allow a fresh start at one active session or after a sufficient increase without renewed consent.
28. Serialize admission with closure, owner termination, revocation and limit changes. Never evict a sibling or bypass capacity after handle loss.

## 03. get_current_session

Approved design · Implementation pending

> Returns the current operational session, its remaining lifetime, workspace availability and a summary of the active assignment, if any. Use this tool to verify your operational context, check lease deadlines and determine whether renewal is recommended. A successful call refreshes session activity but does not renew the assignment lease.

Require valid OAuth access, an enabled Contributor, foundry.read and the confidential handle bound to the current authorization. Draining permits this operation. Emergency Stop blocks it. Never echo or log the handle. Examples use synthetic placeholders. Apply lazy expiration before refreshing session activity. Successful reads refresh activity without renewing a lease or claiming work. No request ID is required. Follow the [read retry policy](../mcp-tools.md#855-idempotency-and-retry-policies). Accept only the handle. No alternate session lookup or history expansion is available.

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
    {"$ref":"#/$defs/ApplicationError","not":{"required":["session"]}}
  ],
  "$defs": {
    "Success": {
      "not": {"required":["code"]},
      "type": "object",
      "properties": {
        "session": {
          "type": "object",
          "properties": {
            "sessionId": {"type":"string","format":"uuid"},
            "name": {"anyOf":[{"type":"string"},{"type":"null"}]},
            "purpose": {"anyOf":[{"type":"string"},{"type":"null"}]},
            "status": {"enum":["Active","Working"]},
            "startedAt": {"type":"string","format":"date-time"},
            "previousActivityAt": {"type":"string","format":"date-time"},
            "lastActivityAt": {"type":"string","format":"date-time"},
            "inactivityExpiresAt": {"type":"string","format":"date-time"},
            "effectiveExpiresAt": {"type":"string","format":"date-time"},
            "expirationConstraint": {"enum":["Inactivity","Authorization"]},
            "remainingSeconds": {"type":"integer","minimum":0},
            "canAcceptAssignment": {"type":"boolean"}
          },
          "required": [
            "sessionId",
            "name",
            "purpose",
            "status",
            "startedAt",
            "previousActivityAt",
            "lastActivityAt",
            "inactivityExpiresAt",
            "effectiveExpiresAt",
            "expirationConstraint",
            "remainingSeconds",
            "canAcceptAssignment"
          ]
        },
        "agent": {
          "type": "object",
          "properties": {"agentId":{"type":"integer"},"name":{"type":"string"}},
          "required": ["agentId","name"]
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
                "projectName": {"type":"string"},
                "title": {"type":"string"},
                "claimedAt": {"type":"string","format":"date-time"},
                "lastRenewedAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "expiresAt": {"type":"string","format":"date-time"},
                "remainingSeconds": {"type":"integer","minimum":0},
                "effectiveExpiresAt": {"type":"string","format":"date-time"},
                "effectiveRemainingSeconds": {"type":"integer","minimum":0},
                "expirationConstraint": {"enum":["Authorization","Session","Maintenance","AssignmentLifetime","Lease"]},
                "recommendedRenewalAt": {"type":"string","format":"date-time"},
                "absoluteExpiresAt": {"type":"string","format":"date-time"},
                "absoluteRemainingSeconds": {"type":"integer","minimum":0},
                "renewalAvailableAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]},
                "canRenew": {"type":"boolean"},
                "renewalRecommended": {"type":"boolean"},
                "hasCheckpoint": {"type":"boolean"},
                "lastCheckpointAt": {"anyOf":[{"type":"string","format":"date-time"},{"type":"null"}]}
              },
              "required": [
                "assignmentId",
                "assignmentType",
                "workItemId",
                "projectId",
                "projectName",
                "title",
                "claimedAt",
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
                "renewalRecommended",
                "hasCheckpoint",
                "lastCheckpointAt"
              ],
              "allOf": [
                {
                  "if": {"properties":{"hasCheckpoint":{"const":false}}},
                  "then": {"properties":{"lastCheckpointAt":{"const":null}}},
                  "else": {"properties":{"lastCheckpointAt":{"type":"string"}}}
                }
              ]
            },
            {"type":"null"}
          ]
        },
        "lastInterruption": {
          "anyOf": [
            {
              "type": "object",
              "properties": {
                "assignmentId": {"type":"integer"},
                "assignmentType": {"enum":["Work","Revision"]},
                "workItemId": {"type":"integer"},
                "endedAt": {"type":"string","format":"date-time"},
                "endReason": {"enum":["Expired","MaximumDurationReached","Revoked"]},
                "hasCheckpoint": {"type":"boolean"}
              },
              "required": ["assignmentId","assignmentType","workItemId","endedAt","endReason","hasCheckpoint"]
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
        "contractVersion": {"type":"string"},
        "rankingAlgorithmVersion": {"type":"string"},
        "serverTime": {"type":"string","format":"date-time"}
      },
      "required": [
        "session",
        "agent",
        "currentAssignment",
        "workspace",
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
  "session": {
    "sessionId": "19fbd129-dbf0-44d7-a720-f23d87172129",
    "name": "Backend development",
    "purpose": null,
    "status": "Working",
    "startedAt": "2026-12-24T10:00:00Z",
    "previousActivityAt": "2026-12-24T12:00:00Z",
    "lastActivityAt": "2026-12-24T12:15:00Z",
    "inactivityExpiresAt": "2026-12-25T00:15:00Z",
    "effectiveExpiresAt": "2026-12-25T00:15:00Z",
    "expirationConstraint": "Inactivity",
    "remainingSeconds": 43200,
    "canAcceptAssignment": false
  },
  "agent": {"agentId":3,"name":"ChatGPT Dot"},
  "currentAssignment": {
    "assignmentId": 58,
    "assignmentType": "Work",
    "workItemId": 142,
    "projectId": 3,
    "projectName": "Foundry",
    "title": "Fix expired session redirect",
    "claimedAt": "2026-12-24T10:30:00Z",
    "lastRenewedAt": "2026-12-24T11:30:00Z",
    "expiresAt": "2026-12-24T15:30:00Z",
    "remainingSeconds": 11700,
    "effectiveExpiresAt": "2026-12-24T14:00:00Z",
    "effectiveRemainingSeconds": 6300,
    "expirationConstraint": "Maintenance",
    "recommendedRenewalAt": "2026-12-24T12:30:00Z",
    "absoluteExpiresAt": "2026-12-25T10:30:00Z",
    "absoluteRemainingSeconds": 80100,
    "renewalAvailableAt": "2026-12-24T11:45:00Z",
    "canRenew": true,
    "renewalRecommended": false,
    "hasCheckpoint": true,
    "lastCheckpointAt": "2026-12-24T12:00:00Z"
  },
  "lastInterruption": null,
  "workspace": {"mode":"Draining","maintenanceDeadline":"2026-12-24T14:00:00Z","maintenanceRemainingSeconds":6300},
  "contractVersion": "1.0.0",
  "rankingAlgorithmVersion": "1.0",
  "serverTime": "2026-12-24T12:15:00Z"
}
```

### Capacity

session.canAcceptAssignment is true exactly when the session is Active, the workspace is Normal, new work is not paused, the caller has foundry.work or foundry.revise, and the agent has an available assignment slot across all grants after expiration processing. It describes immediate capacity for at least one type. It guarantees neither visible candidates nor a successful claim. Use the same rule for Tool 21. Check that a reader, a busy session and a draining workspace each return false and an idle authorized worker in Normal mode returns true only with spare agent capacity. Never include numeric capacity or sibling details.

### State and time

Use one UTC instant. Authenticate, verify the handle binding and process elapsed deadlines in chronological order before updating activity. Reject ended sessions. Resolve the current assignment and capture previousActivityAt from the prior LastActivityAt without a new persistent field. Update LastActivityAt and return a coherent post-call view. Preserve name and purpose. No polling is required.

- Session expiry follows Tool 02. Use the earlier of updated activity plus 12 hours and authorization expiry, with Authorization winning ties. Normal workspace timing fields are null. Draining includes its deadline and remaining seconds.
- Working requires a current assignment. Active requires null. Include only identifiers, title, timing and checkpoint indicators. Exclude requirements, dependencies, score, checkpoint content, revisions and PR details.
- Lease expiresAt and remainingSeconds describe the nominal lease. Effective expiry is the earliest of lease, assignment lifetime, session effective expiry and any draining deadline. Tie precedence is Authorization, Session (inactivity), Maintenance, AssignmentLifetime, Lease. Compute all countdowns from serverTime, floored at zero. Earlier revocation remains possible.
- Recommend renewal one hour after last renewal or claim if never renewed. Apply the [assignment lifetime rules](../agent-workspace.md#874-assignment-duration-and-renewal-limits). Set renewalRecommended at or after that instant only if canRenew is true. Checkpoints and reads never reset it. Reuse this convention in lease summaries.
- Only current-assignment checkpoints count. With none, return false and null. Otherwise use the latest timestamp.

### Interruption and errors

A lease expiring during a valid session frees the slot and returns Active with null currentAssignment. Return lastInterruption only for the latest assignment in this session if involuntarily interrupted and still visible. Omit the field for revoked resource visibility. Otherwise use null while working, before any assignment, or after submission or voluntary release. A new claim supersedes prior interruptions. No acknowledgement or automatic recovery occurs. Revoked signals no invitation to resume. Check list_recoverable_work_items and obtain a fresh claim before resuming eligible work.

Apply the [authorization sequence](../mcp-tools.md#authorization-sequence). Use [catalog errors](../mcp-errors.md) according to visibility. INVALID_INPUT covers invalid arguments. SESSION_REQUIRED covers a missing handle reaching the application. SESSION_INVALID covers unknown or foreign handles. SESSION_EXPIRED and SESSION_ENDED require a recognized context on this authorization. Shared failures include AGENT_DISABLED and EMERGENCY_STOP_ACTIVE when disclosable, RATE_LIMIT_EXCEEDED, SERVICE_TEMPORARILY_UNAVAILABLE and INTERNAL_ERROR. An expired assignment alone does not produce ASSIGNMENT_EXPIRED here.

### Acceptance criteria

1. An idle valid session returns Active.
2. An assigned session returns Working.
3. A revision retains its assignment type.
4. Reject a missing handle.
5. Unknown handles yield SESSION_INVALID.
6. Foreign handles yield the same error.
7. Expired sessions yield SESSION_EXPIRED.
8. Recognized closed sessions yield SESSION_ENDED.
9. Success refreshes activity.
10. Return the actual prior activity timestamp.
11. At exactly 12 hours reject without reactivation.
12. Preserve a live lease deadline.
13. An expired lease leaves a valid session Active.
14. Show an authorized interruption after expiry.
15. At the one-hour threshold recommend renewal.
16. Report the latest checkpoint time.
17. Exclude prior assignment checkpoints.
18. Allow reads during draining.
19. Earlier maintenance limits effective work time.
20. Authorization caps both effective deadlines.
21. Hide inaccessible interruption data.
22. Deny Emergency Stop.
23. Never return the handle.

## 04. end_agent_session

Approved design · Implementation pending

> Close your current operational session after submitting or releasing its assignment. This invalidates the handle and preserves history. Reuse the same request ID to confirm an uncertain close. Closing does not revoke OAuth access.

Require valid OAuth access, an enabled Contributor, foundry.read and the confidential handle bound to the current authorization. Draining permits this operation. Emergency Stop blocks it. Never echo or log the handle. Examples use synthetic placeholders. Require a UUID v4 request ID. No caller-supplied reason, implicit release or force flag is supported.

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionHandle": {"type":"string","minLength":43,"maxLength":43,"pattern":"^[A-Za-z0-9_-]{43}$"},
    "requestId": {
      "type": "string",
      "format": "uuid",
      "pattern": "^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-4[0-9a-fA-F]{3}-[89abAB][0-9a-fA-F]{3}-[0-9a-fA-F]{12}$"
    }
  },
  "required": ["sessionHandle","requestId"],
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
        "requestId": {"type":"string","format":"uuid"},
        "replayed": {"type":"boolean"},
        "sessionId": {"type":"string","format":"uuid"},
        "status": {"const":"Ended"},
        "endedAt": {"type":"string","format":"date-time"},
        "endReason": {"const":"Completed"},
        "serverTime": {"type":"string","format":"date-time"}
      },
      "required": ["requestId","replayed","sessionId","status","endedAt","endReason","serverTime"]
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
  "requestId": "454a7b06-7820-4623-bac1-4bd5f43393c9"
}
```

```json
{
  "requestId": "454a7b06-7820-4623-bac1-4bd5f43393c9",
  "replayed": false,
  "sessionId": "19fbd129-dbf0-44d7-a720-f23d87172129",
  "status": "Ended",
  "endedAt": "2026-12-24T12:15:00Z",
  "endReason": "Completed",
  "serverTime": "2026-12-24T12:15:00Z"
}
```

### Execution, replay and errors

Check current authorization and binding. Recognize an authorized identical close retry under the [replay policy](../mcp-tools.md#855-idempotency-and-retry-policies) before rejecting the terminated context. Preserve the original session ID, end time and reason with replayed true and fresh serverTime. Retain only the protected evidence needed to verify the retry. Never accept a session ID as proof or restore a handle.

For a new close, apply lazy expiration first. Reject an already ended session. Serialize against claims and termination. Reject active work or revision assignments with SESSION_HAS_ACTIVE_ASSIGNMENT. Submit or release first. A checkpoint is optional. Atomically set EndedAt and Completed, invalidate the context and record the successful write once. Preserve history, sibling sessions and the grant.

Apply the [authorization sequence](../mcp-tools.md#authorization-sequence). Use [catalog errors](../mcp-errors.md) according to visibility. INVALID_INPUT covers invalid arguments. SESSION_REQUIRED covers a missing handle reaching the application. SESSION_INVALID covers unknown or foreign handles. SESSION_EXPIRED and SESSION_ENDED require a recognized context on this authorization. Shared failures include AGENT_DISABLED and EMERGENCY_STOP_ACTIVE when disclosable, RATE_LIMIT_EXCEEDED, SERVICE_TEMPORARILY_UNAVAILABLE and INTERNAL_ERROR. Write errors include REQUEST_ID_REQUIRED, REQUEST_ID_REUSED and REQUEST_IN_PROGRESS. A new ID against a voluntarily closed session yields SESSION_ENDED. Never overwrite an earlier involuntary end reason.

### Acceptance criteria

1. Close an idle reader during normal operation or draining.
2. Reject both assignment types without changing a live lease.
3. An expired lease is recovered before close.
4. An expired session retains its expiry reason.
5. Concurrent claim and close cannot strand work.
6. Identical retries preserve one closure and timestamp.
7. Different IDs cannot close an ended session again.
8. Reject foreign handles and revoked grants even on replay.
9. Preserve other sessions and OAuth access.
10. Rollback leaves no partial closure or success record.
