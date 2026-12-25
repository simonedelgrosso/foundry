# MCP validation procedure

Use the separate [30 workflow and concurrency scenarios](workflow-concurrency.md) for transactional races and delivery recovery.

Follow the [approved waves and release criteria](../mcp-client-compatibility.md#8810-validation-strategy-evidence-and-acceptance-criteria). No runs have been recorded yet.

1. Select the client, version, environment, subscription, mode, project profile and target level. Check cost approval, isolated synthetic data, separate credentials and authorization for any external work.
2. Select [scenarios](scenario-catalog.md), gates, criticality and expected observations before execution. Use xUnit and Moq for invariants, SQL Server Testcontainers and WebApplicationFactory for persistence and concurrency, and a controlled MCP client for deterministic protocol tests. Automate schema, authorization, isolation, expiry, retry, limit, error and transition checks where practical.
3. Exercise real registration, consent, binding, instructions, prompts, tool use, background continuity and recovery in the actual client. Verify development end to end on the authorized test repository. Inspect server, database and remote effects independently. No automation quota applies.
4. Save a sanitized [run report](runs/README.md) for each attempt. One run can support multiple scenarios. Never combine unrelated client configurations to qualify a workflow.
5. Update the [matrix](compatibility-matrix.md) and [decision records](decisions/README.md) only from evidence. Reassess after material changes and apply the documented review intervals.

For the [30 hosting checks](../hosting-validation.md#hosting-scenarios), record provider fitness separately from client qualification. Reuse evidence only when the actual conditions match.

Run the [20 key management checks](../agent-workspace.md#key-management-scenarios) with isolated test material only. Record sanitized observations without secrets.

Follow the [recovery scenarios](../operations/README.md#recovery-scenarios) for migration and recovery drills. Record measured recovery times and actual data loss windows.

Use synthetic markers and isolated failures for [monitoring checks](../operations/monitoring.md#monitoring-scenarios). Never attach private incident reports.

Assess [infrastructure gates and release readiness](infrastructure-matrix.md) separately from client capabilities using the same evidence.

Use the separate [30 security scenarios](security-authorization.md) and [GitHub checklist](github-access-checklist.md) for cross-cutting validation. Reuse matching evidence without counting a planned scenario as executed.

## Results

Use NotRun before execution, Passed with verifiable evidence, Failed with observed contrary behavior, Blocked with the missing prerequisite, Inconclusive with a follow-up check, or NotApplicable with justification. Never waive a required gate. Record subcases for partial coverage and keep the parent incomplete until every required condition passes.

## Criticality and repetitions

| Priority | Effect | Consecutive real-client successes |
| --- | --- | --- |
| P0 Critical | Security, isolation or integrity failure blocks operational use of this configuration pending resolution and retest. | 3 |
| P1 Essential | Blocks the level requiring the capability. | 2 |
| P2 Important | Document and explicitly accept limitations only if mandatory gates remain intact. | 1 for a pass |
| P3 Optional | Additional capabilities or optimizations. | 1 if tested |

Pass the entire applicable deterministic suite. Require two complete L3 cycles and, for L4, two autonomous runs of at least two consecutive assignments each. Demonstrate at least one complete cross-agent recovery overall. Runs may overlap when all conditions are observed. Keep prior failures, investigate intermittency and document cause if known, correction, configuration differences, fresh sequence and residual risk. Intermittent P0 failures remain blocking until resolved.
