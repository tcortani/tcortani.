# Master Control 2.0 — Profile Transition Truth Table

Status: Acceptance contract for implementation and tests  
Baseline source inspected: Draft 2 integration-hardening branch

## Product profile identities

| Profile | ID | Product role |
|---|---|---|
| Ship Controls | `star-citizen-cockpit` | Star Citizen Home/default profile; editable primary Star Citizen profile |
| Personal Controls | `personal-controls` | Secondary Star Citizen profile; activated by Star Citizen foreground detection |
| Windows Controls | `windows-controls` | Desktop profile; active when Star Citizen is not the foreground game |

The profile's `IsDefault` designation and the runtime active profile are distinct concepts. Ship Controls is the product Home/default profile. Windows Controls is the desktop runtime profile when Star Citizen is not active. Do not conflate the Home/default designation with the profile that must be active on every desktop startup.

## Required transitions

| Current condition | Event | Required active profile | Persistence |
|---|---|---|---|
| Fresh first install, Star Citizen not foreground | Application starts | Windows Controls | Persist desktop runtime selection; preserve Ship Controls as Home/default designation |
| Existing install, Star Citizen not foreground | Application starts | Windows Controls unless a documented user-selected desktop policy explicitly overrides | Restore only a valid saved selection consistent with desktop context; do not silently force a game-only profile |
| Any profile, Star Citizen becomes foreground | Foreground process detected | Personal Controls | Transient automatic switch; do not overwrite the user's Home/default designation |
| Personal Controls active | Encoder press | Ship Controls | Transient in-session toggle |
| Ship Controls active | Encoder press | Personal Controls | Transient in-session toggle |
| Either Star Citizen profile active | Star Citizen loses foreground / exits | Windows Controls | Transient automatic switch; do not change Home/default designation |
| Star Citizen telemetry becomes stale/unavailable | Telemetry freshness expires/disconnects | Active profile unchanged; dynamic icons revert to authored artwork | No profile persistence change |
| Star Citizen telemetry resumes | Valid fresh telemetry arrives | Active profile unchanged; only approved live icons update | No profile persistence change |
| Application shuts down | Shutdown completes | No active runtime session | Persist only intentional user-selected profile state, never an automatic transient game switch as the Home/default profile |

## Dynamic icon constraints

Only the Ship Controls profile may display live telemetry icon substitutions, and only for the five approved states: LANDING (GearDeployed), VTOL (VtolDeployed), NAV MODE (MasterMode NAV/SCM), ENGINES (EnginesOnline), and SHIELDS (ShieldsOnline). Unknown, stale, disconnected, or unsupported values restore the profile's authored icon. Personal Controls and Windows Controls never receive these telemetry substitutions.

## Existing implementation gaps observed in Draft 2

1. The staged profile JSON has been corrected: Ship Controls `IsDefault: true`; Windows Controls and Personal Controls `IsDefault: false`. This is product data only; runtime behavior has not yet been changed.
2. `ProfileService` persists only `ActiveProfileId` and maintains a separate in-memory transient ID. Startup currently forces Windows Controls into the persisted active ID when that profile exists. `GetActiveProfile()` falls back to the `IsDefault` profile only when neither active ID resolves. The coordinator must preserve the desktop startup result without making Windows Controls the Home/default profile.
3. The generic `SmartProfileService` emits its configured `FallbackProfileId` when no rule matches. Importantly, the Master Control app layer already configures that fallback to `windows-controls` whenever that profile exists (`ProfilesPageViewModel.Smart.cs:GetFallbackProfileId`). Therefore the product-specific game-exit fallback is already substantially implemented in Draft 2; do not replace it with a new fallback policy without proving a gap. Older/user-created profile sets retain the last-manual-pick fallback.
4. `ProfilesPageViewModel.Smart.cs` subscribes to `AutoSwitchProfileRequested`, applies automatic selection with `SetActiveProfile(profileId, persist: false)`, and updates the canvas callback. `MainViewModel` calls `CheckForegroundWindowNow()` during startup, so the initial foreground context is checked. This is an existing event path and should be preserved or deliberately migrated into the coordinator.
5. The encoder press is not yet mapped to a Personal/Ship profile transition. The device bridge exposes both `DialPressed` and `KnobPressed`; `CanvasViewModel.ControlInput.cs` routes these to configured `PressAction` values. Identify which physical control is the accepted encoder and define whether its press action can be reserved/overridden for this product before changing it.
6. `SmartProfileService` ignores Master Control's own foreground process and ignores zero/unknown foreground handles/process IDs. Preserve the editor guard while testing how game exit and desktop focus loss are represented.
7. Existing generic Smart Profile tests assert restoration to a configured fallback. Preserve that generic service contract while adding product-specific tests that confirm the configured fallback is Windows Controls.

## Required implementation shape

- A single `ProfileCoordinator` owns Home/default designation, desktop runtime fallback, Star Citizen foreground transitions, encoder toggling, and restoration.
- Separate values must represent `HomeProfileId`, `DesktopFallbackProfileId`, and `ActiveProfileId`; none may be inferred from another.
- Automatic profile transitions are transient and must not overwrite the Home/default designation or saved manual preference.
- Manual selection and encoder toggling must have deterministic semantics, with no race between foreground events and encoder input.
- The coordinator must be idempotent: duplicate foreground notifications and repeated telemetry events do not cause extra profile writes or hardware reconfiguration.
- If a profile is missing, invalid, or fails validation, fall back safely to Windows Controls and report a diagnostic; never silently substitute an unrelated profile.

## Mandatory tests

- First launch with no settings and all three profiles installed.
- Restart with a previously persisted active profile.
- Star Citizen foreground activation to Personal Controls.
- Encoder toggle Personal -> Ship -> Personal.
- Star Citizen exit to Windows Controls from either in-game profile.
- Repeated foreground notifications without duplicate transitions.
- Manual profile selection while Star Citizen is not foreground.
- Star Citizen foreground event racing with encoder press.
- Missing/corrupt Ship, Personal, or Windows profile.
- Telemetry loss/resume does not change active profile.
- Application shutdown does not persist transient Personal/Ship activation over the Home/default designation.
