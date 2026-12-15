## Rulebook Compliance

| Rulebook | Rule | Status | Task |
|----------|------|--------|------|
| charter.md | Evidence-first, application-specific planning; preserve external behavior and treat findings as proposals | ✅ COVERED | 001–009 — baseline, assessment evidence, conditional migration requirements, and explicit execution boundary |
| charter.md | Apply .NET evidence without prescribing runtime changes to unrelated technologies | ✅ COVERED | 001–009 — scope is the ten .NET projects and their existing deployment assets |
| charter.md | Identify projects/dependencies and distinguish completed, failed, unavailable, and unassessed evidence | ✅ COVERED | 001, 008 — complete project table; NuGet audit failure scope and compatibility gaps recorded |
| policies.md | NET-01: Complete solution inventory and .NET compatibility evidence for each project | ✅ COVERED | 001 — table includes all ten C# projects and the Docker Compose project, current/proposed TFM, SDK, package evidence, and evidence status |
| targets.md | NET-02: Evaluate .NET 10 LTS and verify runtime, SDK, workload, API/package, OS/architecture, and hosting compatibility | ✅ COVERED | 001 — .NET 10 is a candidate; compatibility checks and current App Service runtime alignment are gates |
| policies.md | NET-03: Independent direct/transitive NuGet advisory audit with package-to-advisory evidence; no suppressed findings | ✅ COVERED | 008 — includes current audit findings, authoritative validation, per-project reruns, and no-suppression requirement |
| policies.md | NET-04: Before/after behavior tests; provider-specific claims require an isolated actual database provider or an explicit gap | ✅ COVERED | 002, 009 — baseline and post-change checks; Azure SQL provider-specific gap is explicit without an authorized environment |
| policies.md | NET-05: Plan-only boundary; approval required before execution, resource changes, or deployment | ✅ COVERED | 001–009 — explicit execution boundary; no provisioning or deployment task |

**COVERED: 8/8  ·  VIOLATED: 0/8  ·  NOT COVERED: 0/8**

Coverage describes whether the plan tasks address each rule; it does not mean
compatibility checks, migrations, tests, or advisory remediation have already
been executed. Evidence gaps and required verification gates are recorded in
`/home/runner/work/eShopOnWeb/eShopOnWeb/.github/modernize/modernization-plan-cloud-agents/plan.md`.
