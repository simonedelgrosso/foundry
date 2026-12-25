# GitHub access checklist

Use before autonomous work and after repository, plan, identity or permission changes. Record repository, client environment, actor, date, reviewer and sanitized evidence. Mark each control verified, unavailable or unverified. This template makes no claim about current repository settings.

- [ ] Match the authorized project to the intended GitHub owner and repository.
- [ ] Inspect effective access for the actual agent identity, including inherited access. Limit access to needed repositories.
- [ ] Verify branch creation, commit publication and draft PR creation using an explicitly authorized test repository.
- [ ] Remove unnecessary administrative privileges from the intended access profile. Check effective bypass privileges.
- [ ] Verify default branch protections prevent direct agent writes and unauthorized bypass.
- [ ] Confirm approval and merge remain with the Owner. Check each restriction separately.
- [ ] Verify the actual repository type and plan support each required control. Record gaps explicitly.
- [ ] Check the delivery workflow reuses matching drafts and stops on lost Foundry authority. Separately verify how independent GitHub access is revoked.
- [ ] Classify each control as Foundry-Enforced, Environment-Enforced or Instruction-Governed. Record residual risks and the Owner's decision before autonomy.

Use [SEC-27 through SEC-30](security-authorization.md#github-authority). Never copy credentials or private check output into the repository.

## M0.6 publication path

- [ ] Prefer the GitHub connector on the isolated synthetic repository. Verify reads, branch creation, commit publication, draft creation and independent readback of SHA and PR status in the actual execution mode.
- [ ] Record whether local files can be materialized for builds. Verify CI against the exact head SHA and report skipped checks. Connector access does not prove authenticated Git push.
- [ ] If using native Git, verify clone and authenticated branch push separately. Keep visibility unchanged unless the Owner explicitly approves publication. A public clone grants no write authority. Stop if neither path supports the required operations.
