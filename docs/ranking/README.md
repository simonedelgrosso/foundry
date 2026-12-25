# Ranking reference vectors

Use these independent fixtures with the [v1.0 specification](../ranking-algorithm.md). Each file identifies its algorithmVersion and contains cases with stable IDs, inputs and expected outputs. Parse decimal numbers directly as decimal. Compare numeric values independently of trailing zeros. Round midpoint values away from zero. Keep the versioned suite stable and add regressions with new IDs.

| Suite | Input and assertion |
| --- | --- |
| [Score](v1.0/score-calculation.json) | Effective ratings and internal raw impact. Assert official two-decimal score. |
| [Inheritance](v1.0/inheritance.json) | Items are [id, status, priority, urgency, agentEnabled]. Assert effective values and direct contributor IDs for the target as sets. |
| [Impact](v1.0/unblocking-impact.json) | One unfinished count per participating direct dependent in ascending ID order. Round uncapped impact and capped points independently to six places. |
| [Aging](v1.0/aging.json) | Non-overlapping eligible intervals since last reset in 100 ns ticks. Sum before truncating to seconds. Compare bonus to six decimals. |
| [Ordering](v1.0/tie-breaking.json) | Synthetic comparator inputs isolate one key at a time. Rows are [id, officialScore, effectiveUrgency, effectivePriority, officialRawImpact, eligibleSeconds, projectPriority, difficulty, createdAt]. Do not recompute scores for this suite. |
| [Combined](v1.0/combined-scenarios.json) | Nodes are all distinct edge endpoints. All are Open except listed Done IDs. Priority and urgency default to Low unless listed High. Project priority and difficulty are Medium. Use zero age, equal creation times, all delegation requirements met and no individual exclusions. Assert ordered [id, score] pairs or reject a cycle without partial output. InvalidGraph describes the expected domain outcome, not a wire error code. |

Edges are [prerequisite, dependent] within one active visible project. Only Done satisfies an edge. Apply full graph rules before candidate filtering. Test reordered inputs as well. These fixtures do not certify production behavior.
