## Rulebook Compliance

| Rulebook | Rule | Status | Task |
|----------|------|--------|------|
| charter.md | Assess application-specific evidence; preserve external behavior; recommendations require approval | ✅ COVERED | 001, 002, 003 |
| charter.md | Apply .NET rules only to .NET projects and leave the application strategy subject to owner approval | ✅ COVERED | 001 |
| charter.md | Identify project/dependency scope, record evidence status, and distinguish unassessed compatibility from clean results | ✅ COVERED | 001, 003 |
| charter.md | Order work and document risks, rollback, measurable acceptance, review, and approval before execution | ✅ COVERED | 001, 002, 003 |
| targets.md | NET-02: Evaluate .NET 10 LTS and verify SDK, OS/CPU, workloads, API/packages, and hosting before upgrade | ✅ COVERED | 001 |
| targets.md | Compare .NET Framework replatform and modern .NET paths where .NET Framework projects exist | ❌ NOT COVERED | - (no .NET Framework projects are in the solution) |
| targets.md | Replatform-only strategy preserves the current runtime, architecture, and data platform | ❌ NOT COVERED | - (a replatform-only strategy was not selected) |
| targets.md | Refactor only evidence-supported behavior while preserving contracts and data | ❌ NOT COVERED | - (no refactoring task was requested) |
| policies.md | NET-01: Include per-project TFM/SDK/package evidence and report scanner coverage and gaps | ✅ COVERED | 001 |
| policies.md | NET-03: Audit direct/transitive NuGet dependencies, retain advisory evidence, and do not suppress findings | ✅ COVERED | 003 |
| policies.md | NET-04: Preserve behavior and record build/test commands and counts; avoid unsupported provider/performance/reliability claims | ✅ COVERED | 001, 002, 003 |
| policies.md | NET-05: Scope and review the plan, stop before execution, and require explicit approval for code or resource changes | ✅ COVERED | 001, 002, 003 |

**COVERED: 8/12  ·  VIOLATED: 0/12  ·  NOT COVERED: 4/12**
