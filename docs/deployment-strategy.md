# Foundry delivery strategy

Section 8.9.7 records planned continuous delivery. The [Pages workflow](../.github/workflows/pages.yml) handles publication. The [initial PR workflow](../.github/workflows/ci.yml) defines backend, frontend and secret checks. See the [development log](development-log.md#2026-12-26--early-pull-request-ci) for verification.

## Change control

Keep main as the only permanent branch. Use short-lived typed branches with work item IDs per [agent instructions](mcp-agent-instructions.md#access-and-branches). Owner work without an item may use descriptive branches. Require PRs, Owner review, passing checks and resolved conversations. Prevent direct pushes, force pushes and deletion of main and restrict bypasses where available. Require GitHub approving reviews where author identities permit them. Verify shared-account limitations. Review workflows, actions, AGENTS.md, migrations, authentication, OAuth, key management, permissions and deployment changes explicitly.

Agents may push authorized work branches, open and update drafts, inspect and fix CI. Only the Owner may mark ready, approve, merge, release, deploy or manage secrets. Preserve the submitted head SHA independently of the integrated commit. For Foundry, allow only merge commits. Disable squash and rebase merging and keep required linear history off. Use `Merge PR #<number>: <description>` for the merge message and `git log --first-parent` for the integration history. The Owner may delete merged branches. Respect each managed repository's own conventions.

Require Conventional Commits for development. Keep changes coherent, reviewable and working where practical. Avoid unrelated edits, artificial fragmentation, vague messages and arbitrary commit counts. Agents must never force push or rewrite published history.

## Target GitHub Actions workflows

| Workflow | Triggers | Responsibility |
| --- | --- | --- |
| backend-ci.yml | PR, main, manual | .NET 10 restore, Release build, xUnit and Moq, SQL Server Testcontainers, WebApplicationFactory, migration checks, applicable MCP tests and results |
| frontend-ci.yml | PR, main, manual | npm ci, Angular tests, production build, base path, demo isolation and API origin checks |
| mcp-validation.yml | PR, main, manual | Fast contracts and deterministic regression suites |
| pages.yml | main, manual | Deploy frontend automatically after verifying compatibility with the deployed API |
| backend-package.yml | main, manual | Package approved code without deployment credentials |
| backend-deploy.yml | Owner-authorized manual only | Deploy verified artifact to explicit target |

Introduce incrementally. Keep required checks conclusive even for documentation-only changes. Report fresh line and branch coverage by project using XPlat and coverage.runsettings, trends and uncovered areas where available. Investigate regressions without a global threshold. Establish a warning baseline before blocking new warnings. Never suppress failures to pass CI.

Test both unset and synthetic HTTPS API origins, absent login in standalone mode, connected login, invalid origin rejection and independent demo behavior. Add browser smoke and end-to-end coverage progressively. Playwright requires separate approval.

Run fast schema checks and integration, security, concurrency and replay regression in CI. Run extended recovery and performance checks on demand and before relevant releases. Keep real clients, live OAuth, GitHub and autonomy tests manual. Compare deterministic generated tool contracts against a versioned baseline covering names, count, input/output schemas, references, enums, constraints, errors, annotations and safe text equivalence. Review incompatible changes, update versions and changelog as appropriate and revalidate affected clients.

Default to contents: read. Pin actions to reviewed full commit SHAs. Avoid persisted Git credentials, sanitize logs and isolate build and deployment jobs. Never expose production secrets or privileged jobs to unapproved PR code. Scope deployment credentials to the target environment. Use protected GitHub Environments where available or controlled manual authorization.

## Releases and deployment

Use shared application SemVer with 0.x development, release candidates and v1.0.0 requiring at least one L3 client and all release criteria. Track component commits and builds separately from MCP, ranking and database versions. Introduce root CHANGELOG.md during release planning without invented history. Official releases use tags, GitHub Releases and notes covering commit, migrations, limitations and upgrade instructions. Keep deployment packages private.

Build once and promote the same verified backend package across compatible environments. Prefer framework-dependent dotnet publish after runtime verification. Exclude secrets, private certificates, backups and private data. Include release-manifest.json with application version, full SHA, UTC build time, target framework, MCP and ranking versions and required migration. Record package SHA-256 and build provenance separately.

Begin with reproducible manual spike deployment, automate packaging and later Owner-triggered delivery. Verify provider options before choosing supported secure automation, encrypted controlled transfer or verified panel upload. Exclude plaintext FTP. Check environment, version, SHA, provenance, digest, CI, schema, separately authorized migrations, backups, active assignments, credentials and MCP compatibility first. Infrastructure and certificate changes require separate procedures. Never deploy managed repositories through Foundry.

## Maintenance and verification

Compatible changes may proceed with active work within deadlines. Maintenance drains work before substantial updates. Breaking changes require an explicit window, no active assignments and documented transition. Owner-authorized emergency action may interrupt work immediately, using Emergency Stop as needed.

Persist and audit Operational, Draining and Maintenance. Apply [existing deadline rules](agent-workspace.md#maintenance-mode). During draining block session starts, claims and proposals, allow existing reads, renewal within deadlines, checkpoints, release, submission and closure. During maintenance restrict reads, block starts, claims, proposals, renewal, checkpoints and submission. Permit release, closure, security controls and health checks where safely available. Time continues. Preserve suspensions, storage protection and Emergency Stop independently. Owner resumes explicitly after successful checks.

Check process, HTTPS, readiness, version, SHA, database, schema, environment marker, key ring, certificates, OAuth discovery, MCP, Owner authentication, protected reads, assignments, critical logs, frontend compatibility and demo. No automatic production writes. Record Pending, Deploying, Verifying, Succeeded, Failed, RolledBack or RecoveryRequired in Actions, available GitHub Deployments and release records without a new application entity.

Owner-assisted rollback restores a verified prior package only with compatible configuration and schema. Compatible additive migrations may remain. For incompatible changes assess forward correction or explicitly authorized restore, recent writes, assignments, grants and keys. No automatic Down, destructive database rollback or reopening after failed checks. Repeat full verification.

Keep sanitized CI logs, results and coverage for 14 days, candidates for 30 days subject to quotas. Independently archive the last three working packages. Preserve manifests, official tags and release notes permanently and retain validation evidence under the approved procedure.

## Deployment scenarios

| ID | Verification |
| --- | --- |
| DV-01 | Backend PR checks |
| DV-02 | Angular PR checks |
| DV-03 | Isolated integration tests |
| DV-04 | Detect incompatible MCP changes |
| DV-05 | Block failed checks |
| DV-06 | Isolate deployment secrets from PRs |
| DV-07 | Package backend |
| DV-08 | Identify deployed commit |
| DV-09 | Exclude secrets from package |
| DV-10 | Verify artifact integrity and provenance |
| DV-11 | Explicit deployment authorization |
| DV-12 | Verify target environment |
| DV-13 | Compatible deployment with active assignments |
| DV-14 | Start draining |
| DV-15 | Block new acquisitions |
| DV-16 | Enter maintenance |
| DV-17 | Preserve operational state |
| DV-18 | Preserve security controls |
| DV-19 | Detect failed readiness |
| DV-20 | Pass post-deployment checks |
| DV-21 | Compatible application rollback |
| DV-22 | Handle incompatible migration |
| DV-23 | Detect incompatible frontend |
| DV-24 | Verify demo availability |
| DV-25 | Recover previous artifact |
