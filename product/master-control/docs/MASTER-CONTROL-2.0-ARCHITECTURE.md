# Master Control 2.0 — Architecture Foundation

Status: Draft architecture proposal  
Development branch: `v2/architecture-foundation`  
Baseline: current `main` plus preserved Draft 2 work; no production branch changes.

## Purpose

Master Control 2.0 is a deliberate architectural consolidation, not a blind rewrite. It should deliver one cohesive Windows application and one dependable release package while preserving proven behavior, artwork, profile data, and regression coverage from the existing implementation.

Draft 1, Draft 2, their branches, pull requests, and release artifacts remain historical reference points. This work does not overwrite or merge them.

## Product invariants

The following behavior must remain explicit acceptance criteria throughout the redesign:

- The Cooler Master Creator Kit remains the initial supported hardware target.
- The existing 15-key layout and approved artwork are preserved; no unsolicited layout redesign.
- Windows Controls, Personal Controls, and Ship Controls remain distinct editable profiles with deterministic transitions.
- **Ship Controls (`star-citizen-cockpit`) is the Star Citizen Home/default profile.** Personal Controls (`personal-controls`) is its secondary profile. Windows Controls remains the desktop profile and must not displace Ship Controls as the Star Citizen Home/default profile. Star Citizen process detection activates Personal Controls as the secondary in-game mode; the encoder press toggles between Personal Controls and Ship Controls; leaving Star Citizen returns to Windows Controls. Startup/fallback semantics must be implemented consistently with this policy and covered by one transition truth table.
- Buttons 12–14 in Windows Controls remain Gmail, GitHub, and ChatGPT; button 15 remains Reserved. No wizard button.
- Dynamic ship-state icons are limited to reliable live telemetry for LANDING, VTOL, NAV MODE, ENGINES, and SHIELDS while the Ship Controls profile is active. Unknown, stale, disconnected, or unsupported states restore the authored icon. Do not add weapon names, ammunition counters, warnings, or unapproved layout/readout changes.
- Telemetry is optional and read-only. Controls must remain usable if the game API is unavailable.
- Existing user settings and customized profiles survive normal updates and uninstall. First-install migration/reset behavior must be explicit, backed up, and recoverable.
- No firmware flashing, factory reset, calibration writes, or unsupported analog-axis claims.

## Target architecture

Use a single source repository for the complete product, with independently testable projects and clear dependency direction. "One package" means one versioned product and installer, not one giant assembly.

### Proposed solution boundaries

1. **MasterControl.Desktop** — Avalonia presentation, views, view models, accessibility, and UI composition. It must not own hardware protocol details or persistence policy.
2. **MasterControl.Application** — use cases and orchestration: app startup/shutdown, profile activation, process detection, device connection lifecycle, telemetry subscription, and command dispatch.
3. **MasterControl.Domain** — profile models, key/fader/knob definitions, active-profile policy, device capabilities, telemetry state, and validation rules. No UI or operating-system dependencies.
4. **MasterControl.Infrastructure.Windows** — Windows process detection, OS actions, startup integration, and Windows-specific persistence facilities.
5. **MasterControl.Hardware** — Creator Kit discovery, protocol transport, device sessions, input/output scheduling, reconnect handling, and hardware capability abstraction.
6. **MasterControl.StarCitizen** — telemetry transport, protobuf decoding, freshness/section accumulation, and typed ship-state mapping. No UI dependencies.
7. **MasterControl.Persistence** — versioned settings/profile storage, schema migration, atomic writes, backup/restore, and recovery.
8. **MasterControl.Packaging** — installer authoring, portable package assembly, assets, profile seeding, upgrade migration, and uninstall rules.

Projects may be combined where the existing codebase proves a separate assembly adds no value, but dependency boundaries and ownership remain enforced.

### Dependency direction

Presentation -> Application -> Domain.  
Infrastructure, Hardware, StarCitizen, and Persistence implement interfaces owned by Application/Domain.  
Packaging consumes published outputs and data assets; it does not become a runtime dependency.

No circular project references. No UI view model may directly parse telemetry or own device handles. No profile file or installer script may independently decide runtime active-profile policy.

## One owner for each state

Application orchestration is the single authority for transitions among process state, device state, telemetry availability, and active profile. State changes are explicit events/commands with timestamps and reason codes.

- **ProfileCoordinator** owns activation, fallback, auto-switch, manual selection, and restoration policy.
- **DeviceSessionManager** owns discovery, connection, reconnect, read/write workers, cancellation, and disposal.
- **TelemetrySession** owns stream lifecycle, partial-section freshness, stale-state expiry, and disconnect reset.
- **CommandRouter** validates commands against active profile, device capability, and application state before dispatch.
- **ProfileRepository** owns schema validation, atomic persistence, migration, and backup policy.

UI observes immutable snapshots. It does not become a second source of truth.

## Performance and reliability rules

- Prefer event-driven updates over polling where the underlying API supports it.
- Coalesce high-frequency telemetry and UI updates; never queue an unbounded backlog.
- Bound caches, queues, histories, and retained telemetry sections.
- Use cancellation-aware asynchronous I/O; never block the UI thread on device or telemetry work.
- Dispose device handles only after all workers using them have stopped.
- Make reconnect and shutdown idempotent.
- Treat unknown telemetry as unknown, not as a guessed boolean.
- Add diagnostics at subsystem boundaries; avoid silent catch blocks and avoid logging sensitive user data.
- Optimize only against repeatable measurements on representative hardware.

## Data and installation contract

- Define a versioned, documented profile/settings schema and explicit migration functions.
- Keep user data outside the application install directory.
- Normal upgrades preserve customized profiles and settings.
- First install over legacy data must create and verify a restorable backup before migration.
- Uninstall removes application binaries but preserves user-created data unless the user explicitly chooses a separate data-removal action.
- Installer smoke tests must run the actual compiled installer and uninstaller in an isolated Windows environment.
- Portable and installed builds must use the same profile schema and asset resolution rules.

## Consolidation strategy

The source inventory changes the consolidation recommendation: the current `tcortani/MasterHub` repository is a thin product wrapper (23 tracked tree entries on its default branch), while `tcortani/tcortani.` already contains the full .NET application and engine solution (679 tracked files, five project files, and two test projects). The full solution is already in the engine repository; the wrapper repository references it as a Git submodule.

**Preferred canonical source for 2.0: the existing full-solution repository, `tcortani/tcortani.`.** Bring the Master Control product-specific profiles, artwork, Star Citizen integration/configuration, release workflow, and installer packaging into that repository. This avoids copying hundreds of source files into a thin wrapper and avoids maintaining two parallel application roots. The canonical repository can be renamed later if desired, but repository renaming is not a prerequisite and must not be done casually.

Keep `tcortani/MasterHub` and its Draft 1 / Draft 2 branches as preserved historical/reference repositories until the unified build is proven and a deliberate retirement/redirect plan is approved. Retain the engine's MIT license, NOTICE, and upstream attribution in the canonical repository.

Do not remove the submodule from the wrapper or archive either repository until:
- all Master Control-specific assets, profiles, scripts, workflows, and installer behavior have been migrated and compared;
- all required license/notice material is retained;
- CI builds and tests the canonical solution from a clean checkout with no submodule dependency;
- the installer is reproducible from that clean checkout;
- rollback to the preserved Draft 2 artifact remains possible.

## Migration phases and exit gates

### Phase 0 — Baseline and acceptance contract
Inventory current projects, runtime ownership, profile semantics, tests, installer behavior, dependencies, and known hardware limitations. Record exact user-approved profile startup/default behavior before changing it.

Exit gate: architecture map, feature inventory, baseline test/build results, and signed-off acceptance matrix.

### Phase 1 — Unified repository foundation
Create the 2.0 solution/project structure in an isolated branch. Migrate source without behavior changes, preserve attribution, and establish one CI entry point.

Exit gate: clean checkout restores, builds, and runs the complete test suite without submodule initialization.

### Phase 2 — State and service boundaries
Introduce the ProfileCoordinator, DeviceSessionManager, TelemetrySession, CommandRouter, and persistence interfaces. Adapt existing proven implementations behind those boundaries rather than replacing them without evidence.

Exit gate: deterministic unit/integration tests for startup, process transitions, device loss/reconnect, telemetry stale/reset, profile switching, and shutdown.

### Phase 3 — Persistence and packaging
Unify schema/version migration, profile seeding, portable assets, installer update, backup/rollback, and uninstall preservation.

Exit gate: actual Windows installer install -> update -> uninstall tests pass from a clean runner, including legacy-data backup and custom-profile preservation.

### Phase 4 — Performance and hardware validation
Measure startup time, idle CPU, memory, UI latency, telemetry-to-icon latency, device reconnect time, and shutdown. Validate physical Creator Kit behavior and the user's Star Citizen build.

Exit gate: no regressions against the recorded baseline; all target-PC acceptance tests pass.

### Phase 5 — Release
Publish one signed/versioned product package, release notes, checksum, and recovery instructions. Keep Draft 1 and Draft 2 artifacts available for rollback/reference.

## Required validation matrix

| Area | Required evidence |
|---|---|
| Build | Clean Windows x64 restore/build/publish |
| Unit tests | Domain, profile policy, telemetry parser/freshness, persistence migrations |
| Integration tests | Process/profile transitions, device lifecycle, command routing |
| Hardware tests | Detection, all keys, dial, RGB, faders, reconnect, sleep/resume, shutdown |
| Telemetry tests | Live, partial frames, unknown fields, stale sections, disconnect, unsupported game build |
| Data safety | First-install backup, update preservation, rollback, uninstall retention |
| Packaging | Installed and portable builds from the same commit |
| Performance | Repeatable before/after measurements with stated hardware and workload |

## Explicit non-goals

- Replacing Avalonia or changing the visual design without measured need.
- Rewriting working protocol or parser code solely for stylistic consistency.
- Adding new hardware targets before the current Creator Kit path is reliable.
- Expanding telemetry-driven controls beyond the approved five states.
- Treating CI success as proof of physical hardware or live-game compatibility.
- Merging Draft 2 PRs as a prerequisite for 2.0. They remain preserved reference work.

## Immediate next work

1. Build a source-level inventory of both repositories and the submodule boundary.
2. Map current classes/files to the target ownership boundaries.
3. Resolve the profile startup/default acceptance requirement from the user's explicit clarification.
4. Establish baseline CI and performance measurements.
5. Implement Phase 1 as a no-behavior-change migration before architectural refactoring.
