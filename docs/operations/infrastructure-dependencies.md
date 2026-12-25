# Infrastructure dependencies

Inventory of current and planned dependencies. Verify candidates against the [infrastructure gates](../validation/infrastructure-matrix.md) before adoption. Review availability impact alongside the [cost register](infrastructure-costs.md).

| Dependency | Role | Criticality and impact | Exit option |
| --- | --- | --- | --- |
| GitHub repository | Development, operational | High, source collaboration and delivery | Independent Git mirror and alternative host |
| GitHub Pages | Runtime | Medium, browser UI and demo unavailable | Publish Angular build on another static host |
| GitHub Actions | Development, operational | Medium, build and deployment interrupted | Reproduce locally or move CI |
| MonsterASP.NET | Runtime, operational | High, candidate API host | Compatible managed .NET host |
| SQL Server | Runtime | High, persistent workspace and authority | Restore verified backup on compatible instance |
| ASP.NET Core Identity | Runtime | High, Owner authentication | Dedicated identity migration |
| OpenIddict candidate | Runtime | High, delegated authorization | Reassess authorization server and grants |
| MCP C# SDK candidate | Runtime, development | High, agent endpoint | Compatible release or reviewed replacement |
| Protected certificate storage | Runtime, operational | High, protected state and issuance | Equivalent protected store and verified key transfer |
| Independent backup storage | Operational | High, recovery | Verified transfer of encrypted archives |
| Individual AI client | Development | Variable, affected workflows unavailable | Independently qualified MCP client |

Runtime dependencies affect execution, development dependencies affect building or changing software, and operational dependencies affect administration, deployment or recovery. A CI outage need not interrupt the running API. Follow the [migration procedure](provider-migration.md) before switching.
