# Master Control 2.0 — Profile Transition Truth Table

Status: Product behavior specification for `master-control-2.0/clean-foundation`; automated verification is being run on the isolated branch; physical Creator Kit acceptance remains pending.

## Product profile identities

| Profile | ID | Product role |
|---|---|---|
| Ship Controls | `star-citizen-cockpit` | Star Citizen Home/default profile; spacecraft cockpit and flight systems |
| Personal Controls | `personal-controls` | On-foot profile; activated when Star Citizen becomes foreground |
| Ground Rover | `ground-rover` | Wheeled/tracked ground transport |
| Speeder Bike | `speeder-bike` | Grav-lev and lightweight bike vehicles |
| Racing | `racing-vehicle` | Racing variants, with specific aliases taking priority over generic vehicle families |
| Industrial & Mining | `industrial-mining` | ROC/ROC-DS, ATLS GEO, and mining/industrial vehicles |
| Cargo & Logistics | `cargo-logistics` | Mule, CSV, ATLS cargo, and utility vehicles |
| Ground Combat | `ground-combat` | Tanks, anti-air, and combat vehicle variants |
| Medical Ground Vehicle | `medical-ground` | Ursa Medivac and medical ground transport |
| Power Suit | `power-suit` | ATLS IKTI and related powered suits |
| Windows Controls | `windows-controls` | Desktop startup/fallback profile |

Ship Controls remains `IsDefault: true`. Windows Controls remains the persisted desktop startup profile. The other Star Citizen profiles are secondary runtime profiles and do not replace the Home/default designation.

## Required transitions

| Current condition | Event | Required behavior | Persistence |
|---|---|---|---|
| Fresh first install, Star Citizen not foreground | Application starts | Windows Controls | Persist desktop runtime selection; preserve Ship Controls Home/default |
| Star Citizen becomes foreground | Foreground process detected | Personal Controls | Transient automatic selection |
| Personal Controls or another Star Citizen profile active | Fresh canonical vehicle class matches a profile alias | Select the most-specific matching vehicle profile | Transient automatic selection |
| Personal Controls or another Star Citizen profile active | Fresh canonical vehicle class is present but no alias matches | Fall back to Ship Controls so unrelated ground bindings are not left active | Transient automatic selection |
| Canonical class is absent; fresh ShipName matches a known alias | Telemetry update | Select the matching vehicle profile | Transient automatic selection |
| Canonical class is absent and ShipName is unknown/absent, or telemetry is stale/unavailable | Telemetry update | Keep current profile; do not guess | No profile change |
| Star Citizen foreground; no profile preview pending | Encoder rotates | Preview adjacent Star Citizen profile on dial display | No profile change |
| Star Citizen foreground; preview pending | Encoder rotates | Move preview to adjacent profile | No profile change |
| Star Citizen foreground; preview pending | Encoder pressed | Activate highlighted profile | Transient in-session selection |
| Star Citizen foreground; no preview pending | Encoder pressed | Advance Command Bridge page | No profile change |
| Any Star Citizen profile active | Star Citizen loses foreground/exits | Windows Controls | Transient automatic selection |
| Star Citizen telemetry becomes stale/unavailable | Freshness expires/disconnects | Active profile unchanged; Ship Controls dynamic icons revert to authored artwork | No profile persistence change |
| Application shuts down | Shutdown completes | No active runtime session | Do not persist automatic game/vehicle selection over desktop startup or Home/default |

## Vehicle-aware Smart Profile rules

Vehicle aliases are stored in each vehicle profile's `StarCitizenVehicleMatch` list. Fresh telemetry `ShipClass` is matched first; `ShipName` is used only when the canonical class field is absent, so a user-customized display name cannot override a known class. The longest matching alias wins so a specific variant such as a racing or combat model takes priority over its generic family. A present but unclassified canonical class falls back to Ship Controls. If the class field is absent, only a known ShipName alias selects a vehicle profile; an unknown display name, absent identity, stale data, or unavailable telemetry never guesses.

The general StarCitizen.exe foreground rule remains attached to Personal Controls. Vehicle profiles do not add competing process-only SmartRules because every vehicle runs under the same game process. They use the telemetry vehicle identity instead.

## Encoder behavior

- Rotation previews; it never activates.
- Press activates the currently previewed profile.
- A press without a pending preview advances the Command Bridge page, preserving access to its telemetry views.
- The selector includes Ship Controls, Personal Controls, and all eight vehicle profiles. Windows Controls is intentionally excluded from the in-game selector and remains the desktop fallback.
- Automatic telemetry selection is suppressed while a manual profile preview is pending.

## Dynamic icon constraints

Only Ship Controls may display live telemetry icon substitutions for LANDING (GearDeployed), VTOL (VtolDeployed), NAV MODE (MasterMode NAV/SCM), ENGINES (EnginesOnline), and SHIELDS (ShieldsOnline). Unknown, stale, disconnected, or unsupported values restore authored icons. Personal Controls, vehicle profiles, and Windows Controls never receive these substitutions.

## Fader policy

- All five Ship Controls faders remain unassigned until current-patch bindings, target behavior, and safe response are verified.
- Windows Controls assigns master output, microphone input, foreground-app volume, other-app audio, and Spotify process volume.
- All five Personal Controls faders remain unassigned until current-patch bindings, target behavior, and safe response are verified.
- All vehicle-profile faders remain unassigned until a vehicle-specific supported function and safe response are proven.
- No fader is represented as a true analog axis. Discrete toggles remain on keys, not sliders.

## Required implementation shape

- `StarCitizenProfileCoordinator` owns the in-game profile catalog, foreground context, and longest-alias vehicle resolver.
- `SmartProfileService` remains the Windows foreground watcher and generic process-rule/fallback engine.
- `ProfileService` remains the persistence owner. Automatic game/vehicle profile transitions and encoder selection are transient.
- The canvas handles encoder preview/selection and applies only profiles present in the approved selector catalog.
- The local telemetry service remains read-only. It does not send game control actions.
- Generic Smart Profile behavior and ordinary `GoToProfile` actions remain intact.

## Mandatory tests

- First launch and desktop startup with Ship Controls still Home/default.
- Star Citizen foreground activation to Personal Controls and exit to Windows Controls.
- Stable selector order includes all ten Star Citizen profiles and excludes Windows Controls.
- Encoder rotation previews without activation; press selects; press without preview advances Command Bridge.
- Known vehicle aliases select the most-specific profile; unknown/stale/unavailable identities never guess.
- Manual selection is not immediately overwritten by the same telemetry identity.
- Telemetry loss/resume does not change profile and dynamic icons revert correctly.
- All 11 profile files are installed by both the profile script and the compiled installer.
- Normal updates preserve customized profiles/settings; uninstall preserves all profiles and user data.
- Physical dial, key mappings, live vehicle detection, and LCD rendering pass acceptance on the target Creator Kit and current Star Citizen build.
