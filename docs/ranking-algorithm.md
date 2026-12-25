# Foundry Ranking Algorithm v1.0

Decision 6 · Approved 2026-12-24 · Product specification, pending implementation

The Owner sees all actionable work across active projects by default. **Agent Eligible** switches to the agent eligibility and aging rules. MCP continues to rank only [agent-eligible work](agent-workspace.md#5-agent-eligibility) across visible projects. Both views use the same score and ordering rules. The ranking favors value, then considers progress through dependencies and a small incentive for simpler work. Agents may choose any eligible item. A capped age bonus cannot guarantee selection. Starvation is an accepted risk even after 90 days. Zero is a valid score and there is no selection threshold.

RankingMode.Owner uses personal eligibility and OwnerAging. Switching to Agent Eligible reevaluates and reorders the backlog using RankingMode.Agent and AgentAging. MCP uses Agent mode within its authorized visibility. Ordinary search filters within a mode preserve scores. Keep configuration C and version 1.0 in both modes. See the [review invariants](design-review.md#94-ranking-algorithm).

## 6.1. Score

Normalize Low, Medium and High to 0, 0.5 and 1 by meaning, independently of enum storage order. Let clamp(x) = min(1, max(0, x)).

| Component | Points |
| --- | --- |
| Effective work item priority | 35 × effective priority |
| Effective urgency | 30 × effective urgency |
| Project priority | 10 × project priority |
| Unblocking impact | 10 × clamp(raw impact / 4) |
| Age | 10 × clamp(eligible seconds / 7,776,000) |
| Difficulty | 5 × (1 − difficulty) |

Sum the six components. Priority inheritance contributes through effective priority. It receives no separate bonus. The score ranges from 0 to 100.

## 6.2. Inheritance

For each item, take the maximum of its own priority and the effective priorities of its participating direct dependents. Compute urgency independently in the same way. Propagate fully through every valid depth of the acyclic graph. Different descendants can supply each maximum.

Open, InProgress and InReview dependents participate, including blocked, manual and incompletely specified work. Skip Proposed, Rejected, Done and Cancelled. Propagation stops at excluded nodes. Apply the same participation filter to impact.

Calculate effective values dynamically without changing owner values. For each uplift list every direct participating dependent whose effective value supplies the maximum, once per item. Return no contributors without uplift. Follow existing item details recursively to trace original sources. Multiple paths to the same source never multiply its value. Avoid enumerating all paths. Owner and Agent modes use the same graph rules, including propagation through manual work. Removing links or completing work can reduce effective values. Age and difficulty never propagate.

## 6.3. Aging

Measure cumulative eligibility independently for Owner and agent work using full UTC event precision. AgentAging is shared across agents. Connection availability, individual grants, capacity, capabilities, session state and individual restrictions do not pause it. Emergency Stop and Maintenance Mode alone pause neither clock. Access restrictions still apply. Apply the following pair separately to each eligibility predicate. Use that view’s elapsed time for both score and uncapped tie-breaking. Use two EligibilityClock values on WorkItem, OwnerAging and AgentAging, with start, pause, resume, reset and elapsed-time calculation. Map them to OwnerEligibleSince and AgentEligibleSince (nullable datetimeoffset), and OwnerAccumulatedEligibleTicks and AgentAccumulatedEligibleTicks (bigint, initially zero, 100 ns per tick). Enforce the [clock invariants](design-review.md#93-domain-model-and-data-integrity). Add elapsed time in the current eligible interval to completed intervals at evaluation time. Count each interval once. Add elapsed ticks before dividing the total by 10,000,000 using nonnegative integer division. Use the resulting whole seconds for scoring and ties. Preserve fractional remainders in storage. For example, 700 ms and 850 ms yield 15,500,000 ticks and one eligible second. Another 450 ms reaches two seconds.

- Start each clock on its own first eligibility. Blocking, archive and leaving Open pause both. Missing agent prerequisites such as required content, repository or enablement pause only agent aging. Enabling delegation never copies Owner time into agent time.
- Resume when eligibility returns, including after release. Edits that preserve eligibility leave the timer running.
- Completion ends accrual. Reopening Done resets eligible time and preserves agent enablement. Cancelled accrues no time. Restoration resets eligible time and disables agent access until the owner enables it again.
- Account for changes affecting multiple items, including project and dependency changes. No periodic updates are needed.

Gain one point per nine eligible days. Cap the bonus at ten after 90 days. Retain uncapped seconds for ties.

## 6.4. Weighted fractional unblocking

For each participating direct dependent d, count its unfinished prerequisites n(d), including the candidate. Each contributes 1 / n(d)². Sum these contributions to obtain raw impact. Indirect dependents affect inheritance only. Count each explicit direct edge once, even when an indirect path also exists. Count every prerequisite other than Done in n(d), including manual, blocked, assigned and review work. Neither ranking mode nor search filters change this denominator.

Each unit earns 2.5 points, capped at four units. Retain uncapped impact for ties. Expose the contribution breakdown. For example, two remaining prerequisites give each candidate 0.625 points from that dependent. Once one finishes, the other earns 2.5 points.

## 6.5. Ordering

Compare sequentially until a difference appears. Original and inherited values have equal standing.

1. Official rounded score, descending.
2. Effective urgency, descending.
3. Effective priority, descending.
4. Official uncapped raw impact rounded to six decimal places, descending.
5. Uncapped eligible seconds, descending.
6. Project priority, descending.
7. Difficulty, ascending.
8. CreatedAt, oldest first.
9. Work item ID, lowest first.

Assign consecutive ranks starting at 1. Never use hidden score digits or randomness to break ties.

## 6.6. Precision and reproducibility

Use one consistent backlog snapshot and one full-precision UTC calculatedAt timestamp per evaluation, retaining up to seven fractional digits without truncation. Resolve eligibility and dependencies using the full relevant graph before filtering the output. Use C# decimal arithmetic in a stable evaluation order. Avoid explicit intermediate rounding.

Round the total once to two decimal places using MidpointRounding.AwayFromZero. Use that result for both display and sorting. Use full internal impact for scoring. Round uncapped impact independently to six places with the same midpoint rule for display and ties. Never compare hidden digits of either official value. Sum direct contributions in ascending dependent ID order and components in the order in section 6.1 using decimal throughout. REST, MCP, Angular and claim history share one backend evaluation engine. Expose components and raw impact to six decimal places, eligible seconds as integers, rank, calculatedAt and algorithmVersion ("1.0"). Rounded components may not sum to the official score.

The backend computes the ranking on demand. REST, MCP and Angular consume the same result. Do not persist a live ranking as authoritative state. Identical inputs, timestamp and version must yield identical results.

### Evaluation and visibility

Freeze one immutable evaluation context with the full UTC instant, version, mode, authorized visibility and individual restrictions. Validate authorization and session where applicable. Resolve visible projects, reconcile expiration consistently and evaluate their complete graphs. Compute eligibility, inherited values, impact and scores. Exclude individual cooldown and cumulative occupancy restrictions, then apply optional filters on original ratings. Sort, number consecutively from one and paginate. Database read order cannot affect results.

Positions and counts are relative to visible matches. Hidden projects have no effect. Switching authorization can change rank while preserving a shared item's score. General capacity, exhausted claim quotas and read-only access do not remove candidates. See [individual exclusions](mcp/work-item-discovery.md#08-get_work_item). Item detail uses the complete visible list after individual exclusions, without search filters.

Pause New Work allows reads and prevents new claims. Immediate suspension, Emergency Stop and disabled agents prevent MCP ranking and claims. Maintenance Mode prevents claims and follows its applicable read policy. None of these modes alone stops intrinsic aging.

Keep multi-page snapshots stable for ten minutes across ordinary changes. Invalidate affected snapshots on any change to authorized visibility, including expansion. Reauthorize each page before returning data. Never silently trim or extend an existing snapshot. Fresh evaluations can reorder items as aging saturates.

### Claim-time history

For each new ordinary agent claim, evaluate the complete eligible backlog visible to the claiming authorization at ClaimedAt immediately before the item leaves Open. Apply expiration and current visibility first. Ignore optional filters, pagination, earlier snapshots and selection rationale. Include direct claims even if the agent never queried the ranking.

Atomically retain only the selected item's consecutive rank, official two-decimal score and algorithm version on the assignment. Use the same consistent pre-transition state as the successful claim. Reevaluate if concurrent changes invalidate that state. Failed claims leave no observation. Replays and confirmations of an existing assignment preserve the original values. A fresh claim after release records a new observation.

These values never feed future evaluations and can differ from an earlier preview. Measure claim latency and contention during implementation. The scoring formula and version remain unchanged.

### Execution strategy

Load compact authorized projections in bounded batches. Reconcile expirations before pure scoring. Use iterative topological ordering and reverse propagation, then accumulate impact by ascending dependent ID. Reject incomplete graphs or cycles with a controlled error, report an integrity anomaly privately to the Owner and never return partial rankings. Reuse intermediate values within one evaluation only. Keep on-demand computation without cross-request caching except pagination snapshots.

After measuring contention, claim-time ranking may count candidates preceding the selected item with the shared comparator instead of sorting. Preserve the full visible evaluation and prove identical ranks first.

## 6.7. Reference cases

Use the [versioned reference vectors](ranking/README.md) and [performance and testing plan](design-review.md#948-performance-and-scalability).

A standalone simulation used 30 fictional items, three projects, two agents, 42 days and 13 snapshots. The weekly schedule was a simulation assumption. These examples are acceptance targets for future production tests.

| Case | Expected result |
| --- | --- |
| High effective priority and urgency, High project, High difficulty, 18 eligible days, direct dependents with 1, 2 and 1 unfinished prerequisites | 35 + 30 + 10 + 5.625 + 2 + 0 = 82.625 → 82.63 |
| Medium work priority, urgency and difficulty, zero impact, project Low at 90 days, Medium at 45, High at 0 | All score 45.00. Oldest eligible time wins. |
| 80 eligible days, 7 active, 14 disabled, 7 active | 94 eligible days, 10 age points |
| Otherwise equal items aged 130 and 100 eligible days | Both get 10 age points. The 130-day item wins. |
| Raw totals 72.504321 and 72.501234 | Both score 72.50. Higher effective urgency wins if different. |
| Reopen a completed prerequisite | Reset its age, block its open dependents and pause their clocks. |

### Dependency reference cases

Arrows point from prerequisite to dependent. With A → B, A → C, B → D, C → D, A → E and F → E, start all items Open with Low ratings for priority and urgency except High priority on D and High urgency on E. Use Medium project priority and difficulty, zero age and ordinary agent eligibility where unblocked.

| Completed items | Expected candidates and raw impact | Expected scores |
| --- | --- | --- |
| None | A 2.25, F 0.25 | A 78.13, F 38.13 |
| F only | A 3 | A 80.00 |
| A only | B 0.25, C 0.25, F 1 | B 43.13, C 43.13, F 40.00 |
| A and B | C 1, F 1 | C 45.00, F 40.00 |

Initially A inherits priority through both B and C from D and urgency directly from E. Making B manual preserves propagation. In a separate chain A → B → C, adding A → C changes raw impact on A from 1 to 1.25 and on B from 1 to 0.25 while all are Open. B is blocked and outside the candidate list. After B completes and A reopens, the explicit A → C link still blocks C.

The later lifecycle decision added Cancelled after the simulation. Include its exclusion in future tests.
