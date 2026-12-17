# Master Control 2.0 — Profile Coordinator Design

> Design note: this document describes the coordinator/state-ownership design, not a complete implementation claim. The current runtime also includes vehicle-class resolution and manual job/station selection; see the migration audit and transition truth table for the active acceptance contract.

Status: Design contract and runtime integration staged; Windows build/tests/installer smoke test passed; hardware acceptance pending  
Baseline: `draft-2/integration-hardening` (engine revision `1c8a28730b21f0834d7526cdd0c4269f2c8b3773`)

## Objective

Make one application-level component the authority for Master Control's three distinct profile policy roles (Home/default, desktop fallback, and active runtime selection) across the ten-profile Star Citizen catalog and Windows Controls. Preserve generic Smart Profiles behavior for other profiles/features unless a test proves the product configuration must adapt it.

## State model

The product policy distinguishes these independent values; the staged coordinator currently owns the foreground-context flag and validates the in-game toggle, while ProfileService remains the persistence owner:

| State | Meaning | Initial product value |
|---|---|---|
| `HomeProfileId` | Product's primary/default profile designation | `star-citizen-cockpit` |
| `DesktopFallbackProfileId` | Profile used when Star Citizen is not foreground | `windows-controls` |
| `ActiveProfileId` | Profile currently rendered and receiving device input | `windows-controls` on desktop startup |
| `ForegroundContext` | Whether Star Citizen is currently the foreground application | Determined by foreground adapter |
| `GameProfileSelection` | Last in-game profile selected by the encoder | Starts as Personal Controls on game entry |

The Home/default designation is profile metadata, not a command to activate that profile at desktop startup. Do not infer one of these values from another.

## Event contract

The coordinator accepts typed events, not Win32 handles or device-specific objects:

- `ForegroundChanged(processName, windowTitle)`
- `EncoderPressed`
- `ManualProfileSelected(profileId)` (existing UI/API behavior; semantics to be preserved and explicitly characterized)
- `ProfileSetChanged` (profile added, deleted, renamed, or reloaded)
- `ApplicationStarting` / `ApplicationStopping`

The Windows foreground watcher and physical-device adapter are event sources only. They do not decide the target profile. All state transitions are serialized through the coordinator so foreground notifications and encoder presses cannot race through separate owners.

## Product transition policy

1. Application starts with a valid product profile set and Star Citizen not foreground: activate Windows Controls. Keep Ship Controls marked as Home/default.
2. Star Citizen becomes foreground: activate Personal Controls.
3. While Star Citizen remains foreground, encoder press toggles Personal Controls and Ship Controls. The toggle is transient; it does not change Home/default or the desktop fallback.
4. Star Citizen loses foreground or exits: activate Windows Controls, regardless of which in-game profile was active.
5. Repeated foreground notifications for the same context are no-ops.
6. Telemetry freshness or connectivity changes do not alter profile selection.
7. Missing or invalid required product profiles produce a diagnostic and a safe Windows Controls fallback when available. Never substitute a random unrelated profile silently.
8. Application shutdown must not convert an automatic Personal/Ship selection into a new Home/default designation.

### Event ordering and races

- Process foreground changes and encoder presses must be processed by one serialized event loop/lock owned by the coordinator.
- A confirmed transition out of Star Citizen invalidates queued encoder toggles. The foreground observation is recorded synchronously before the UI-dispatched automatic profile activation; physical press/foreground ordering still requires Creator Kit acceptance testing.
- An encoder press is accepted only while the coordinator's foreground context is Star Citizen and the active profile is one of the two in-game profiles.
- A duplicate game-foreground event must not reset a user's current encoder-selected Ship Controls profile back to Personal Controls. Only an actual transition from non-game to game context selects Personal Controls.
- A duplicate non-game event must not trigger repeated profile writes or reconfiguration.

## Persistence boundary

Draft 2 currently has one persisted `ActiveProfileId` and one in-memory `_transientActiveProfileId`. It does not persist separate Home and desktop fallback IDs.

Initial 2.0 migration should avoid a broad profile JSON rewrite. Keep the existing profile files and their `IsDefault` metadata. Add a narrowly versioned application policy/settings representation only after characterization tests establish the compatibility behavior for existing settings files.

The coordinator must distinguish:
- product Home/default metadata (`IsDefault` / `HomeProfileId`);
- desktop runtime fallback (`DesktopFallbackProfileId`);
- current active runtime profile (`ActiveProfileId`);
- transient automatic transitions (not persisted as a manual preference).

A profile repository should own persistence and migration. The coordinator should call the repository through a small interface and should not read/write JSON or know file paths.

## Draft 2 source facts that constrain implementation

- `ProfileService` has persisted `_activeProfileId` and transient `_transientActiveProfileId`.
- `GetActiveProfile()` resolves a live draft, then transient ID, then persisted ID, then the first `IsDefault` profile.
- `SetActiveProfile(id, persist: true)` clears the transient ID and persists the selected ID; `persist: false` changes only the transient ID.
- `SetDefaultProfile()` updates profile `IsDefault` metadata independently of active selection.
- `EnsureDirectoryAndDefaultProfile()` currently prefers `windows-controls` at startup and stores that choice in `ActiveProfileId`.
- `SmartProfileService` owns Win32 foreground detection, rule matching, matched-rule de-duplication, and a mutable `FallbackProfileId`. It emits `AutoSwitchProfileRequested` for both matching rules and fallback restoration.
- The product layer already configures `FallbackProfileId` to `windows-controls` when that profile exists (`ProfilesPageViewModel.Smart.cs:GetFallbackProfileId`). Generic profile sets retain the last manually selected profile. This behavior already satisfies the product's Windows fallback requirement in the normal configured case and should be preserved, not reimplemented gratuitously.
- `ProfilesPageViewModel.Smart.cs` subscribes to `AutoSwitchProfileRequested`, activates automatic selections with `SetActiveProfile(id, persist: false)`, and updates the canvas. `MainViewModel` calls `CheckForegroundWindowNow()` during startup. This is the existing event path to migrate behind a coordinator, not an absent integration.
- The staged Ship Controls profile already configures the main dial press as `GoToProfile -> personal-controls`; Personal Controls configures it as `GoToProfile -> star-citizen-cockpit`. The main dial is therefore the intended in-game toggle in the product data. The hardware event path is `MasterHubDeviceService.DialPressed` -> `CanvasViewModel.ControlInput.OnDialPressed` -> configured `PressAction`.
- The current generic `GoToProfile` handler in `CanvasViewModel.KeyActions.cs` calls `_profileService.SetActiveProfile(targetProf.Id)` with the default `persist: true`. Thus the existing dial toggle persists the selected profile and clears any transient selection. This is a concrete product-policy mismatch: encoder transitions must be transient and must not rewrite the persisted desktop startup choice. Do not change all `GoToProfile` actions globally; introduce a product-specific dial transition path/action or coordinator route, preserving ordinary configured navigation semantics.
- `AppServices.cs` registers ProfileService and SmartProfileService as separate singletons; the product event subscription is owned by `ProfilesPageViewModel`, so transition orchestration currently sits in a UI view model rather than a single application-level coordinator.

## Implementation sequence

1. Finish call-site tracing: all `SetActiveProfile`, `SetDefaultProfile`, `FallbackProfileId`, `AutoSwitchProfileRequested`, and encoder/device press subscribers.
2. Add characterization tests for current ProfileService persistence/transient semantics and SmartProfileService rule behavior.
3. Add a pure coordinator transition-policy class with deterministic unit tests. No device or Win32 dependency in this class.
4. Add one adapter that translates foreground observations into coordinator events; preserve the existing Smart Profiles rule engine and Windows fallback configuration.
5. Route the already-configured main dial press through a product-specific transient transition. Keep generic `GoToProfile` persistence unchanged for ordinary profile navigation.
6. Integrate through DI and the canvas/profile activation path; remove duplicate transition ownership only after the new tests pass.
7. Run the Windows CI build/test workflow and package smoke tests before considering any merge or installation.

## Explicit non-goals

- No redesign of the 15-key layout or artwork.
- No weapon/ammunition telemetry features.
- No telemetry-driven profile switching.
- No premature multi-assembly split of Core.
- No installer or profile-schema rewrite in the same commit as the first coordinator.
- No physical hardware or live Star Citizen behavior claims based on CI alone.
