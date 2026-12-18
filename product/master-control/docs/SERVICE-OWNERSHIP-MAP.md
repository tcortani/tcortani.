# Master Control 2.0 — Service Ownership Map

Status: Initial source-level responsibility map  
Baseline inspected: Draft 2 integration-hardening branch

## Current ownership

| Concern | Current owner | Observed responsibility | 2.0 target owner |
|---|---|---|---|
| Dependency composition | `MasterHub.Avalonia/AppServices.cs`, `App.axaml.cs` | Registers most Core services and UI services; starts/stops app-wide services; owns shutdown sequence | Desktop host composes services; Application host owns startup/shutdown orchestration |
| Profile data and runtime selection | `MasterHub.Core/Profiles/ProfileService.cs` and partials | File paths, JSON read/write, migration, backups, quarantine, default selection, active profile, settings, drafts, import/export | `ProfileRepository` for persistence; `ProfileCoordinator` for policy and transitions |
| Foreground process detection | `MasterHub.Core/Profiles/SmartProfileService.cs` | Win32 foreground-window hook/safety polling, rule matching, emits target profile requests, restores configured fallback | Windows process adapter emits process/window events; `ProfileCoordinator` decides state |
| Device abstraction and lifecycle | `MasterHub.Core/Devices/IMasterHubManager`, `MasterHubManager` | Device discovery, HID access, hardware manager lifecycle and event surface | `DeviceSessionManager` with explicit connect/reconnect/dispose contract |
| UI/device event bridge | `MasterHub.Avalonia/Services/MasterHubDeviceService.cs` | Adapts manager events to Avalonia UI dispatcher | Desktop adapter subscribes to immutable Application snapshots |
| Star Citizen telemetry | `MasterHub.Core/StarCitizen/StarCitizenTelemetryService.cs` | Loopback gRPC HTTP/2 stream, protobuf frame parsing, typed snapshots, update event | `MasterControl.StarCitizen` transport/parser session; Application consumes typed state |
| Key actions | `MasterHub.Core/Actions` | Action models, action execution and input dispatch | Domain command definitions + Application `CommandRouter` + infrastructure executors |
| Rendering | `MasterHub.Core/Rendering`, Avalonia canvas view models | Image/icon resolution, rendering/cache, view-model composition | Rendering adapter isolated from Domain and telemetry; presentation owns composition |
| Persistence protection | `MasterHub.Core/Profiles/Backup`, `Security` | Backups, secret protection, profile/settings storage | Persistence adapter with versioned migrations, atomic writes, backup/restore |
| Packaging | `installer/MasterHub.iss`, repository workflows, wrapper scripts | Installer and portable build, profile seeding, update/clean-install behavior | One canonical Packaging pipeline consuming the unified product output |

## Concrete findings

### ProfileService is a high-risk responsibility cluster

Source inspection confirms that `ProfileService` currently owns `_activeProfileId` (persisted in `settings.json`) and `_transientActiveProfileId` (in-memory automatic selection). `GetActiveProfile()` resolves a live draft first, then the transient ID, then the persisted ID, then the first `IsDefault` profile. `SetActiveProfile(id, persist: true)` clears the transient ID and persists the ID; `persist: false` only changes the transient ID. `SetDefaultProfile()` changes `IsDefault` on profile files but does not itself select the profile.

The constructor creates the backup service, takes a daily snapshot, ensures profile directories/default profile, loads settings, and initializes drafts. `EnsureDirectoryAndDefaultProfile()` currently prefers the `windows-controls` profile at startup and writes it into the same persisted `_activeProfileId`. This behavior is the current desktop-startup policy, but it is not a separate Home/default concept. `GetActiveProfile()` also falls back to `IsDefault` if the saved ID is invalid, so a future schema/policy change must make this fallback explicit and deterministic.

`SaveSettings()` persists only `ActiveProfileId` for profile selection; there are no separate persisted `HomeProfileId` or `DesktopFallbackProfileId` fields today. This is the exact persistence seam for the 2.0 coordinator/repository boundary.

2.0 must separate at least:
- profile file persistence and schema migration;
- Home/default profile designation;
- current runtime active profile;
- desktop fallback profile;
- transient automatic profile transitions;
- draft preview state.

These values may be stored in a common schema, but they must have distinct names, owners, and tests.

### SmartProfileService and product transition coordination

`SmartProfileService` remains the Windows foreground watcher, rule matcher, de-duplicator, and generic fallback emitter. Its `FallbackProfileId` is intentionally configured by `ProfilesPageViewModel.GetFallbackProfileId()` to `windows-controls` for the Master Control product when that profile exists; other profile sets retain their established last-manual-pick fallback. Preserve this generic contract.

The new Core `StarCitizenProfileCoordinator` tracks the product's Star Citizen foreground context and validates the Personal/Ship opposite-profile toggle. `ProfilesPageViewModel` feeds automatic profile requests into it; `CanvasViewModel` routes the configured main dial `GoToProfile` through it and uses transient activation only for a validated in-game toggle. This closes the previously identified persistence defect without changing generic profile navigation.

The watcher deliberately ignores Master Control's own process to avoid switching while editing a profile and ignores zero/unknown foreground handles/process IDs. Preserve the editor guard. Explicit tests and hardware validation are still needed for foreground-loss representation, desktop shell focus, lock screen, and ordering against a physical dial press.

### App startup/shutdown is a second orchestration location

`App.axaml.cs` creates the DI container, creates the main window, starts plugins/API/macros/diagnostics, optionally connects integrations, and shuts down services and hardware in a long sequence of best-effort calls. 2.0 should have one application-host lifecycle with ordered startup and reverse-order shutdown, explicit failure policy, cancellation, and idempotent disposal. The Avalonia App should be a thin host.

### Device lifetime must remain single-owner

`MasterHubManager` owns low-level hardware management; `MasterHubDeviceService` bridges device events into Avalonia. The 2.0 design must define which service owns each handle and worker. UI adapters must never dispose a handle while a worker can still use it.

### Telemetry must not own profile selection

The telemetry service should publish fresh typed state only. It may change approved Ship Controls icons when the active profile is Ship Controls, but must never select profiles, execute actions, or mutate key assignments. Profile selection remains independent of telemetry availability.

## Recommended extraction order

1. Add characterization tests around current ProfileService and SmartProfileService behavior before changing it.
2. Extract a pure profile transition policy/state machine and test it independently.
3. Move persistence behind a repository interface without changing the on-disk schema initially.
4. Keep SmartProfileService's generic fallback behavior intact; consider moving only the product-specific foreground/profile transition subscription out of the ProfilesPageViewModel after characterization tests.
5. Introduce an application host that owns service startup/shutdown ordering.
6. Add typed device and telemetry snapshots to the application boundary; keep Avalonia dispatch at the edge.
7. Split Core into assemblies only when dependency direction and build tests demonstrate a benefit.

## Do not do yet

- Do not split the Core project into many new assemblies before interfaces and dependency direction are proven.
- Do not change the profile JSON schema and startup semantics in the same commit.
- Do not remove Smart Profiles or other existing features from the wider application; constrain only the Master Control product configuration.
- Do not treat a clean CI build as hardware validation.
