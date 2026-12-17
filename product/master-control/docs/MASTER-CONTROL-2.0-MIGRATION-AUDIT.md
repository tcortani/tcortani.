# Master Control 2.0 — Source and Migration Audit

Audit date: 2026-12-17  
Audit scope: existing product wrapper, full application repository, and the current unified-product development branch.  
Purpose: establish a verified migration baseline before any new 2.0 feature implementation.

## Executive decision

Do not create a second copy of the entire application repository. The repository audit shows that `tcortani/MasterHub` is a thin product wrapper with an `engine` Git submodule pointing to `tcortani/tcortani.`. The latter already contains the complete .NET/Avalonia application, hardware engine, tests, installer, and CI.

The lower-risk path is to use the full application repository as the canonical source and develop on an isolated 2.0 branch. This branch, `master-control-2.0/clean-foundation`, is based on the preserved `draft-2/integration-hardening` branch at commit `1c8a28730b21f0834d7526cdd0c4269f2c8b3773`, which is the closest verified full-application baseline for the staged Master Control work. The existing unified-product branch and wrapper repository remain untouched as reference history. A separate GitHub repository would duplicate the complete application source and create a second maintenance/CI surface without a demonstrated technical benefit.

This is a clean development baseline, not a claim that the application has been rewritten or that hardware acceptance has passed.

## Repository facts verified

| Repository/ref | Observed facts |
|---|---|
| `tcortani/MasterHub` | Thin product wrapper; `.gitmodules` defines `engine` at the path `engine`, pointing to `https://github.com/tcortani/tcortani..git`. |
| `tcortani/MasterHub:v2/architecture-foundation` | Contains the initial 2.0 architecture and current-state documents. |
| `tcortani/tcortani.` | Full application repository: Avalonia desktop app, Core library, CLI, installer, CI, documentation, and test projects. |
| `tcortani/tcortani.:v2/unified-product-foundation` | Inspected at commit `311f958f7a007f342206aa6212bbedc6d2d35d5f`; contains product profiles, artwork source archive, product scripts, architecture docs, and Star Citizen integration. Draft PR #3 remains open and unmerged. |
| `tcortani/tcortani.:master-control-2.0/clean-foundation` | New isolated working branch based on `draft-2/integration-hardening` (`1c8a28730b21f0834d7526cdd0c4269f2c8b3773`) with this audit committed on top. No existing branch was overwritten. |

The full application tree inspected on the unified-product branch contained 724 tracked entries. It already has the product-specific configuration and implementation needed to serve as a migration reference.

## Current implementation: verified status

### Already present in the reference branch

- Ten-profile Star Citizen selector catalog: Ship Controls, Personal Controls, and eight vehicle-class profiles.
- Vehicle identity resolution from fresh telemetry, with canonical class preferred over display name and longest matching alias preferred.
- Main dial preview-and-confirm vehicle/profile selection.
- Job and crew-station catalog under each supported vehicle profile.
- Job and station preview-and-confirm logic in `StarCitizenRoleSelectionCoordinator`.
- Saved job/station selections keyed by profile and, when available, vehicle identity.
- Knob 1 rotation/click routed to job preview/confirmation; Knob 2 routed to station preview/confirmation.
- Main dial and Knob 1/2 selection displays render previews and confirmations, then return to the Command Bridge.
- Five-slot Star Citizen fader pickup state with an OFF zone, pickup baseline, detents, hysteresis, and unit tests.
- Dynamic Ship Controls icon overrides limited to LANDING, VTOL, NAV MODE, ENGINES, and SHIELDS; non-live or non-Ship states clear the overrides.
- Eleven product profile JSON files with fifteen keys each, per-profile accent colors, and Lucide icons for the vehicle profiles.
- Windows Controls profile assignments for Gmail, GitHub, ChatGPT, and a reserved fifteenth key are part of the staged product configuration.
- Existing Creator Kit device abstraction exposes key, slider, roller, knob rotation/press, dial rotation/press, and LED/image APIs.
- The profile artwork source archive is staged in the product assets. Existing product documentation records 30 source PNGs; the archive and installed artwork still require a fresh content/hash verification during migration.

### Partially implemented or not yet meeting the approved product contract

1. **Role-specific sliders are not implemented as working contextual controls.** `StarCitizenRoleFaderCatalog` supplies advisory labels. `ApplyRoleFaderConfiguration` still takes executable targets from the profile JSON. The eight vehicle profiles currently have all five slider targets set to `None`.
2. **Ship Controls retains legacy fader assignments.** Its staged profile assigns a process target for WEAPONS and two limiter actions. WEAPONS is a discrete toggle, not a continuous fader function, and the limiter bindings have not been verified against the user's current in-game keybind configuration.
3. **The role-fader candidate catalog contains an incorrect control type.** It labels one pilot fader `WEAPONS TOGGLE`; binary toggles belong on buttons, not continuous faders. This candidate must be removed from slider design.
4. **Knob 3 is not yet a contextual precision control.** In the reference code it falls through to ordinary configured knob actions. The approved role-specific function, display label, and safe click behavior are not implemented.
5. **Job/station preview is implemented in the Core coordinator and canvas view model, but role/station catalogs are still a fixed hand-authored catalog.** Vehicle compatibility and actual in-game station availability require validation; current telemetry does not identify the user's active crew seat.
6. **Profile and runtime state ownership remains split.** `ProfileService` owns file persistence, backups, migrations, default selection, persisted active profile, and transient active profile. `SmartProfileService` detects foreground processes and emits profile requests. Product transitions and hardware input are still substantially orchestrated from UI view models.
7. **Fader safety is currently a relative detent/hotkey model, not native analog-axis control.** The pickup state is useful and tested, but target readback, role-specific bindings, and actual game response must be validated before a slider is assigned.
8. **LED APIs exist, but physical zone support and all profile lighting effects remain hardware acceptance items.** JSON color values and successful CI validation do not prove every physical zone behaves independently on the user's Creator Kit.
9. **Telemetry snapshot data includes fields beyond the approved display scope.** The product UI must continue to expose only approved, verified states and must not introduce weapon names, ammunition counters, or warnings.

## Keep / refactor / rebuild inventory

### Keep after source-level review and regression tests

- Creator Kit HID/protocol implementation and device manager.
- Existing Avalonia UI framework and proven canvas/key rendering pipeline.
- Existing profile serialization, import/export, backup, recovery, and migration code as compatibility references.
- Star Citizen telemetry transport, protobuf parsing, section accumulator, and freshness logic.
- Five-state ship icon resolver and its tests.
- Existing profile JSONs, Lucide icon mappings, and artwork archive, after asset and license/hash verification.
- Installer authoring and CI workflow structure, after fixing and revalidating the failing install test.
- Existing automated tests as regression coverage; retain useful assertions but revise assertions that encode rejected product decisions.

### Refactor behind explicit ownership boundaries

- Profile persistence versus Home/default, desktop fallback, active runtime profile, and transient selection policy.
- Foreground process detection versus product-specific profile transition policy.
- Device session lifetime, reconnect, cancellation, event routing, and shutdown.
- Telemetry session freshness and immutable state publication.
- Command routing and safety validation for all hardware inputs.
- Canvas view-model responsibilities: hardware event routing, profile transitions, role selection, telemetry rendering, and UI state currently overlap.
- Product profile configuration and validation so that candidate labels cannot be mistaken for executable assignments.

### Rebuild as clean 2.0 behavior

- One authoritative application-level state coordinator for profile/vehicle/job/station context.
- A single hierarchical selector state machine: main dial = vehicle/profile; Knob 1 = job; Knob 2 = station; each turn previews and that same control's click confirms.
- Contextual Knob 3 precision adjustment with role-specific label; no assignment unless a real, safe, supported function is verified. Click reset/recenter only where the game supports a verified safe operation.
- Five fixed physical sliders with contextual assignments by vehicle/job/station. Assign only verified continuous or safely stepped controls. Keep unsupported sliders unassigned. Binary toggles remain buttons.
- Fader OFF disengagement and soft pickup must not change the game's current target on entry or write zero. If target state cannot be read or safely tracked, remain disengaged until pickup.
- A clear telemetry dashboard that returns after selector confirmation, distinguishes unavailable/stale/unsupported data, and never treats old values as live.
- Profile-specific neon rendering that keeps dark surfaces near-black and symbols/labels high-contrast; functional status indicators may override profile colors.
- Deterministic startup and transition behavior with distinct Home/default, desktop fallback, and active runtime profile values.

## Product acceptance contract to carry forward

- Ship Controls is the Star Citizen Home/default profile.
- Windows Controls is the desktop startup/fallback profile whenever Star Citizen is not foreground.
- Personal Controls is the on-foot/secondary Star Citizen profile.
- Vehicle profiles are selected by reliable fresh vehicle identity; specialist job/station choices remain manual until telemetry reliably identifies the operator seat.
- Windows Controls keys 12–14 are Gmail, GitHub, and ChatGPT; key 15 is Reserved. Do not add the wizard.
- Preserve the existing fifteen-key layout and artwork style.
- Dynamic Ship Controls icon changes are limited to the five approved live states.
- Do not add weapon names, magazine/ammunition counters, warnings, or layout/readout redesign.
- All three physical knobs have click switches. Knob 1 and Knob 2 are hierarchical selectors; Knob 3 is a contextual adjustment control only when verified.
- Five physical sliders remain in fixed positions; assignments vary by selected vehicle/job/station. Unsupported functions stay unassigned.
- High-consequence controls must be explicitly labeled and require deliberate activation. Selecting a profile or role must never arm or fire a system.
- Never claim Creator Kit or current-patch Star Citizen compatibility until tested on the user's actual hardware and installed game build.

## CI baseline and blocking failure

The latest observed Windows Actions run for the reference branch was run `50146017892` on commit `311f958f7a007f342206aa6212bbedc6d2d35d5f`.

- Full solution build completed.
- Avalonia tests: 335 passed, 0 failed.
- Core tests: 1,203 passed, 0 failed.
- Product profile validation passed for all eleven profiles.
- The workflow failed in `TEST-INSTALL-PROFILES.ps1`, invoked through `TEST-INSTALL-PROFILES.ps1 -BundlePath ./product/master-control`. The install script's runtime `Add-Type` compilation at `INSTALL-PROFILES.ps1:94` could not resolve `System.Drawing.Rectangle` because the dynamic compilation did not reference `System.Drawing.Primitives`. This is a concrete CI blocker; it must be fixed and rerun rather than treated as a successful installer validation.

No target-PC installation or physical Creator Kit acceptance is implied by these CI results.

## Immediate next steps

1. Preserve this audit as the migration baseline.
2. Build a complete file-by-file migration manifest from the reference branch into the clean-foundation branch, including license/NOTICE retention and binary artwork hashes.
3. Characterize the current startup/profile transitions and hardware event lifetimes with tests before moving behavior.
4. Port only reviewed, proven components and product assets into the clean-foundation branch.
5. Establish clean-checkout build/test CI on the new branch.
6. Correct the install-script `System.Drawing.Primitives` reference issue and require a passing install/update/uninstall smoke test.
7. Implement the approved contextual fader and Knob 3 behavior only after current game bindings are verified.
8. Keep the old product branch and wrapper repository unchanged as rollback/reference sources.

## Explicit non-claims

This audit does not claim that the approved role-specific fader mappings, contextual Knob 3 behavior, physical RGB zoning, live-game telemetry, or installer acceptance are complete. It does not authorize installation on the user's PC, merge of the existing draft PR, deletion of either repository, or retirement of the wrapper repository.
