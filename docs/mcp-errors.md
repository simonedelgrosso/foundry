# Foundry — MCP application errors

Sections 8.5.4 and 8.5.5 approved on 2026-12-24 · Planned functionality

See the [shared error contract](mcp-tools.md#854-error-handling-and-recovery). Codes and enum values are stable, versioned contract elements. Messages may change. Codes are extensible strings. Categories and recovery actions are closed enums under the [compatibility policy](mcp-tools.md#856-contract-versioning-and-compatibility). The 22 approved tool designs use this extensible catalog.

## Error catalog

Retry means repeating the identical request. Recovery may require a different operation. A retryable failure still requires safe replay under the [retry policy](mcp-tools.md#855-idempotency-and-retry-policies).

| Code | Category | Recovery action | Retryable |
| --- | --- | --- | --- |
| `INVALID_INPUT` | Validation | CorrectInput | No |
| `INVALID_ENUM_VALUE` | Validation | CorrectInput | No |
| `INVALID_PAGE_SIZE` | Validation | CorrectInput | No |
| `INVALID_SEARCH_TEXT` | Validation | CorrectInput | No |
| `INVALID_PULL_REQUEST_URL` | Validation | CorrectInput | No |
| `INVALID_COMMIT_SHA` | Validation | CorrectInput | No |
| `INSUFFICIENT_SCOPE` | Authorization | ContactOwner | No |
| `AGENT_NEW_WORK_PAUSED` | BusinessRule | Stop | No |
| `STORAGE_PROTECTION_ACTIVE` | BusinessRule | Stop | No |
| `AGENT_SUSPENDED` | Authorization | Stop | No |
| `AGENT_DISABLED` | Authorization | Stop | No |
| `EMERGENCY_STOP_ACTIVE` | Authorization | Stop | No |
| `RESOURCE_NOT_FOUND` | NotFound | Stop | No |
| `SESSION_REQUIRED` | Session | StartNewSession | No |
| `SESSION_INVALID` | Session | StartNewSession | No |
| `SESSION_EXPIRED` | Session | StartNewSession | No |
| `SESSION_ENDED` | Session | StartNewSession | No |
| `SESSION_HAS_ACTIVE_ASSIGNMENT` | Session | CompleteCurrentAssignment | No |
| `AGENT_CAPACITY_REACHED` | BusinessRule | Stop | No |
| `AGENT_SESSION_LIMIT_REACHED` | BusinessRule | Stop | No |
| `WORK_ITEM_ALREADY_CLAIMED` | Conflict | SelectAnotherWorkItem | No |
| `REVISION_ALREADY_CLAIMED` | Conflict | SelectAnotherWorkItem | No |
| `WORK_ITEM_STATE_CHANGED` | Conflict | RefreshContext | No |
| `WORK_ITEM_REQUIREMENTS_CHANGED` | Conflict | RefreshContext | No |
| `REVISION_NO_LONGER_PENDING` | Conflict | RefreshContext | No |
| `ASSIGNMENT_RELEASED` | Conflict | RefreshContext | No |
| `WORK_ITEM_NOT_ELIGIBLE` | BusinessRule | RefreshContext | No |
| `WORK_ITEM_BLOCKED` | BusinessRule | SelectAnotherWorkItem | No |
| `ASSIGNMENT_EXPIRED` | BusinessRule | RecoverWork | No |
| `ASSIGNMENT_RENEWAL_LIMIT_REACHED` | BusinessRule | RefreshContext | No |
| `ASSIGNMENT_RENEWAL_TOO_EARLY` | RateLimit | WaitAndRetry | Yes |
| `ASSIGNMENT_REVOKED` | BusinessRule | Stop | No |
| `ASSIGNMENT_NOT_OWNED` | BusinessRule | Stop | No |
| `INVALID_CURSOR` | Pagination | RestartQuery | No |
| `CURSOR_EXPIRED` | Pagination | RestartQuery | No |
| `SNAPSHOT_EXPIRED` | Pagination | RestartQuery | No |
| `CURSOR_INVALIDATED` | Pagination | RestartQuery | No |
| `WORK_ITEM_RECLAIM_COOLDOWN` | BusinessRule | SelectAnotherWorkItem | No |
| `WORK_ITEM_OCCUPANCY_LIMIT_REACHED` | BusinessRule | SelectAnotherWorkItem | No |
| `AGENT_CLAIM_RATE_LIMIT_REACHED` | RateLimit | WaitAndRetry | Yes |
| `RESPONSE_SIZE_LIMIT_EXCEEDED` | BusinessRule | ContactOwner | No |
| `RANKING_SNAPSHOT_LIMIT_REACHED` | RateLimit | WaitAndRetry | Yes |
| `CHECKPOINT_RATE_LIMIT_REACHED` | RateLimit | WaitAndRetry | Yes |
| `OPERATION_TIMEOUT` | Internal | WaitAndRetry | Only when safe |
| `RATE_LIMIT_EXCEEDED` | RateLimit | WaitAndRetry | Yes |
| `PROPOSAL_RATE_LIMIT_REACHED` | RateLimit | WaitAndRetry | Yes |
| `PENDING_PROPOSAL_LIMIT_REACHED` | BusinessRule | Stop | No |
| `PROJECT_PROPOSAL_LIMIT_REACHED` | BusinessRule | Stop | No |
| `SERVICE_TEMPORARILY_UNAVAILABLE` | Internal | WaitAndRetry | Only when safe |
| `INTERNAL_ERROR` | Internal | Stop | No |
| `REQUEST_ID_REQUIRED` | Validation | CorrectInput | No |
| `REQUEST_ID_REUSED` | Conflict | CorrectInput | No |
| `REQUEST_IN_PROGRESS` | Conflict | WaitAndRetry | Yes |
| `ASSIGNMENT_CONTEXT_CHANGED` | Conflict | RefreshContext | No |
| `MAINTENANCE_MODE_ACTIVE` | BusinessRule | Stop | No |

## Agent restrictions

Follow the [tool matrix](mcp-tools.md#individual-agent-restrictions). When disclosable, use AGENT_NEW_WORK_PAUSED for prohibited fresh starts, claims and proposals. Finish or release existing work. AGENT_SUSPENDED stops all protected activity. Preserve authentication and confidentiality precedence. Never reveal private reasons, incident details or administrative history. Neither error permits automatic retry.

## Resource controls

Apply [resource limits](agent-workspace.md#878-resource-consumption-limits). Oversized HTTP requests receive 413 before tool execution. Use INVALID_INPUT for excessive field lengths. When an individual result cannot fit, use RESPONSE_SIZE_LIMIT_EXCEEDED without partial data. For RANKING_SNAPSHOT_LIMIT_REACHED estimate retryAfterSeconds until capacity is available without disclosing usage. For CHECKPOINT_RATE_LIMIT_REACHED return the wait until both windows permit creation. On OPERATION_TIMEOUT permit bounded retry only when safe, including authorized replay with unchanged parameters for uncertain writes. Transport timeouts follow transport recovery rules.

## Proposal limits

For fresh Tool 20 requests apply [proposal limits](agent-workspace.md#877-work-item-proposal-limits). PENDING_PROPOSAL_LIMIT_REACHED covers the agent or workspace total. PROJECT_PROPOSAL_LIMIT_REACHED covers the agent-project pair or shared project total. Both stop affected proposals only, with null retryAfterSeconds. Do not disclose counts, configured limits, other agents, hidden projects or grants.

For PROPOSAL_RATE_LIMIT_REACHED return positive retryAfterSeconds until both rolling windows allow admission. Account for reductions by waiting for enough creations to leave each window. Respect bounded retry guidance and abandon the current attempt if waiting is impractical.

## Request throttling

For [application budget or concurrency refusal](agent-workspace.md#876-mcp-rate-limiting) use RATE_LIMIT_EXCEEDED with a mandatory positive retryAfterSeconds. Return the longest applicable wait without counts, identities, budget details or the limiting layer. HTTP throttling before tool execution uses 429 and Retry-After. Follow the [shared retry policy](mcp-tools.md#855-idempotency-and-retry-policies). Claim quotas and premature renewals retain their specific errors after admission.

## Claim controls

For Tools 13 and 18 apply [claim controls](agent-workspace.md#875-work-item-hoarding-and-claim-abuse) to authorized new acquisitions. For cooldown or insufficient occupancy suggest selecting another item without automatic retries. For a full claim window set retryAfterSeconds to the delay until both quotas allow admission. Do not expose counts, sibling activity or authorization details.

## Renewal limits

Tool 15 applies [assignment lifetime rules](agent-workspace.md#874-assignment-duration-and-renewal-limits) after authorized replay checks. At expiry use ASSIGNMENT_EXPIRED. For a live capped lease return ASSIGNMENT_RENEWAL_LIMIT_REACHED and suggest get_assignment. Otherwise a premature renewal returns ASSIGNMENT_RENEWAL_TOO_EARLY with retryAfterSeconds until eligibility. Preserve the active lease and interval on both refusals.

## Session capacity

Tool 02 rejects fresh starts at or above the [session limit](agent-workspace.md#872-concurrent-session-limits) after authorized replay checks. Return AGENT_SESSION_LIMIT_REACHED without counts, limits or sibling information. Set details and retryAfterSeconds to null. Stop automatic starts. Existing sessions remain usable. Wait for capacity, end an accessible idle session or contact the owner.

## Agent capacity

Tools 13 and 18 return AGENT_CAPACITY_REACHED for a new claim when the session is free but the [agent limit](agent-workspace.md#873-agent-wide-assignment-capacity) is reached or exceeded. A busy session seeking another item receives SESSION_HAS_ACTIVE_ASSIGNMENT first. Apply both checks only after visibility and replay checks. Suggest get_current_session. Set details and retryAfterSeconds to null. Stop claim attempts without preventing permitted reads or operations on existing assignments. Do not disclose counts, limits or other assignments.

## Requirements conflict

For a visible ordinary claim, revision claim or submission with stale expectedRequirementsVersion, return WORK_ITEM_REQUIREMENTS_CHANGED. Suggest get_work_item, with no automatic retry. Review the current requirements before issuing a new intention. Apply [authorization precedence](mcp-tools.md#authorization-sequence) before disclosing the conflict.

## Maintenance

For `MAINTENANCE_MODE_ACTIVE`, suggest `get_agent_identity` when permitted. Explain which operation is blocked. Include `maintenanceDeadline` and `maintenanceRemainingSeconds` during Draining only. Never infer a reopening time in Maintenance. Set `retryAfterSeconds` to null. The draining deadline does not guarantee reopening. Do not retry automatically.

## Request identity and replay

A missing write ID produces `REQUEST_ID_REQUIRED`. For `REQUEST_ID_REUSED`, review intent before generating a new ID. For `REQUEST_IN_PROGRESS`, wait and retry unchanged. For `ASSIGNMENT_CONTEXT_CHANGED` stop all writes and publication. Inspect get_assignment and the current workspace. Never retry with a newer version or resume automatically. Check visibility and agent ownership before disclosing a context conflict.

## Recovery actions

| Action | Recommended behavior |
| --- | --- |
| CorrectInput | Correct the invalid fields before sending a new request. |
| RefreshContext | Read the current resource or assignment before deciding how to proceed. |
| RestartQuery | Discard the cursor and repeat the initial query with the original filters. |
| StartNewSession | Start a new operational session under a valid authorization. Check for recoverable work if relevant. |
| SelectAnotherWorkItem | Refresh the ranking or revision queue and choose another available candidate. |
| RecoverWork | Stop acting on the expired assignment. Check recoverable work and current availability. Resume only after a fresh successful claim. |
| CompleteCurrentAssignment | Finish or voluntarily release the current assignment before claiming another. |
| WaitAndRetry | Honor the delay and retry only if safe. |
| ContactOwner | Seek an owner decision or permission change. |
| Stop | Stop the affected operation immediately. Emergency Stop applies across the workspace. |

Actions are advisory and grant no permissions. Agent instructions should discourage identical retries after non-retryable failures. Abandon a recovery path after three consecutive equivalent failures without progress. Choose other work for an isolated issue or involve the owner when necessary. This guidance is separate from server limits. Revocation and Emergency Stop require immediate cessation of affected operations.

## Disclosure and diagnostics

- Only distinguish expiry or closure for a recognized handle bound to the current authorization. Unknown and foreign session IDs both yield `SESSION_INVALID`. A foreign cursor yields `INVALID_CURSOR`.
- Check visibility before revealing specific assignment, project or work item errors. For missing and hidden resources use `RESOURCE_NOT_FOUND`, message "The requested resource was not found.", empty suggestions and null details. Keep every other observable error field equivalent.
- Report disabled agents or Emergency Stop only when authentication and disclosure rules permit. A rejected transport authorization may prevent any application result.
- Expose only controlled messages, validation constraints, authorized IDs and state, and a diagnostic correlation ID. Validation details may include an `errors` array of field names and messages without echoing sensitive values.
- Exclude stack traces, .NET exceptions, SQL, internal paths, configuration secrets, tokens, hidden projects and private grants from all error representations. Use the correlation ID for owner diagnostics in protected, sanitized server logs.
