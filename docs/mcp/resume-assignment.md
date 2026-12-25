# Foundry MCP — Assignment resumption

## 22. resume_assignment

Approved design · M0.4 harness only · Excluded from M0.6 · Implementation scheduled for M6

Explicitly continue a live assignment of the same authenticated agent in the calling session. Read Tool 14 first. Never invoke automatically after a conflict.

### Input schema

```json
{
  "type": "object",
  "properties": {
    "sessionId": {
      "type": "string",
      "format": "uuid"
    },
    "requestId": {
      "type": "string",
      "format": "uuid",
      "pattern": "^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-4[0-9a-fA-F]{3}-[89abAB][0-9a-fA-F]{3}-[0-9a-fA-F]{12}$"
    },
    "assignmentId": {
      "type": "integer",
      "minimum": 1
    },
    "expectedAssignmentVersion": {
      "type": "integer",
      "minimum": 1
    },
    "reason": {
      "type": "string",
      "minLength": 1,
      "maxLength": 2000,
      "pattern": "\\S"
    }
  },
  "required": [
    "sessionId",
    "requestId",
    "assignmentId",
    "expectedAssignmentVersion"
  ],
  "additionalProperties": false
}
```

### Result schema

```json
{
  "type": "object",
  "oneOf": [
    {
      "$ref": "#/$defs/Success"
    },
    {
      "$ref": "#/$defs/ApplicationError",
      "not": {
        "required": [
          "assignmentId"
        ]
      }
    }
  ],
  "$defs": {
    "Success": {
      "type": "object",
      "properties": {
        "requestId": {
          "type": "string",
          "format": "uuid"
        },
        "replayed": {
          "type": "boolean"
        },
        "assignmentId": {
          "type": "integer",
          "minimum": 1
        },
        "assignmentVersion": {
          "type": "integer",
          "minimum": 1
        },
        "transferredAt": {
          "type": "string",
          "format": "date-time"
        },
        "expiresAt": {
          "type": "string",
          "format": "date-time"
        },
        "canAct": {
          "type": "boolean"
        },
        "requirementsChangedSinceClaim": {
          "type": "boolean"
        },
        "serverTime": {
          "type": "string",
          "format": "date-time"
        }
      },
      "required": [
        "requestId",
        "replayed",
        "assignmentId",
        "assignmentVersion",
        "transferredAt",
        "expiresAt",
        "canAct",
        "requirementsChangedSinceClaim",
        "serverTime"
      ],
      "additionalProperties": false
    },
    "ApplicationError": {
      "type": "object",
      "properties": {
        "code": {
          "type": "string",
          "pattern": "^[A-Z][A-Z0-9_]*$"
        },
        "message": {
          "type": "string",
          "minLength": 1
        },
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
        "retryable": {
          "type": "boolean"
        },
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
        "suggestedTools": {
          "type": "array",
          "items": {
            "type": "string",
            "minLength": 1
          },
          "maxItems": 3,
          "uniqueItems": true
        },
        "retryAfterSeconds": {
          "type": [
            "integer",
            "null"
          ],
          "minimum": 0
        },
        "details": {
          "type": [
            "object",
            "null"
          ]
        },
        "correlationId": {
          "type": "string",
          "minLength": 1
        }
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

### Example request

```json
{
  "sessionId": "f038cc44-33f2-4c70-8b05-ca13db731291",
  "requestId": "19fbd129-dbf0-44d7-a720-f23d87172129",
  "assignmentId": 58,
  "expectedAssignmentVersion": 1,
  "reason": "Continue from the latest checkpoint in this session."
}
```

### Example result

```json
{
  "requestId": "19fbd129-dbf0-44d7-a720-f23d87172129",
  "replayed": false,
  "assignmentId": 58,
  "assignmentVersion": 2,
  "transferredAt": "2026-12-25T10:30:00Z",
  "expiresAt": "2026-12-25T13:00:00Z",
  "canAct": true,
  "requirementsChangedSinceClaim": false,
  "serverTime": "2026-12-25T10:30:00Z"
}
```

### Authorization and transaction

Follow [ADR-011](../decisions/011-agent-owned-assignments.md) and [shared precedence](../mcp-tools.md#authorization-sequence). Require foundry.read and the stored assignment type's foundry.work or foundry.revise. The caller sessionId is the destination. Never accept a caller-supplied AgentId or source grant. Trim the optional reason. Keep it in Owner history.

1. Reauthorize the target session and visible assignment. Reject Owner work and other agents. Check the replay record scoped by authorization, destination session and request ID, including assignment ID, expected version and normalized reason in the fingerprint. Replay only an authorized success. Preserve its version, transferredAt and nominal expiresAt. Recompute serverTime, requirementsChangedSinceClaim and canAct. Return canAct false after any later transfer or closure. Never transfer again on replay.
2. For fresh requests serialize both sessions, affected grants, agent and assignment with competing writes. Reconcile elapsed deadlines and revocations. Require an unexpired, active InProgress assignment and a live, distinct, idle destination with sufficient project access. Recheck all mutable authority at commit. A source already interrupted follows normal recovery. Never move a closed assignment.
3. Compare expectedAssignmentVersion atomically. Move the current session, increment once, append one history entry and commit the receipt together. Preserve both immutable session-to-grant links for Owner audit. Source becomes Active (idle), destination Working. Update destination activity under normal rules. Never end the source session merely for transferring. Preserve assignment ID, original session, claim time, checkpoint history, revision link, requirements baseline, rank observation, nominal lease, lifetime, renewal history, agent occupancy and claim quotas. No status transition, age reset or new acquisition. Recalculate effective expiry under destination constraints. Read Tool 14 before acting.
4. Treat resume as coordinated continuation. Require a deliberate user or task mandate. Apply normal authenticated write throttling, no cleanup reserve. Never auto-resume, ping-pong between sessions or retry a stale intention. Stop the previous worker where possible. Reconcile branch, diff and existing PR before publishing.

### Errors

Use [catalog errors](../mcp-errors.md). Hidden and nonexistent targets give RESOURCE_NOT_FOUND. Other agents or Owner work give ASSIGNMENT_NOT_OWNED. A stale version gives ASSIGNMENT_CONTEXT_CHANGED before checking busy status. A different busy destination gives SESSION_HAS_ACTIVE_ASSIGNMENT. A fresh request for the already current session gives WORK_ITEM_STATE_CHANGED. Apply ordinary assignment expiry, revocation and closure errors. Reused request IDs with changed input conflict. A failed transfer leaves no partial change.

### Acceptance criteria

1. Move live Work and Revision assignments with the correct scopes. Preserve deadlines, capacity and history.
2. Reject a different agent, hidden target, insufficient grant, expired source or busy destination.
3. Race two destinations on the same version. Only one commits.
4. Reject stale renewal, checkpoint, release and submission even after A → B → A.
5. Replay a successful transfer after a later transfer without restoring authority or duplicating history.
6. Roll back ownership and version when history insertion fails. Closing the old session after a successful transfer leaves the moved work intact.
