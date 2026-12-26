# Agent workflow and concurrency validation

All 30 scenarios are planned. Use the [run procedure](README.md) and [workflow decisions](../design-review.md#95-agent-workflow-and-concurrency). Count these separately from client compatibility scenarios.

Use isolated SQL Server Testcontainers with independent request scopes, a controlled UTC clock and barriers before competing writes. Test both commit orders where applicable, without timing sleeps. Start with authorized sessions, eligible synthetic work and available capacity unless overridden. For delivery use a fake GitHub adapter in the test harness or an explicitly authorized test repository. Never publish to a real project for these tests.

Inspect responses and persisted state after each run. Assert exact counts for sessions, assignments, history, quota use, replay records and submissions. Check aging, capacity and deadlines. Failed commands leave no partial writes. Distinguish legitimate expiration reconciliation from attempted mutations. Record sanitized evidence without tokens.

| ID | Setup and action | Expected observation |
| --- | --- | --- |
| WF-01 | Start three sessions with four of five slots used. | One creation, five active sessions. |
| WF-02 | Race starts across two authorizations of one agent with one slot left. | One winner across grants. |
| WF-03 | Start at the inactivity deadline of the fifth idle session. | Expire it once at the deadline and reuse its slot. |
| WF-04 | Race idle session closure and a claim. | Closure first prevents acquisition. Claim first prevents ordinary closure while assigned. |
| WF-05 | Two agents claim one Open item. | One active assignment and one rank observation. |
| WF-06 | Two sessions of one agent claim the same revision. | One revision assignment, no ordinary rank. |
| WF-07 | One session claims two items with agent capacity two. | One success, other item unchanged. |
| WF-08 | Two sessions claim different items at agent capacity one. | One success and one acquisition charged. |
| WF-09 | Different agents claim independent items in separate projects. | Both succeed without a workspace-wide claim lock. |
| WF-10 | Race Owner and agent claims on the same item. | First valid transition wins without implicit preemption. |
| WF-11 | Renew one tick before ordinary expiry with lifetime available. | Renewal succeeds within all caps. |
| WF-12 | Renew exactly at expiry. | Refuse renewal, close once at the deadline. |
| WF-13 | Trigger simultaneous lazy recovery from two reads. | One expiration event, one released slot, aging resumes once when eligible. |
| WF-14 | Submit at ordinary lease expiry. | No submission. Recover ordinary work to Open. |
| WF-15 | Let a revision reach equal lifetime and lease deadlines. | Lifetime wins. Restore the original pending review once. |
| WF-16 | Race checkpoint and release. | Preserve only a checkpoint committed before closure. |
| WF-17 | Race submission and release. | Exactly one terminal outcome and corresponding item transition. |
| WF-18 | Race different deliveries for one assignment. | One receipt, one submission, conflicting delivery refused. |
| WF-19 | Edit criteria after claim, checkpoint, renew and submit stale version. | Signal drift, allow checkpoint and renewal, reject stale delivery. Reread and submit current version with fresh ID. |
| WF-20 | Revoke assignment while renewal runs. | Revocation leaves no live lease even if renewal committed first. |
| WF-21 | Archive a project during a claim. | No live assignment remains after archive. Restore without reviving work. |
| WF-22 | Add an unfinished prerequisite with confirmation during development. | Preserve assignment, increment version, allow refreshed submission, prevent completion. |
| WF-23 | Change ratings during work, then disable item access. | Ratings preserve assignment and version. Disablement recovers it and prevents further writes. |
| WF-24 | Lose a claim response and replay after release under valid authority. | Original acquisition returned with canAct false, no second charge. |
| WF-25 | Lose renewal and checkpoint responses. Retry each original ID. | One extension effect and one checkpoint. |
| WF-26 | Lose submission response, edit requirements and replay exact request. | Original authorized receipt survives version change without duplicate history. |
| WF-27 | Lose GitHub response after draft creation. | Inspect branch and existing PR before retry. Reuse matching draft. |
| WF-28 | Expire lease between draft creation and submission. | Preserve GitHub work, refuse stale submission and reconcile under fresh authority. |
| WF-29 | Force a transient rollback twice before a successful third attempt. Repeat with three failures. | Revalidate each attempt. One committed result or clean failure, never a fourth attempt. |
| WF-30 | Interrupt acknowledgement after commit and make outcome uncertain. | No blind retry. Resolve via authorized replay or current state before further action. |

## Assignment transfer subcases

Repeat for Work and Revision under [ADR-011](../decisions/011-agent-owned-assignments.md). These are planned checks.

- Race A → B and A → C at version 1. Exactly one commits and records one transfer. Replay its request without a second event, claim charge, lease renewal or occupancy reset.
- Move B → A. Reject delayed version 1 writes from A at version 3, including renew, checkpoint, release and submit. Preserve all prior checkpoints and attribution.
- Race transfer with source closure or revocation. If recovery wins, refuse transfer. If transfer wins, closing the old session cannot release the moved assignment. Recheck any revocation affecting the target.
- Reject occupied targets, another agent and insufficient target access. Verify unchanged assignment state and history after rejection.
- Transfer from grant A to independently authorized grant B of the same agent. After commit revoke only A. Verify B retains its assignment, deadline and version, A loses access and Owner history still resolves both grants. Revoke B and verify normal recovery exactly once.
- After release or submission immediately read Active with no assignment. Resume another eligible assignment into that session. Replay the earlier receipt and verify the new assignment remains Working. Race a competing acquisition and permit at most one winner.
