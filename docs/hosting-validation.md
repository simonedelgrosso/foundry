# Foundry hosting validation

Approved design for 8.9.2–8.9.3 under [ADR-010](decisions/010-hosting-strategy-and-infrastructure-constraints.md). Provider fitness has not been demonstrated.

## 8.9.2. Environments and isolation

| Environment | Scope |
| --- | --- |
| Development | Local Angular, API, MCP, OAuth and SQL Server. Use dedicated data, User Secrets and sanitized diagnostics. Keep normal authorization enabled. No automatic public exposure or personal repository access. |
| Testing | xUnit, Moq, disposable SQL Server Testcontainers, WebApplicationFactory, controlled MCP client, synthetic fixtures, controlled time and simulated services. Local and CI suites require no live AI account, paid subscription, personal GitHub credentials, remote hosting or development or production databases. |
| Validation | Representative remote HTTPS API, real OAuth and MCP with test identities and grants, isolated database, synthetic data and private test repository. Allow controlled failure injection only within agreed limits. |
| Production | Persistent private workspace, real Owner, authorized agents and repositories, backups, sanitized operational logs and protected diagnostics. Disable test endpoints, fault injection and automatic synthetic seeding. |
| Demo | Public fictional data in browser memory only. Remain available without the API. Never contact private APIs, start real sessions, use real OAuth or connect to personal repositories. |

Keep databases, credentials, registrations, signing, encryption and Data Protection keys, agent identities, endpoints, repository access and logging configuration separate. Use temporary test keys. Production permits health, configuration, authentication, authorized read, database availability and monitoring checks. Require explicit authorization and a bounded procedure for smoke writes. Exclude destructive tests, resets, incident simulation, integration suites and load tests.

### Remote lifecycle

Use the single hosted site and database sequentially for Validation then Production. Later, provision isolated temporary remote validation when material changes require it, subject to provider terms and cost approval. Assume no additional free accounts. Never repurpose live production for tests.

1. Complete acceptance checks, retain sanitized evidence, revoke test grants, end sessions, disable test identities and confirm absence of personal data.
2. With explicit Owner authorization for transition and any destructive operation, provision a clean production database, fresh keys and secrets. Deploy the approved build, apply authorized migrations and provision the real Owner.
3. Verify authentication, MCP and persistence. Reject former test clients and tokens even on a reused hostname. Authorize real agents separately before personal use.

### Startup and deployment identity

Fail startup on missing essential configuration, database mismatch, recognizable development credentials, unavailable required keys, public HTTP endpoints, enabled test or seed features or incompatible CORS in production. Compare expected environment and installation ID against a database marker (Environment, InstanceId UUID, InitializedAt UTC, ActivationId and ActivatedAt UTC under [8.9.10](operations/provider-migration.md#cutover-procedure)) before normal access. Keep the marker outside MCP and normal Owner UI. Maintain separate credentials and permissions.

For M0.1, follow the [validation database identity procedure](operations/database-migrations.md#initialize-the-validation-database-identity). The local startup check covers the environment, instance and activation IDs before API startup or Owner provisioning.

Expose environment, application version, commit SHA, deployment timestamp, database schema version, MCP contract version and ranking algorithm version to the Owner and authorized diagnostics. Limit public and MCP exposure to existing necessary contract fields.

## 8.9.3. Free hosting compatibility and resource constraints

Recheck [published plan terms](https://www.monsterasp.net/ASP.NET-Freehosting/) before provisioning. Initial baseline is one EU site, 5 GB storage, 256 MB RAM, one 1 GB database, limited traffic, provider hostname, no guarantees, automatic backups, scheduled jobs or SMTP. Request manual HTTPS activation before remote OAuth. Verify permitted use and explicitly accept availability risk before private use.

Verify .NET 10, SQL Server, valid HTTPS, /mcp, Streamable HTTP, JSON, required headers, OAuth discovery including .well-known paths, redirects, candidate OpenIddict, protected secrets, persistent Data Protection and OAuth keys, restore, memory, timeouts and diagnostics. Check SSE when required. Permanent workers, provider scheduling and SMTP are unnecessary.

### Capacity and performance targets

- Measure provider-accounted memory, working set, private memory where available, managed heap, allocations, collections, peaks, growth, idle recovery and process recycling. Experimental targets in MB are 120 idle, 160 normal, 190 sustained and 220 temporary peak. Investigate above 220 against the declared 256 limit. These are measurement targets, not runtime caps.
- Exercise startup, Identity, consent, tool discovery, first EF query, ranking, dependency graphs, concurrency, maximum serialization, dashboard and extended execution. Measure before optimizing projections, tracking, pagination, allocation, bounded caching, serialization, concurrency or runtime settings. Discuss functional changes first.
- Measure actual database quota. Below 60% is healthy. At 60% monitor growth, 75% analyze contributors, 85% plan immediate intervention and 95% automatically block new claims and proposals while preserving closure and recovery where possible. Keep storage protection separate from Emergency Stop. Never purge history automatically to reclaim space.
- Test request sizes 1, 16, 128 and 256 KiB and rejection at 262,145 bytes. Test 256 and 512 KiB responses. Verify proxies, JSON, headers, compression where used, cancellation, redirects, Retry-After and OAuth errors. Retain the approved 5/10/15-second operation budgets and ordinary concurrency limits of four per agent and twelve globally. Review incompatible provider limits explicitly.
- Warm API P95 quality targets (P2) are 500 ms for identity, session and individual project or item reads, 750 ms for project lists and renewal, 1 s for item lists, claim and checkpoint, 1.5 s for submission and 2 s for ranking and overview. Measure API, SQL and client latency separately, excluding model deliberation. Investigate systematic timeouts, failures, unreliable renewals or client cancellations regardless of percentile.
- Probe after 5, 15, 30 and 60 minutes, 4, 12 and 24 hours and 7 days idle. Measure actual restarts. Cold start up to 5 s is ideal, over 5 through 10 acceptable, over 10 through 20 requires client assessment and over 20 critical. Actual client compatibility and restart safety govern acceptance.
- Exercise one, two, three and five isolated agent identities and authorized boundary cases. Target at least three simultaneous agents, preferably five. Controlled identities test capacity separately from interoperability. Run intensive loads locally or on explicitly authorized infrastructure. Restrict free hosting checks to permitted ordinary traffic.

Use the [ranking regression targets](design-review.md#948-performance-and-scalability) alongside the general warm hosting targets. Measure ranking at 500 ms for 1,000 items and 1,500 ms for 10,000, subsequent 20-item pages at 300 ms and claims at 1,000 ms for 1,000 items (P95). Keep the general two-second ranking and overview benchmark and separate operation timeouts. Investigate missed targets before deciding provider suitability.

### Application recycling

HV-06R extends HV-06. In isolation, prepare an authorized session with an active lease, a checkpoint, a successful replayable write and a live multi-page ranking snapshot. Record IDs, deadlines, counters and sanitized observations. Recycle the API process within the original deadlines. Verify protected keys remain usable, authorization and session binding still work, the same assignment and checkpoint remain, the original cursor retains order and expiry, and replay creates no second effect. Verify quotas and operational controls survive. Repeat across expiry and confirm lazy recovery occurs exactly once at the original deadline. Separately restart under Emergency Stop and maintenance restrictions and verify neither resets. Compare persisted project, dependency, aging and history state. Recompute fresh rankings without restoring a live score cache. Planned, no execution evidence yet.

### Hosting scenarios

| ID | Verification |
| --- | --- |
| HV-01 | Runtime compatibility with .NET 10 |
| HV-02 | Application deployment |
| HV-03 | HTTPS activation and certificate validity |
| HV-04 | Hostname configuration |
| HV-05 | SQL Server connectivity |
| HV-06 | Database persistence after restart, including [HV-06R](#application-recycling) |
| HV-07 | Secure secret configuration |
| HV-08 | Data Protection persistence |
| HV-09 | OAuth key persistence |
| HV-10 | MCP endpoint support |
| HV-11 | OAuth discovery paths |
| HV-12 | HTTP header preservation |
| HV-13 | Request size compatibility |
| HV-14 | Response size compatibility |
| HV-15 | Application and provider timeouts |
| HV-16 | Cold starts |
| HV-17 | Extended inactivity |
| HV-18 | Idle memory |
| HV-19 | Memory under load |
| HV-20 | Stability after repeated requests |
| HV-21 | Three simultaneous agents |
| HV-22 | Maximum authorized concurrency |
| HV-23 | Database quota monitoring |
| HV-24 | Backup and export availability |
| HV-25 | Isolated restore |
| HV-26 | Operational state across deployments |
| HV-27 | Abuse control continuity |
| HV-28 | Diagnostic log availability |
| HV-29 | Environment configuration isolation |
| HV-30 | Plan costs, terms and restrictions |

### Provider decision

Record evidence under [validation](validation/README.md) with an ADR-010 reference. Reuse matching MCP observations. Suitable requires all essentials. SuitableWithLimitations requires accepted documented trade-offs. Inconclusive means missing evidence. Unsuitable requires confirmed incompatibility with HTTPS, runtime, required MCP or OAuth behavior, key protection, restart durability, ordinary memory needs, reliable backup and restore, timeout requirements or permitted use. Review slower starts, secondary diagnostics, P95 misses and capacity below five individually.

## Pre-hosting checks

Before the first external deployment and after relevant changes, record both checks in the infrastructure evidence. Block publication on missing evidence or unresolved findings.

- The API defaults to loopback hosts. For validation or production, set the website environment variable `AllowedHosts` to the exact approved API hostname, using semicolons for multiple approved names. Use hostnames without a scheme, port or path. Verify that the intended host reaches the API through the actual proxy and that an unexpected `Host` is rejected. Check forwarded host handling where applicable.
- Run Gitleaks against a complete, non-shallow clone with all available branches and tags and scan full reachable history across refs. Record ref coverage, revision, scanner version and redacted disposition. Investigate matches, revoke or rotate exposed credentials and rescan before deployment. Never publish raw findings. Add ongoing PR secret checks to early CI. They do not replace the historical scan.

The [local preparation record](validation/runs/2026-12-26-local-m01-002.md) covers the host filter tests, patched Identity dependencies and historical scan. Verify the assigned hostname and hosted runtime on the validation site, and refresh the scan for the final candidate.
