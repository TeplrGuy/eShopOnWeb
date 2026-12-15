## Rulebook Compliance

| Rulebook | Rule | Status | Task |
|----------|------|--------|------|
| charter.md | Preserve application behavior and make evidence-based, application-specific proposals | ✅ COVERED | Plan evidence dispositions; 001–004 preserve existing contracts |
| charter.md | Identify ordered work, risks, rollback, measurable acceptance, and approval before execution | ✅ COVERED | Plan sections “Ordered Work, Risks, and Rollback”, “Acceptance Criteria”, and “Approval Boundary” |
| targets.md | NET-02: evaluate .NET 10 LTS and record runtime/hosting evidence without treating a candidate as approval | ✅ COVERED | 001; existing Web App Service recorded; PublicApi hosting explicitly unresolved |
| policies.md | NET-01: enumerate all projects and include current/proposed TFM, SDK, compatibility findings, and evidence status | ✅ COVERED | Plan compatibility table and 001; unassessed compatibility is identified as a gap |
| policies.md | NET-03: audit direct/transitive NuGet dependencies with advisory evidence and rerun after remediation | ✅ COVERED | 005 |
| policies.md | NET-04: preserve behavior and run meaningful build/tests before and after approved code changes | ✅ COVERED | 001–005 acceptance criteria and plan commands |
| policies.md | NET-04: provider-specific database verification when making database behavior claims | ❌ NOT COVERED | No database migration or provider-specific behavior claim is in scope |
| policies.md | NET-04: performance validation only against an authorized nonproduction target and representative workload | ❌ NOT COVERED | No performance claim, target, workload, or threshold was requested |
| policies.md | NET-04: health/startup/error/telemetry verification when making reliability claims | ❌ NOT COVERED | No reliability change or operational claim is in scope |
| policies.md | NET-05: stop at planning and require owner approval for execution or resource changes | ✅ COVERED | Plan approval boundary; no infrastructure or deployment task |

**COVERED: 7/10  ·  VIOLATED: 0/10  ·  NOT COVERED: 3/10**

**Validation note:** The supplied `tasks-schema.json` rejects its own task
definitions because `taskBase` and each task-specific `allOf` branch both set
`additionalProperties: false`. The generated tasks follow the intended
task-specific fields and the upgrade/security skill requirements; strict
validation against that schema therefore cannot pass without correcting the
schema itself. In addition to the `allOf` conflict, the upgrade guidance
requires `skills: []` and the security template requires a skill, but those
fields are not allowed by the corresponding task definitions.
