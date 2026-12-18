# MasterControl 2.0 — Research, Implementation, and Verification Standard

This standard governs all work on the isolated `master-control-2.0/execution` branch.

## Closed-loop engineering rule

> Do not stop at the first answer you find; investigate until you understand the problem well enough to choose and defend the best available solution. Then implement that solution, verify it with the appropriate tests and checks, correct any failures, and continue. Do not stop at a proposed fix or a successful build if other acceptance requirements remain unmet.

The required cycle is:

1. **Investigate:** establish the actual behavior, reproduce the defect where possible, inspect the relevant implementation and dependencies, and research stronger alternatives.
2. **Decide:** compare options on correctness, reliability, hardware/game compatibility, maintainability, security, cost, and license. Record why the selected approach is best.
3. **Implement:** make the smallest coherent change that solves the root cause; replace or remove existing work when evidence supports a better implementation.
4. **Verify:** add regression coverage, run focused tests, run the full relevant suite, validate packaging and assets when applicable, and inspect the resulting diff.
5. **Correct:** investigate every failure, fix root causes, and repeat verification. A failed check is not a completed task.
6. **Audit independently:** review the result against the original requirement and adjacent failure modes; check for regressions, missing deliverables, licensing problems, and misleading status claims.
7. **Continue:** move to the next unresolved acceptance requirement. Do not declare completion while known release blockers remain.

## Automatic knowledge-gap resolution

When technical information is incomplete, uncertain, outdated, contradictory, or insufficient, research it automatically before making a decision. Prefer primary sources: current official documentation, source code, protocol definitions, release notes, issue trackers, and reproducible tests. If documentation is missing, inspect implementation. If implementation is ambiguous, build a minimal experiment or test. Cross-check version and hardware compatibility. Clearly distinguish verified facts, reasonable inferences, and unresolved unknowns.

Do not transfer research that can be performed from available sources to the user. Ask only when progress genuinely requires user-controlled access, physical hardware, authorization, a purchase, or a decision that cannot be derived technically. Continue independent work while such a blocker remains.

## Neutrality and reuse

Choose the best technically defensible solution regardless of whether it comes from the existing codebase, another open-source project, or a clean implementation. Do not preserve code because it already exists or because time was invested in it. Do not rewrite working code without a demonstrated benefit. Reuse, adapt, fork, or independently recreate techniques only after checking the exact code and asset licenses, notices, attribution, and redistribution restrictions. Free-to-download does not automatically mean open source.

## Evidence and safety

- Never invent test results, compatibility, hardware behavior, or completion.
- Distinguish automated simulation from physical MasterHUB acceptance and live Star Citizen validation.
- Keep third-party assets with uncertain or non-redistributable terms out of the public repository and installer.
- Keep work isolated; do not alter production, merge the existing draft PR, install on the user's PC, or perform irreversible operations without authorization.
- Preserve a clear record of changed files, commit IDs, checks run, failures, and remaining blockers.

## Completion definition

A task is complete only when its stated acceptance criteria pass, relevant regressions have been checked, and remaining limitations are explicitly documented. If a requirement cannot be physically or externally validated in the current environment, finish all available code, automated tests, and documentation, then identify the exact external acceptance step still required.
