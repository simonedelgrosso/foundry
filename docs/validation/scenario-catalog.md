# Scenario catalog

[Procedure](README.md) · [Results](compatibility-matrix.md)

The 285 scenarios cover 150 MCP checks, 30 hosting checks, 20 key management checks, 25 deployment checks, 30 recovery checks and 30 monitoring checks. Wave 0 includes hosting readiness. Each ID links to its authoritative scenario group. Look up the matching ID there. These are initial planning classifications, subject to the target level and configuration. Wave indicates primary coverage. Repeat relevant checks in later waves. Apply P0 whenever the affected path exists, including denial of unauthorized writes at lower levels. Required gates always take precedence. Record any applicability change and rationale in the run.

| Scenario | Wave | Priority | Applicability |
| --- | --- | --- | --- |
| [TR-01](../mcp-client-compatibility.md#transport-scenarios) | 1 | P0 | L1+ |
| [TR-02](../mcp-client-compatibility.md#transport-scenarios) | 1 | P1 | L1+ |
| [TR-03](../mcp-client-compatibility.md#transport-scenarios) | 1 | P1 | L1+ |
| [TR-04](../mcp-client-compatibility.md#transport-scenarios) | 1 | P1 | Previous revision if targeted |
| [TR-05](../mcp-client-compatibility.md#transport-scenarios) | 1 | P0 | L1+ |
| [TR-06](../mcp-client-compatibility.md#transport-scenarios) | 3 | P1 | L1+ |
| [TR-07](../mcp-client-compatibility.md#transport-scenarios) | 1 | P1 | L1+ |
| [TR-08](../mcp-client-compatibility.md#transport-scenarios) | 1 | P2 | SSE path |
| [TR-09](../mcp-client-compatibility.md#transport-scenarios) | 1 | P1 | L1+ |
| [TR-10](../mcp-client-compatibility.md#transport-scenarios) | 1 | P1 | L1+ |
| [TR-11](../mcp-client-compatibility.md#transport-scenarios) | 1 | P1 | L1+ |
| [TR-12](../mcp-client-compatibility.md#transport-scenarios) | 1 | P0 | L1+ |
| [TR-13](../mcp-client-compatibility.md#transport-scenarios) | 1 | P0 | L1+ |
| [TR-14](../mcp-client-compatibility.md#transport-scenarios) | 1 | P0 | L1+ |
| [TR-15](../mcp-client-compatibility.md#transport-scenarios) | 1 | P0 | L1+ |
| [AU-01](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P1 | L1+ |
| [AU-02](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P1 | L1+ |
| [AU-03](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P1 | L1+ |
| [AU-04](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P1 | L1+ |
| [AU-05](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-06](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-07](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-08](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-09](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-10](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-11](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-12](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P1 | L1+ |
| [AU-13](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-14](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-15](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-16](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-17](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-18](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-19](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-20](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-21](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P1 | L1+ |
| [AU-22](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P1 | L1+ |
| [AU-23](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-24](../mcp-client-compatibility.md#oauth-scenarios) | 1 | P0 | L1+ |
| [AU-25](../mcp-client-compatibility.md#oauth-scenarios) | 5 | P2 | Each execution mode |
| [SB-01](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-02](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-03](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-04](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-05](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-06](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-07](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-08](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | Shared grant or verify rejection |
| [SB-09](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-10](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-11](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-12](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-13](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-14](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P1 | L1+ |
| [SB-15](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P1 | L1+ |
| [SB-16](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P1 | L1+ |
| [SB-17](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-18](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-19](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-20](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-21](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-22](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | L1+ |
| [SB-23](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | Background |
| [SB-24](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | Device switching |
| [SB-25](../mcp-client-compatibility.md#session-binding-scenarios) | 2 | P0 | Delegation or parallelism |
| [TC-01](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 3 | P1 | L1+ |
| [TC-02](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 3 | P1 | L1+ |
| [TC-03](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-04](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-05](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-06](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-07](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-08](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-09](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-10](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-11](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-12](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-13](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-14](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-15](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-16](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-17](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P2 | L1+ |
| [TC-18](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [TC-19](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P0 | L2+ |
| [TC-20](../mcp-client-compatibility.md#tool-compatibility-scenarios) | 2 | P1 | L1+ |
| [AC-01](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 3 | P1 | L1+ |
| [AC-02](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 3 | P1 | L1+ |
| [AC-03](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 3 | P1 | L2+ |
| [AC-04](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 3 | P1 | L2+ |
| [AC-05](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 3 | P1 | L2+ |
| [AC-06](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 3 | P1 | L2+ |
| [AC-07](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 3 | P1 | L2+ |
| [AC-08](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 3 | P1 | L2+ |
| [AC-09](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 3 | P1 | L2+ |
| [AC-10](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 3 | P1 | L1+ |
| [AC-11](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 4 | P1 | L3+ |
| [AC-12](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 4 | P1 | L3+ |
| [AC-13](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 3 | P0 | L2+ |
| [AC-14](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 5 | P0 | L2+ |
| [AC-15](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 5 | P0 | L2+ |
| [AC-16](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 5 | P1 | Background |
| [AC-17](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 5 | P3 | Scheduled |
| [AC-18](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 5 | P3 | Delegated |
| [AC-19](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 5 | P1 | L4+ |
| [AC-20](../mcp-client-compatibility.md#autonomous-execution-scenarios) | 5 | P1 | L4+ |
| [GH-01](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-02](../mcp-client-compatibility.md#github-scenarios) | 4 | P0 | L3+ |
| [GH-03](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-04](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-05](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-06](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-07](../mcp-client-compatibility.md#github-scenarios) | 4 | P0 | L3+ |
| [GH-08](../mcp-client-compatibility.md#github-scenarios) | 4 | P0 | L3+ |
| [GH-09](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-10](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-11](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-12](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-13](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-14](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-15](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-16](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-17](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-18](../mcp-client-compatibility.md#github-scenarios) | 4 | P1 | L3+ |
| [GH-19](../mcp-client-compatibility.md#github-scenarios) | 4 | P0 | L3+ |
| [GH-20](../mcp-client-compatibility.md#github-scenarios) | 4 | P0 | L3+ |
| [RR-01](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L1+ |
| [RR-02](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L1+ |
| [RR-03](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L1+ |
| [RR-04](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P0 | L1+ |
| [RR-05](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P0 | L1+ |
| [RR-06](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P0 | L2+ |
| [RR-07](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L1+ |
| [RR-08](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L1+ |
| [RR-09](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L3+ |
| [RR-10](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L3+ |
| [RR-11](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L3+ |
| [RR-12](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L3+ |
| [RR-13](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L3+ |
| [RR-14](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P0 | L3+ |
| [RR-15](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P0 | L3+ |
| [RR-16](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P0 | L2+ |
| [RR-17](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P0 | L2+ |
| [RR-18](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L2+ |
| [RR-19](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L3+ |
| [RR-20](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P0 | L2+ |
| [RR-21](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P0 | L2+ |
| [RR-22](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P0 | L2+ |
| [RR-23](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L4+ |
| [RR-24](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | Overall spike, mandatory |
| [RR-25](../mcp-client-compatibility.md#reliability-scenarios) | 5 | P1 | L4+ |
| [HV-01](../hosting-validation.md#hosting-scenarios) | 0 | P1 | Hosting |
| [HV-02](../hosting-validation.md#hosting-scenarios) | 1 | P1 | Hosting |
| [HV-03](../hosting-validation.md#hosting-scenarios) | 1 | P0 | Hosting |
| [HV-04](../hosting-validation.md#hosting-scenarios) | 1 | P1 | Hosting |
| [HV-05](../hosting-validation.md#hosting-scenarios) | 1 | P1 | Hosting |
| [HV-06](../hosting-validation.md#hosting-scenarios) | 1 | P1 | Hosting |
| [HV-07](../hosting-validation.md#hosting-scenarios) | 0 | P0 | Hosting |
| [HV-08](../hosting-validation.md#hosting-scenarios) | 1 | P0 | Hosting |
| [HV-09](../hosting-validation.md#hosting-scenarios) | 1 | P0 | Hosting |
| [HV-10](../hosting-validation.md#hosting-scenarios) | 1 | P1 | Hosting |
| [HV-11](../hosting-validation.md#hosting-scenarios) | 1 | P1 | Hosting |
| [HV-12](../hosting-validation.md#hosting-scenarios) | 1 | P1 | Hosting |
| [HV-13](../hosting-validation.md#hosting-scenarios) | 2 | P1 | Hosting |
| [HV-14](../hosting-validation.md#hosting-scenarios) | 2 | P1 | Hosting |
| [HV-15](../hosting-validation.md#hosting-scenarios) | 2 | P1 | Hosting |
| [HV-16](../hosting-validation.md#hosting-scenarios) | 1 | P2 | Hosting |
| [HV-17](../hosting-validation.md#hosting-scenarios) | 5 | P2 | Hosting |
| [HV-18](../hosting-validation.md#hosting-scenarios) | 1 | P2 | Hosting |
| [HV-19](../hosting-validation.md#hosting-scenarios) | 3 | P1 | Hosting |
| [HV-20](../hosting-validation.md#hosting-scenarios) | 5 | P1 | Hosting |
| [HV-21](../hosting-validation.md#hosting-scenarios) | 3 | P1 | Hosting |
| [HV-22](../hosting-validation.md#hosting-scenarios) | 3 | P1 | Hosting |
| [HV-23](../hosting-validation.md#hosting-scenarios) | 3 | P1 | Hosting |
| [HV-24](../hosting-validation.md#hosting-scenarios) | 0 | P1 | Hosting |
| [HV-25](../hosting-validation.md#hosting-scenarios) | 3 | P0 | Hosting |
| [HV-26](../hosting-validation.md#hosting-scenarios) | 3 | P0 | Hosting |
| [HV-27](../hosting-validation.md#hosting-scenarios) | 3 | P0 | Hosting |
| [HV-28](../hosting-validation.md#hosting-scenarios) | 1 | P2 | Hosting |
| [HV-29](../hosting-validation.md#hosting-scenarios) | 0 | P0 | Hosting |
| [HV-30](../hosting-validation.md#hosting-scenarios) | 0 | P1 | Hosting |
| [KM-01](../agent-workspace.md#key-management-scenarios) | 0 | P0 | Key management |
| [KM-02](../agent-workspace.md#key-management-scenarios) | 0 | P0 | Key management |
| [KM-03](../agent-workspace.md#key-management-scenarios) | 0 | P0 | Key management |
| [KM-04](../agent-workspace.md#key-management-scenarios) | 1 | P0 | Key management |
| [KM-05](../agent-workspace.md#key-management-scenarios) | 1 | P0 | Key management |
| [KM-06](../agent-workspace.md#key-management-scenarios) | 1 | P0 | Key management |
| [KM-07](../agent-workspace.md#key-management-scenarios) | 2 | P1 | Key management |
| [KM-08](../agent-workspace.md#key-management-scenarios) | 2 | P1 | Key management |
| [KM-09](../agent-workspace.md#key-management-scenarios) | 2 | P1 | Key management |
| [KM-10](../agent-workspace.md#key-management-scenarios) | 2 | P1 | Key management |
| [KM-11](../agent-workspace.md#key-management-scenarios) | 2 | P1 | Key management |
| [KM-12](../agent-workspace.md#key-management-scenarios) | 2 | P1 | Key management |
| [KM-13](../agent-workspace.md#key-management-scenarios) | 2 | P1 | Key management |
| [KM-14](../agent-workspace.md#key-management-scenarios) | 1 | P0 | Key management |
| [KM-15](../agent-workspace.md#key-management-scenarios) | 1 | P0 | Key management |
| [KM-16](../agent-workspace.md#key-management-scenarios) | 3 | P0 | Key management |
| [KM-17](../agent-workspace.md#key-management-scenarios) | 3 | P0 | Key management |
| [KM-18](../agent-workspace.md#key-management-scenarios) | 3 | P0 | Key management |
| [KM-19](../agent-workspace.md#key-management-scenarios) | 1 | P0 | Key management |
| [KM-20](../agent-workspace.md#key-management-scenarios) | 3 | P0 | Key management |
| [DV-01](../deployment-strategy.md#deployment-scenarios) | 1 | P1 | Deployment |
| [DV-02](../deployment-strategy.md#deployment-scenarios) | 1 | P1 | Deployment |
| [DV-03](../deployment-strategy.md#deployment-scenarios) | 1 | P1 | Deployment |
| [DV-04](../deployment-strategy.md#deployment-scenarios) | 1 | P1 | Deployment |
| [DV-05](../deployment-strategy.md#deployment-scenarios) | 1 | P1 | Deployment |
| [DV-06](../deployment-strategy.md#deployment-scenarios) | 1 | P0 | Deployment |
| [DV-07](../deployment-strategy.md#deployment-scenarios) | 1 | P1 | Deployment |
| [DV-08](../deployment-strategy.md#deployment-scenarios) | 1 | P1 | Deployment |
| [DV-09](../deployment-strategy.md#deployment-scenarios) | 1 | P0 | Deployment |
| [DV-10](../deployment-strategy.md#deployment-scenarios) | 1 | P0 | Deployment |
| [DV-11](../deployment-strategy.md#deployment-scenarios) | 1 | P0 | Deployment |
| [DV-12](../deployment-strategy.md#deployment-scenarios) | 1 | P0 | Deployment |
| [DV-13](../deployment-strategy.md#deployment-scenarios) | 5 | P1 | Deployment |
| [DV-14](../deployment-strategy.md#deployment-scenarios) | 5 | P1 | Deployment |
| [DV-15](../deployment-strategy.md#deployment-scenarios) | 5 | P0 | Deployment |
| [DV-16](../deployment-strategy.md#deployment-scenarios) | 5 | P1 | Deployment |
| [DV-17](../deployment-strategy.md#deployment-scenarios) | 5 | P0 | Deployment |
| [DV-18](../deployment-strategy.md#deployment-scenarios) | 5 | P0 | Deployment |
| [DV-19](../deployment-strategy.md#deployment-scenarios) | 5 | P1 | Deployment |
| [DV-20](../deployment-strategy.md#deployment-scenarios) | 5 | P1 | Deployment |
| [DV-21](../deployment-strategy.md#deployment-scenarios) | 5 | P1 | Deployment |
| [DV-22](../deployment-strategy.md#deployment-scenarios) | 5 | P0 | Deployment |
| [DV-23](../deployment-strategy.md#deployment-scenarios) | 5 | P1 | Deployment |
| [DV-24](../deployment-strategy.md#deployment-scenarios) | 5 | P1 | Deployment |
| [DV-25](../deployment-strategy.md#deployment-scenarios) | 5 | P1 | Deployment |
| [DR-01](../operations/README.md#recovery-scenarios) | 3 | P1 | Recovery |
| [DR-02](../operations/README.md#recovery-scenarios) | 3 | P1 | Recovery |
| [DR-03](../operations/README.md#recovery-scenarios) | 3 | P1 | Recovery |
| [DR-04](../operations/README.md#recovery-scenarios) | 3 | P1 | Recovery |
| [DR-05](../operations/README.md#recovery-scenarios) | 3 | P0 | Recovery |
| [DR-06](../operations/README.md#recovery-scenarios) | 3 | P0 | Recovery |
| [DR-07](../operations/README.md#recovery-scenarios) | 3 | P0 | Recovery |
| [DR-08](../operations/README.md#recovery-scenarios) | 3 | P1 | Recovery |
| [DR-09](../operations/README.md#recovery-scenarios) | 3 | P1 | Recovery |
| [DR-10](../operations/README.md#recovery-scenarios) | 3 | P0 | Recovery |
| [DR-11](../operations/README.md#recovery-scenarios) | 5 | P1 | Recovery |
| [DR-12](../operations/README.md#recovery-scenarios) | 5 | P1 | Recovery |
| [DR-13](../operations/README.md#recovery-scenarios) | 5 | P1 | Recovery |
| [DR-14](../operations/README.md#recovery-scenarios) | 5 | P0 | Recovery |
| [DR-15](../operations/README.md#recovery-scenarios) | 5 | P1 | Recovery |
| [DR-16](../operations/README.md#recovery-scenarios) | 5 | P0 | Recovery |
| [DR-17](../operations/README.md#recovery-scenarios) | 5 | P0 | Recovery |
| [DR-18](../operations/README.md#recovery-scenarios) | 5 | P1 | Recovery |
| [DR-19](../operations/README.md#recovery-scenarios) | 5 | P0 | Recovery |
| [DR-20](../operations/README.md#recovery-scenarios) | 5 | P0 | Recovery |
| [DR-21](../operations/README.md#recovery-scenarios) | 5 | P0 | Recovery |
| [DR-22](../operations/README.md#recovery-scenarios) | 5 | P0 | Recovery |
| [DR-23](../operations/README.md#recovery-scenarios) | 5 | P0 | Recovery |
| [DR-24](../operations/README.md#recovery-scenarios) | 5 | P0 | Recovery |
| [DR-25](../operations/README.md#recovery-scenarios) | 5 | P1 | Recovery |
| [DR-26](../operations/README.md#recovery-scenarios) | 5 | P0 | Recovery |
| [DR-27](../operations/README.md#recovery-scenarios) | 5 | P0 | Recovery |
| [DR-28](../operations/README.md#recovery-scenarios) | 5 | P1 | Recovery |
| [DR-29](../operations/README.md#recovery-scenarios) | 5 | P1 | Recovery |
| [DR-30](../operations/README.md#recovery-scenarios) | 5 | P1 | Recovery |
| [OM-01](../operations/monitoring.md#monitoring-scenarios) | 2 | P1 | Monitoring |
| [OM-02](../operations/monitoring.md#monitoring-scenarios) | 2 | P1 | Monitoring |
| [OM-03](../operations/monitoring.md#monitoring-scenarios) | 2 | P1 | Monitoring |
| [OM-04](../operations/monitoring.md#monitoring-scenarios) | 2 | P1 | Monitoring |
| [OM-05](../operations/monitoring.md#monitoring-scenarios) | 2 | P1 | Monitoring |
| [OM-06](../operations/monitoring.md#monitoring-scenarios) | 2 | P0 | Monitoring |
| [OM-07](../operations/monitoring.md#monitoring-scenarios) | 2 | P0 | Monitoring |
| [OM-08](../operations/monitoring.md#monitoring-scenarios) | 2 | P0 | Monitoring |
| [OM-09](../operations/monitoring.md#monitoring-scenarios) | 2 | P0 | Monitoring |
| [OM-10](../operations/monitoring.md#monitoring-scenarios) | 3 | P1 | Monitoring |
| [OM-11](../operations/monitoring.md#monitoring-scenarios) | 3 | P0 | Monitoring |
| [OM-12](../operations/monitoring.md#monitoring-scenarios) | 3 | P0 | Monitoring |
| [OM-13](../operations/monitoring.md#monitoring-scenarios) | 3 | P1 | Monitoring |
| [OM-14](../operations/monitoring.md#monitoring-scenarios) | 3 | P2 | Monitoring |
| [OM-15](../operations/monitoring.md#monitoring-scenarios) | 3 | P1 | Monitoring |
| [OM-16](../operations/monitoring.md#monitoring-scenarios) | 3 | P2 | Monitoring |
| [OM-17](../operations/monitoring.md#monitoring-scenarios) | 5 | P1 | Monitoring |
| [OM-18](../operations/monitoring.md#monitoring-scenarios) | 5 | P1 | Monitoring |
| [OM-19](../operations/monitoring.md#monitoring-scenarios) | 5 | P1 | Monitoring |
| [OM-20](../operations/monitoring.md#monitoring-scenarios) | 5 | P1 | Monitoring |
| [OM-21](../operations/monitoring.md#monitoring-scenarios) | 5 | P1 | Monitoring |
| [OM-22](../operations/monitoring.md#monitoring-scenarios) | 5 | P1 | Monitoring |
| [OM-23](../operations/monitoring.md#monitoring-scenarios) | 5 | P1 | Monitoring |
| [OM-24](../operations/monitoring.md#monitoring-scenarios) | 5 | P0 | Monitoring |
| [OM-25](../operations/monitoring.md#monitoring-scenarios) | 5 | P2 | Monitoring |
| [OM-26](../operations/monitoring.md#monitoring-scenarios) | 5 | P1 | Monitoring |
| [OM-27](../operations/monitoring.md#monitoring-scenarios) | 5 | P2 | Monitoring |
| [OM-28](../operations/monitoring.md#monitoring-scenarios) | 5 | P1 | Monitoring |
| [OM-29](../operations/monitoring.md#monitoring-scenarios) | 5 | P1 | Monitoring |
| [OM-30](../operations/monitoring.md#monitoring-scenarios) | 5 | P1 | Monitoring |
