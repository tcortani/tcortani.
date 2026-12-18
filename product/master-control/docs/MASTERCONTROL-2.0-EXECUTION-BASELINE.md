# MasterControl 2.0 — Execution Baseline and Audit Record

**Branch:** `master-control-2.0/execution`  
**Base commit:** `91fb14ee4cd0638329b1d0fc188ab26fc66a4441` from `design/profile-visual-system`  
**Audit date:** 2026-12-18  
**Production branch:** unchanged  
**PR #6:** remains draft and unmerged.

## Repository decision

Use `tcortani/tcortani.` as the canonical 2.0 source repository. It contains the full .NET/Avalonia application, hardware engine, CLI, installer, and two test projects. `tcortani/MasterHub` is a thin wrapper with product profile files, scripts, docs, and an engine submodule. Keeping the complete product in the full-solution repository avoids maintaining parallel source roots. Preserve the wrapper and its Draft 1 / Draft 2 history until a clean unified build and release are proven.

## Preserved foundation

- .NET 10 / Avalonia desktop application.
- Core library and CLI.
- Core and Avalonia automated test projects.
- Native Win32 USB HID transport and MasterHUB module manager.
- Star Citizen local gRPC telemetry client and protobuf parser.
- Section-aware telemetry accumulator with freshness expiry.
- Star Citizen profile and role-selection coordinators.
- Five-fader pickup/detent state machine.
- Dial profile preview and telemetry renderer.
- 11 shipped profile JSON files (Windows, ship, personal, and eight specialist vehicle/profession profiles).
- Current 165-key artwork manifest and fail-closed validator.
- Windows CI, packaging, profile install, and installer smoke-test scripts.
- Preserved historical research packet, now copied into this execution branch.

## Confirmed current source state

### Automated CI run 50324381417

GitHub Actions run:
https://github.com/tcortani/tcortani./actions/runs/50324381417

Observed on the PR #6 head:
- .NET solution build: PASS, one Avalonia obsolete-property warning.
- Avalonia tests: 338 passed, 0 failed.
- Core tests: 1,253 passed, 0 failed.
- Profile validation: PASS for all 11 profiles.
- Artwork validator negative tests: 14 passed.
- Full artwork manifest enforcement: FAIL because the first required production PNG is absent.
- Package/install/installer stages: skipped after the fail-closed artwork gate.

This is a successful build/test run but a failed release pipeline. It is not an install-ready package.

### Artwork gate

The manifest specifies 11 profiles × 15 keys = 165 unique production assets. The validator requires actual decoded 72×72 PNG files, exact manifest mappings, and unique visual pixel content. The audited PR reports zero production PNGs present and zero profile mappings to the new proposed paths at the time of its cross-check. No placeholder, legacy asset, manifest entry, or contact sheet counts as a completed asset.

### Current code-level observations

- `StarCitizenTelemetryService` is read-only and hard-coded to `127.0.0.1:2942`. It does not yet discover current service descriptors, dynamically enumerate actions, or implement the newly reported LAN/API action capability.
- `StarCitizenTelemetryAccumulator` merges non-null partial section fields and clears section data after three seconds. This needs regression tests for false/zero values, section independence, expiry, out-of-order data, and reconnect reset.
- `StarCitizenFaderPickupState` implements an OFF zone, pickup, six discrete levels (0–5), five transitions, and hysteresis. The game-side keybinding/action semantics and physical slider response remain unverified.
- `StarCitizenProfileCoordinator` resolves profile aliases from telemetry and retains manual selection policy. Role selection is intentionally manual because current telemetry cannot reliably identify every crew station.
- `ButtonImageRenderer.CommandBridge` contains the 240×240 dial telemetry and preview renderers. Physical image persistence and display refresh remain unverified.
- `MasterHubManager` contains native device handles, polling, input events, and a LED scheduler. Protocol behavior still requires real hardware acceptance.
- Current profile files use `masterhub-asset:` image references; these must resolve to actual packaged assets. Profile JSON validity alone does not establish image availability.

## Migration inventory (first pass)

| Feature | Best known implementation | Automated tests | Physical / live validation | Decision |
|---|---|---:|---:|---|
| Desktop app and UI | Avalonia app in canonical repo | Yes | Not applicable | Preserve |
| Core actions/integrations | MasterHub.Core | Yes, broad coverage | Partial / not all | Preserve and isolate boundaries |
| HID transport and module manager | Native C# HID implementation | Some | Not complete | Preserve, audit protocol, add harness |
| Smart-key images | Skia renderer + HID image transfer + asset manifest | Some renderer/bridge tests; manifest validator | Not complete | Improve; release blocker until assets exist and persist |
| Profile catalog | 11 JSON profiles + coordinator | Yes, profile validation | Not complete | Preserve and validate actions/assets |
| Fader mapping | Pickup/detent state machine | Yes | Not physically/in-game validated | Preserve; verify bindings and safety |
| Dial selection | Preview/confirm renderer and coordinator | Partial | Not physically validated | Preserve and test |
| Knob 1/2 roles | Role-selection coordinator | Yes | Not physically validated | Preserve |
| Knob 3 and rollers | No approved Star Citizen contextual use | Configuration tests partial | Not validated | Leave unassigned |
| Telemetry | Read-only loopback gRPC parser and accumulator | Yes | Current build unknown | Preserve and extend discovery |
| Installer/migration | Inno Setup + PowerShell scripts | Smoke scripts exist | Latest CI gated before package | Improve; no release claim |
| New research | 16-document research packet | Not applicable | Not applicable | Preserve and extend |

## Current known blockers

1. **Production artwork:** all 165 required assets must be created, mapped, validated, and packaged.
2. **Current game API:** exact Dec. 18 post-patch build, service registration, schema, and actions are not verified. Existing parser is pinned to an earlier community schema.
3. **Hardware acceptance:** actual Creator Kit has not been exercised in this environment; image persistence, RGB, dial, knobs, faders, rollers, reconnect, and sleep/resume remain unverified.
4. **Binding verification:** user-specific keybind XML and actual game controls are not available to this remote source audit. Do not assign new high-impact controls based on guessed defaults.
5. **Installer validation:** package steps were skipped by the artwork gate. Fresh install, upgrade preservation, rollback, and uninstall retention still need a successful Windows CI run.
6. **Personal Controls request:** inspect the 15 physical-key actions and labels against the previously approved Equipment / Gadget 2 change before modifying the profile. Do not guess which key positions correspond to the requested items.

## Non-negotiable safety boundary

No production branch was changed, PR #6 was not merged, and no user computer or installed application was modified. This execution branch is isolated. Do not claim a physical or live-game test based on a CI simulation.
