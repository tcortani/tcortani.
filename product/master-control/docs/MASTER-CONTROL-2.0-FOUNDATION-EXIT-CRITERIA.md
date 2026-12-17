# Master Control 2.0 — Foundation Exit Criteria

This checklist defines the evidence required before the clean foundation can be treated as implementation-ready. It does not claim that any item has passed.

## Repository and preservation
- [ ] Work remains isolated on `master-control-2.0/clean-foundation`.
- [ ] Existing product branches, wrapper repository, and open pull requests remain untouched.
- [ ] The canonical application repository and solution entry point are documented.

## Build and test baseline
- [ ] Windows CI checks out the trailing-period repository name using an explicit workspace path.
- [ ] Release solution build completes on the branch.
- [ ] All existing automated test suites complete; failures are classified as regressions, baseline defects, or environment/tooling issues.
- [ ] Installer/profile validation runs independently and its prerequisites are explicit.
- [ ] CI artifacts/logs are retained sufficiently to reproduce failures.

## Product acceptance gates
- [ ] Physical device input/output behavior is verified against the actual Creator Kit, not inferred from abstractions.
- [ ] Main dial and Knob 1/2 preview/confirm behavior is tested, including cancellation and invalidation of dependent selections.
- [ ] Knob 3 has no executable mapping until each contextual action is verified against current game bindings.
- [ ] Slider assignments remain disabled until exact bindings, pickup behavior, OFF-zone disengagement, stale-readback handling, and safe failure behavior are validated.
- [ ] Dynamic icons are restricted to the five approved fresh telemetry states; unavailable/stale telemetry restores authored artwork.
- [ ] High-consequence actions cannot be triggered by profile or role selection.
- [ ] Windows buttons 12–14 remain Gmail, GitHub, ChatGPT; button 15 remains Reserved; no wizard is introduced.

## Review and release gates
- [ ] Changes receive a separate review pass against this checklist and the migration audit/manifest.
- [ ] No merge to the protected/default branch and no user-PC installation occurs without explicit user approval.
- [ ] A release candidate is not declared complete until build, tests, installer validation, and hardware acceptance evidence are all available.

## Current status
The checklist is a gate definition only. The first branch CI run exposed a Windows checkout-path failure caused by the repository's trailing-period name. The workflow was corrected to check out into an explicit `source` directory; that correction still requires a successful subsequent run.
