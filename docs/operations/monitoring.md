# Logging, monitoring and operational maintenance

Approved design (8.9.9). Extend [agent monitoring](../agent-workspace.md#879-anomaly-detection-and-owner-visibility) and existing storage, security and recovery policies. Implementation and hosting validation remain pending.

## Structured diagnostics

Use Microsoft.Extensions.Logging, ILogger<T>, message templates, scopes and native Activity tracing. Emit UTC timestamp, level, category, sanitized message, environment, application version and stable EventId and EventName for defined application events. Include duration, outcome, error code, trace and only relevant internal identifiers where authorized. Allow agent, public session, authorization, project, item, assignment, submission, tool and contract or ranking version references only as needed.

Generate a fresh server correlationId for each applicable REST or MCP attempt and propagate it through layers. Include safe diagnostic references in permitted errors without breaking REST. A logical write retains requestId on identical retries. JSON-RPC id matches a protocol response and traceId links technical operations. No diagnostic identifier grants authority.

| Category | Development | Testing | Validation | Production |
| --- | --- | --- | --- | --- |
| Foundry | Debug | Warning | Information | Information |
| ASP.NET Core | Information | Warning | Warning | Warning |
| EF Core | Information | Warning | Warning | Warning |
| MCP | Debug | Warning | Information | Information |
| OAuth | Information | Warning | Information | Warning |

Keep Trace off ordinarily. Authorize detailed diagnostics temporarily. Use Debug or metrics for reads and expected claim contention, Information for significant transitions, Warning for repeated limits or recoverable anomalies, Error for technical failures and Critical for essential security, integrity or availability failures.

### Confidentiality and resilience

P0 applies to application, framework, provider, CI and evidence outputs. Exclude credentials, connection strings, keys, authorization codes, tokens, cookies, authorization headers, private handles and digests, full query strings, MCP bodies, conversations, source, SQL values and backups. Omit private titles, descriptions, criteria, checkpoint and review text, submissions, repository URLs and administrative reasons. Sanitize exceptions and control characters, bound events, restrict stack traces and disable remote EF sensitive data logging. Exercise synthetic leak markers.

Keep ordinary diagnostics outside SQL in native hosting output. If supported, target rotated files of 5 MB each, 50 MB total, at most 14 days, no public access and optional compression. Require separate approval for an additional sink. Avoid custom file rotation. Follow [retention rules](../agent-workspace.md#retention) for durable records.

Diagnostics, performance statistics and nonessential aggregates are best effort. Commit functional history atomically with state. Reject ordinary administrative changes when mandatory audit cannot be guaranteed. Prioritize revocation and Emergency Stop over telemetry. Use external containment if the block cannot persist. Record and reconcile audit gaps as soon as possible.

## Metrics and alerts

Sample current health on Owner request. Report deployment identity, process start and uptime (distinct from service availability), last successful request, readiness and operating mode. Include active calls, counts, throttles, technical failures, expected rejections, timeouts, mean, approximate P95 and maximum duration. Show working set, managed memory, GC, quota, growth, cleanup and security and recovery status. Mark unavailable values Unknown or N/A. Never infer zero activity from missing observations.

Persist sparse UTC SystemUsageBucket aggregates for 90 days by PeriodStart and Surface (OwnerApi, OAuth, Mcp, Infrastructure). Track RequestCount, SuccessCount, BusinessRejectionCount, ErrorCount, TimeoutCount, TotalDurationMs, MaximumDurationMs, compact DurationHistogram and optional PeakWorkingSetBytes. Use long counters. Reuse McpUsageBucket where sufficient and the existing daily database measurements retained for 365 days. No artificial samples or permanent polling.

Extend MonitoringAlert with application, performance, database, memory, certificates, backup, recovery, deployment, maintenance and logging conditions. Keep one open alert per rule and target, count new evidence only, preserve acknowledgement and resolve measurable conditions automatically where appropriate. Require manual incident decisions where necessary.

| Condition | Warning | Critical |
| --- | --- | --- |
| Working set pressure | Above 190 MB in three distinct samples | Above 220 MB in three distinct samples |
| Database quota | At least 75% | At least 85% |
| Backup age | Over 24 hours | Over 48 hours |
| Database restore drill | Over 30 days | Over 45 days |
| Application recovery drill | Over 90 days | Over 120 days |
| Certificate time left | At most 30 days | At most 14 days |
| Technical failures in 15 minutes, minimum 20 requests | At least 5% | At least 20% |
| Timeouts in 15 minutes | 3 | 10 |
| Deployment failure, essential ring unavailable or environment mismatch | — | Immediate |

Separate memory observations in time. Repeated dashboard reads alone provide no new evidence. Allow bounded administrative tuning of performance and memory thresholds. Preserve existing escalation and enforcement rules. Alerts alone never change agent authority.

## Owner Operations

Provide Overview, Monitoring, Infrastructure, Security & Credentials, Backup & Recovery, Maintenance and Activity Log. Keep all Owner-only without new MCP privileges. Show in-app counts, prominent critical alerts, login reminders, acknowledgements and resolution. A full outage prevents in-app reporting. Lazy checks can detect conditions later than onset.

Compose a paginated Activity Log from existing histories without duplicate permanent events or raw diagnostics. Include sessions, assignments, meaningful checkpoints, deliveries, revisions, proposals, decisions, security and maintenance. Filter by period, project, item, agent, activity type, category, severity and available correlation ID. Order deterministically by timestamp, source type and unique ID.

Derive technical health independently of Operational, Draining, Maintenance or Recovery and independent of Emergency Stop, storage protection and individual restrictions. Essential failure means Unhealthy, material impairment Degraded, insufficient evidence Unknown and confirmed normal operation Healthy. No manual health override. Keep public readiness minimal.

## Maintenance checklist

Calculate overdue, upcoming and completed tasks from durable evidence. No new scheduler.

| Cadence | Work |
| --- | --- |
| Relevant requests and bounded opportunities | Deadlines, operational checks and cleanup |
| Daily | Owner-assisted backup and opportunistic capacity measurement |
| Weekly | Review open alerts and available space |
| Monthly | Restore database, review dependencies and growth |
| Quarterly | Full recovery exercise, agent permissions, settings and limits |
| Compatibility | Recommend review after 90 days, require after 180 or material change |
| Annual | Replace internal certificates using approved advance margins |
| Release or incident | Deployment checks or extraordinary review and recovery verification |

Use existing backup, measurement and administrative evidence first. For distinct reviews or exercises record MaintenanceRecord with Id (Guid), MaintenanceType, PerformedAt and RecordedAt (UTC DateTimeOffset), Outcome, PerformedBy (Owner or System), optional AffectedRecords and DurationMs (long) and sanitized optional Notes. Aggregate routine cleanup outcomes. For significant incidents combine existing alerts, security events, actions and maintenance evidence with a private [incident report](incident-report-template.md). Defer a separate incident entity.

## Monitoring scenarios

| ID | Verification |
| --- | --- |
| OM-01 | Structured events |
| OM-02 | Environment log levels |
| OM-03 | REST correlation |
| OM-04 | MCP correlation |
| OM-05 | Idempotent retry correlation |
| OM-06 | No credentials in logs |
| OM-07 | No private payloads in logs |
| OM-08 | Sanitized exceptions |
| OM-09 | Safe handling of agent-supplied content |
| OM-10 | Diagnostic failure isolation |
| OM-11 | Atomic functional history |
| OM-12 | Security action priority |
| OM-13 | Hourly aggregation |
| OM-14 | P95 calculation |
| OM-15 | Missing observation periods |
| OM-16 | Resource measurement |
| OM-17 | Sustained memory pressure |
| OM-18 | Repeated technical failures |
| OM-19 | Repeated timeouts |
| OM-20 | Maintenance deadlines |
| OM-21 | Alert deduplication |
| OM-22 | Acknowledgement and resolution |
| OM-23 | Health versus operational mode |
| OM-24 | Owner dashboard isolation |
| OM-25 | Activity timeline composition |
| OM-26 | Retention boundaries |
| OM-27 | Diagnostic storage limits |
| OM-28 | Maintenance evidence |
| OM-29 | Alert access during partial outages |
| OM-30 | Documented simulated incident |
