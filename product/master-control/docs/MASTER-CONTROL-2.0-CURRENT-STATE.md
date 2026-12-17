# Master Control 2.0 — Current-State Repository Inventory

> Historical source-branch snapshot. This document records the repository state before migration to `master-control-2.0/clean-foundation`; it is not the current build or acceptance status. The current migration audit, manifest, and foundation exit criteria in this folder supersede this snapshot.

Status: Eight-profile vehicle expansion passed Windows CI and installer validation; physical Creator Kit acceptance pending  
Inspected: 2026-12-17; vehicle expansion validated by Windows Actions run 50116391971  
Scope: default branches of `tcortani/MasterHub` and `tcortani/tcortani.`

## Executive finding

The repositories are not two equal halves of one application.

- `tcortani/MasterHub` is currently a thin product wrapper: 23 tracked tree entries on `main`, mostly profile JSON, release scripts, docs, artwork archive references, and a Git submodule named `engine`.
- `tcortani/tcortani.` contains the full .NET application and hardware engine: 679 tracked files, 535 C# files, 97 Avalonia `.axaml` files, five project files, and two test projects (112 C# test files in the tree scan).
- The engine repository already has the solution, desktop app, CLI, core library, installer, docs, and CI. The MasterHub wrapper builds/publishes projects from its submodule.

This makes the full-solution repository the lower-risk canonical base for consolidation. Moving the entire engine into the thin wrapper would add churn without a demonstrated benefit.

## Repository facts

| Repository/ref | Observed state |
|---|---|
| `tcortani/MasterHub:main` | 23 tracked tree entries; default branch SHA `1176410e1a9d9fb3521bc487c538a04e10388168` |
| `tcortani/MasterHub` Draft 2 PR #2 | Open draft; head `15e60cc2c316be58cef05da2f8cfa69863321b1a`; pins engine revision `1c8a28730b21f0834d7526cdd0c4269f2c8b3773` |
| `tcortani/tcortani.:master` | 679 tracked files; current master SHA `bb97d069520fad96122dc60c29016f9de613ef0a` |
| `tcortani/tcortani.` Draft 2 PR #2 | Open draft; head `1c8a28730b21f0834d7526cdd0c4269f2c8b3773` |

The Draft 2 engine branch is a candidate migration source because it contains the current integration-hardening work. It is not silently treated as merged or as production master.

## Existing solution

The engine repository contains:

- `MasterHub.slnx`
- `MasterHub.Avalonia` — desktop UI, views, view models, app composition.
- `MasterHub.Core` — hardware drivers, HID transport, device manager, profile services, actions, rendering, integrations, telemetry, security, and system control.
- `MasterHub.Cli` — local CLI/API companion.
- `MasterHub.Core.Tests`
- `MasterHub.Avalonia.Tests`
- `installer/MasterHub.iss`
- CI and release workflows.
- Existing architecture, hardware protocol, privacy, security, roadmap, and contributor documentation.

The existing solution is therefore already a single .NET solution, but its responsibilities are concentrated heavily in Core and the desktop composition root. 2.0 should improve ownership boundaries incrementally rather than create many empty projects on day one.

## Observed responsibility hotspots

### Composition root

`src/MasterHub.Avalonia/AppServices.cs` registers the device manager, profile service, Star Citizen telemetry service, Windows services, integrations, rendering, actions, and many other services. It is the natural starting point for mapping dependency ownership and startup/shutdown lifetimes.

### Core library

`src/MasterHub.Core` currently combines:
- Domain/profile models and profile policy.
- Profile persistence, migration, backup, and credential protection.
- USB HID transport and Creator Kit device lifecycle.
- Action execution and command dispatch.
- Rendering and image/icon pipelines.
- Third-party integrations.
- Windows-specific monitoring and system controls.
- Star Citizen telemetry transport and parsing.

These are logical boundaries for future interfaces and tests, not an instruction to split everything into separate assemblies immediately.

### Profile lifecycle

`ProfileService` currently owns profile/settings file paths, JSON serialization, backup service construction, migrations, profile discovery, active-profile selection, and default-profile fallback. Its constructor also performs initialization. This is a high-value seam for a focused extraction of persistence from profile activation policy.

Accepted product policy: Ship Controls (`star-citizen-cockpit`) is Home/default (`IsDefault=true`); Windows Controls (`windows-controls`) is the persisted desktop startup profile; Personal Controls is the automatic Star Citizen foreground profile. Eight additional vehicle-class profiles are selected by fresh telemetry vehicle-name/class aliases. `ProfileService` keeps desktop startup separate from Home/default; all automatic game/vehicle selections remain transient.

### Device lifecycle and UI bridge

`MasterHubDeviceService` wraps `IMasterHubManager` and marshals device events onto Avalonia's dispatcher. This is a useful existing adapter boundary. The 2.0 work should verify whether lifecycle ownership is in the Core manager or desktop host and ensure handles/workers are disposed only after they stop.

### Star Citizen telemetry

`StarCitizenTelemetryService` lives in Core and currently exposes a typed snapshot and a read-only loopback gRPC stream. The Draft 2 engine branch adds the stronger parser/partial-section accumulator and freshness protections described in the 2.0 architecture proposal. Keep telemetry isolated from UI and command execution.

## Risks to validate before refactoring

1. **Repository baseline drift:** the wrapper main branch and engine master are not equivalent to the two Draft 2 PR heads. Record exact commits and submodule pointers before copying or merging any source.
2. **Profile policy ambiguity:** default profile, startup restoration, smart-profile fallback, manual activation, and game-exit behavior need one approved truth table.
3. **Core concentration:** `MasterHub.Core` currently has a broad dependency surface. Splitting it too aggressively could create churn and circular references.
4. **Desktop composition breadth:** AppServices currently knows about many subsystems. Extract orchestration only after mapping existing lifetimes and disposal behavior.
5. **Performance claims:** existing architecture documentation includes numeric memory/latency claims. Treat these as unverified until reproduced with a defined build, workload, and measurement method.
6. **Build configuration:** the current desktop project sets GC/PGO overrides. Benchmark the current baseline and default runtime settings before deciding whether those overrides help or hurt.
7. **Product scope:** the engine repository contains broader MasterHub functionality than the focused Master Control product. Consolidation must preserve the product's intended scope and must not accidentally expose or ship unrelated functionality.

## Recommended canonical migration source

Use `tcortani/tcortani.` as the candidate canonical repository because it already contains the complete application and hardware engine. Migrate the product-specific files from `tcortani/MasterHub` into it:

- Approved profile JSON and validation.
- Star Citizen artwork and asset mapping.
- Product-specific process/profile transition policy.
- Installer customization and first-install/update/uninstall safeguards.
- Release packaging and CI smoke tests.
- Product-facing documentation and quick start.

Preserve the standalone engine repository history, license, NOTICE, and upstream attribution. Preserve the wrapper repository and Draft 2 PRs until the unified product passes its migration gates.

## Implemented on `v2/unified-product-foundation`

- Expanded `StarCitizenProfileCoordinator` to own the ten-profile Star Citizen selector catalog, preserve game foreground context across all in-game profiles, and resolve live vehicle identities against profile-declared aliases.
- Wired the coordinator into the existing Smart Profile activation path and main dial `GoToProfile` handler. When Star Citizen is foreground and the configured target is the opposite in-game profile, the dial activation is transient (`persist: false)); ordinary `GoToProfile` actions remain persistent.
- Preserved the existing SmartProfileService watcher, the Master Control Windows fallback configuration, the existing foreground startup check, and generic Smart Profile behavior.
- Added unit tests for game entry/exit context, vehicle alias specificity, unknown telemetry safety, selector catalog order, dynamic ship-state icons, and ProfileService startup/Home-default separation.
- Migrated the original `Star-Citizen-Cockpit.mhdeck` and artwork source ZIP as binary Git blobs. The archive contains exactly 30 PNG images (15 Personal Controls and 15 Ship Controls), plus its README and checksum manifest.
- Updated the profile installer script to extract the artwork archive and copy the expected 30 images into the app-data asset structure.
- Updated the Inno Setup installer: a first install offers a default-selected clean-data task that archives orphaned prior `%APPDATA%\\MasterHub` data before seeding product profiles/settings; in-place upgrades preserve existing user settings and customized profiles; uninstall preserves user data.
- Added a clean default settings file that starts Windows Controls while leaving Ship Controls Home/default.
- Updated release packaging to stage profiles, settings, and artwork into the installer and portable ZIP.
- Added a Windows build/package workflow that builds the solution, runs tests, exercises profile install/clean-install scripts, compiles the installer, and performs an install/update/uninstall smoke test on a disposable runner.

## Vehicle-profile expansion staged on `v2/star-citizen-profile-expansion`

- Added eight editable vehicle profiles: Ground Rover, Speeder Bike, Racing, Industrial & Mining, Cargo & Logistics, Ground Combat, Medical Ground Vehicle, and Power Suit. Each has 15 mapped keys, Lucide artwork, a distinct accent, and profile-declared vehicle identity aliases covering current vehicle variants.
- Extended `ProfileModel` and `StarCitizenProfileCoordinator` to resolve live `ShipName`/`ShipClass` telemetry using the longest matching alias; a present but unclassified canonical class falls back to Ship Controls; absent/stale identity does not guess.
- Replaced the two-profile encoder toggle with an in-game profile browser: rotation previews, press selects, and press without a pending preview advances the Command Bridge view.
- Extended the dynamic icon resolver and tests for all five approved Ship Controls states.
- Changed installer and profile-seeding scripts to include all 11 JSON profiles; updated the installer smoke test to verify all profiles survive uninstall.
- Assigned Windows faders to master output, mic input, foreground-app volume, other-app audio, and Spotify. Personal Fader 3 remains blank; unsupported personal/vehicle analog functions remain unassigned.
- Updated profile catalog, quick-start, vehicle key/icon/alias map, and transition-policy documentation. Windows Actions run 50116391971 passed the full solution build, automated tests, profile/source validation, profile install/update tests, self-contained publishing, installer compilation, clean-install/update/uninstall smoke test, portable packaging, and artifact upload.
- Independently downloaded the artifact. Its SHA-256 matches GitHub's published digest; the portable package contains all 11 profiles, all 30 artwork PNGs with matching manifest hashes, both x64 executables, and Windows startup settings. No target-PC installation or physical Creator Kit test has occurred.

## Remaining release gates

- Windows Actions run 50095408398 passed on PR head `0e5313ae88d39de2d5fcb5f2b8c50e24f03551bc`: solution build, automated tests, product-profile validation, profile install/update tests, self-contained publish, artwork staging, Inno Setup compile, clean-install/update/uninstall smoke test, portable packaging, and artifact upload.
- The uploaded `Master-Control-Windows-x64` artifact was downloaded and inspected. It contains the 102.9 MB installer and 104.3 MB portable ZIP. The portable package contains both x64 executables, all three profiles, Windows Controls startup settings, and exactly 30 artwork PNGs. All 30 artwork hashes match the bundled manifest. The outer artifact SHA-256 matches GitHub's published digest.
- The unified-product PR remains draft and unmerged. Do not merge Draft 2 into production master or install on the user's PC without explicit approval.
- Physical Creator Kit behavior, live Star Citizen telemetry on the current patch, personal keybinds, LCD rendering, and fader response remain target-PC acceptance tests; CI cannot prove them.
