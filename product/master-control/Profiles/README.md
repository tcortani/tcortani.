# Master Control profile bundle

The product bundle contains eleven profiles: ten Star Citizen profiles and Windows Controls.

- Ship Controls is the Star Citizen Home/default profile.
- Personal Controls activates when Star Citizen is foreground and provides the on-foot layout.
- Eight vehicle-class profiles are selected only from fresh, recognized vehicle telemetry.
- Windows Controls is the desktop startup/fallback profile whenever Star Citizen is not foreground.

A clean first install archives the existing `%APPDATA%\MasterHub` data and installs the approved product defaults. It does not import incomplete prior settings or profiles. An in-place update preserves user settings and profile customizations. The profile installer verifies the artwork source checksums before extracting/recoloring the 30 supplied PNGs.

## Windows Controls keys

Keys 12–14 are Gmail, GitHub, and ChatGPT. Key 15 is Reserved and has no action.

## Selector hierarchy

- Main dial: preview and confirm the Star Citizen vehicle/profile.
- Knob 1: preview and confirm the job.
- Knob 2: preview and confirm a station within that job.
- Knob 3: no action until a safe, supported contextual precision function is verified.

A selector preview is not an active selection. The same physical control confirms its own preview. Changing a parent selection invalidates incompatible child selections. Job/station choices are remembered per vehicle identity when available. Crew-seat identity is not inferred from telemetry; specialist roles remain manual and may require in-game station verification.

## Sliders

All five Star Citizen sliders remain unassigned in every Star Citizen profile. Candidate functions are design notes only and must not be treated as working controls until current-patch keybinds, target behavior, and safe pickup are verified. Discrete toggles stay on keys. The slider state machine includes OFF disengagement, hysteresis, and pickup behavior, but the product does not ship guessed Star Citizen targets.

Windows Controls retains its desktop audio slider assignments. The five physical slider positions do not move when profile assignments change.

## Telemetry display

Only fresh telemetry while Ship Controls is active can substitute the LANDING, VTOL, NAV MODE, ENGINES, and SHIELDS icons. Otherwise the authored profile artwork is shown. The Command Bridge does not display weapon names, readiness counts, magazine/ammunition counters, or ammo warnings. Telemetry is read-only and optional.

See [VEHICLE-PROFILE-LAYOUT.md](../StarCitizen/VEHICLE-PROFILE-LAYOUT.md) for vehicle profile keys, aliases, and specialist roles. See [CUSTOMIZING-PROFILES.md](../CUSTOMIZING-PROFILES.md) for ordinary profile and artwork edits.
