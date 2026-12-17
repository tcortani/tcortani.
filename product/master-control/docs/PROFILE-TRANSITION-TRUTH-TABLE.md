# Master Control 2.0 — Profile Transition Truth Table

Status: Acceptance contract; core policy tests and Windows package validation pass; physical acceptance pending  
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

## Current implementation and remaining gaps

1. The staged product profiles mark Ship Controls `IsDefault: true`; Windows Controls and Personal Controls are false. This is the Home/default designation.
2. `ProfileService.EnsureDirectoryAndDefaultProfile()` already forces Windows Controls into persisted `ActiveProfileId` on every launch when the product profile exists. This keeps the desktop runtime startup separate from the Ship Home/default designation.
3. `SmartProfileService` remains the foreground watcher and generic rule/fallback engine. The product's `ProfilesPageViewModel.GetFallbackProfileId()` chooses Windows Controls whenever it exists, so Star Citizen exit returns to Windows Controls in the normal product configuration. Generic profile sets retain their established fallback behavior.
4. `ProfilesPageViewModel` receives `AutoSwitchProfileRequested` and applies automatic selections with `SetActiveProfile(id, persist: false)`. The new `StarCitizenProfileCoordinator` is fed these observations and tracks whether Star Citizen is foreground.
5. The staged Ship and Personal profile JSON files already configure the main dial as opposite-profile `GoToProfile` actions. The canvas now routes this transition through the coordinator. While Star Citizen is foreground and the configured target is the opposite in-game profile, activation uses `persist: false`; all other `GoToProfile` actions retain their previous persistent behavior.
6. The coordinator, DI registration, dial route, and ProfileService restart/transient semantics have unit-test coverage; the full suite passed in Windows Actions run 50095408398. Product profile validation, profile install/update tests, Inno compile, and installer first-install/update/uninstall smoke tests also passed.
7. Remaining edge cases: foreground watcher behavior when the foreground handle/process is zero or unknown, the Master Control editor guard, foreground/encoder ordering on real hardware, and actual device telemetry/rendering. These still require Creator Kit acceptance testing.
8. Generic Smart Profile tests must continue to pass. Do not replace generic fallback semantics with a Master Control-only rule.

## Required implementation shape

- `StarCitizenProfileCoordinator` owns the product-specific Star Citizen foreground context and validates the Personal/Ship dial toggle.
- `SmartProfileService` remains the Windows foreground watcher and generic rule/fallback engine; the Master Control product configuration supplies Windows Controls as its fallback.
- `ProfileService` remains the persistence owner for Home/default metadata, persisted active profile, and the transient active profile. Keep Home/default, desktop startup, and runtime active state distinct.
- Automatic game transitions use transient activation and never overwrite the saved desktop startup choice or Home/default designation.
- The coordinator is thread-safe and rejects a dial toggle unless Star Citizen is foreground, the current profile is one of the two in-game profiles, and the configured target is the opposite in-game profile.
- Preserve generic `GoToProfile` behavior for all actions that are not this validated in-game toggle.
- Missing/invalid product profiles must be diagnosed and must never silently substitute an unrelated profile.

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
