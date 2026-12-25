# Infrastructure cost register

Planning baseline, 2026-12-25. Target zero incremental monthly infrastructure cost. No purchase, renewal or upgrade authorized. Check actual terms, taxes, currency, quotas and account eligibility before relying on any price. Keep private billing and account details outside Git.

| Service and provider | Purpose and environment | Category | Initial and recurring cost | Limits and exit |
| --- | --- | --- | --- | --- |
| GitHub repository, Pages and Actions | Source, demo, frontend and CI | Unknown actual incremental usage, target Free or Included | EUR 0 target, verify quotas | Mirror Git, move static build and reproduce CI locally |
| MonsterASP.NET Free | Validation first, candidate private API and SQL | Free | USD 0 monthly | One site, 256 MB RAM, 5 GB files, one 1 GB database, limited traffic, manual HTTPS activation request, no automatic backups or guarantees. Validate terms for intended use. See [migration](provider-migration.md). |
| MonsterASP.NET Premium Single | First alternative to evaluate if needed | AdditionalRecurringCost | USD 23.40 first year billed annually, then USD 2.50/month equivalent (USD 30/year) | Recheck actual limits, backup and transfer conditions. No automatic purchase. |
| MonsterASP.NET Premium Multi | Comparison only | AdditionalRecurringCost | USD 83.40 first year billed annually, then USD 8.50/month equivalent (USD 102/year) | Reassess actual need or migrate |
| OpenIddict, internal certificates and default HTTPS hostname | OAuth and protection, all environments | Unknown pending spike | EUR 0 target | Reassess library, provider and key custody |
| Owner backup storage | Independent encrypted recovery copies | Unknown pending inventory | EUR 0 target from existing resources | Transfer verified archives to independent storage |
| AI clients and execution environments | Development and validation | Unknown per configuration | Record separately from infrastructure | Qualify another client independently |

Published [hosting prices](https://www.monsterasp.net/) and [free plan limits](https://www.monsterasp.net/ASP.NET-Freehosting/) checked on the baseline date. Other targets are unverified. No custom domain or external monitoring budget initially. Provider backups never replace independent recovery.

Record service, provider, plan, purpose, environment, category, currency, initial charge, recurring amount, billing period, renewal price, quota, verification date, official reference and exit path per change. Distinguish existing subscriptions from incremental costs, including AdditionalOneTimeCost and UsageBased. Review every 90 days, before activation or upgrades, preferably before significant renewal and immediately on quota breaches or term changes. Obtain explicit Owner approval before any new expenditure.

Track repetitive infrastructure work separately from development and learning. Above two hours per month assess automation, above four assess upgrade or simplification. Review formally after two consecutive months above a threshold. See [reassessment triggers](provider-migration.md#reassessment).
