# Master Control

Master Control is the Windows x64 application for the Cooler Master MasterHUB Creator Kit. This branch integrates the full application, Star Citizen product profiles, telemetry-aware presentation, and Windows packaging.

## Included profiles

The product ships with eleven profiles: ten Star Citizen profiles and one desktop profile.

- **Ship Controls** — spacecraft controls and Star Citizen Home/default profile.
- **Personal Controls** — on-foot Star Citizen controls; activates when Star Citizen is foreground.
- **Ground Rover**
- **Speeder Bike**
- **Racing Vehicle**
- **Industrial & Mining**
- **Cargo & Logistics**
- **Ground Combat**
- **Medical Ground**
- **Power Suit**
- **Windows Controls** — desktop startup/fallback profile when Star Citizen is not foreground.

All profiles preserve the existing 15-key layout and artwork style. Windows Controls keys 12–14 are Gmail, GitHub, and ChatGPT; key 15 is Reserved and unassigned.

## Control hierarchy

- Main dial: rotate to preview one of the ten Star Citizen profiles; press the same dial to confirm.
- Knob 1: rotate to preview a job; press Knob 1 to confirm.
- Knob 2: rotate to preview a station within the selected job; press Knob 2 to confirm.
- Knob 3: unassigned until a distinct, safe, supported contextual precision function is verified.
- Five physical sliders retain fixed positions. All Star Citizen slider targets remain unassigned until exact current-patch bindings and safe responses are verified. Windows Controls retains its desktop audio assignments.

Profile and role selection never arms or fires a high-consequence system. Weapon, ammunition, magazine, and ammo-warning telemetry is not shown on the Command Bridge.

## Telemetry and dynamic icons

Only fresh, reliable telemetry while Ship Controls is active can change these five key icons: LANDING, VTOL, NAV MODE, ENGINES, and SHIELDS. Unknown, stale, or unavailable data restores authored artwork. The Command Bridge is read-only and does not send game commands through telemetry.

## Build and download

The [Master Control Windows build workflow](https://github.com/tcortani/tcortani./actions/workflows/master-control-build.yml) builds and tests the solution, validates all eleven profiles, checks clean-install/profile behavior, publishes self-contained Windows x64 binaries, builds the installer, and runs installer smoke tests. Download a package only from the newest successful workflow run.

See [QUICKSTART.md](QUICKSTART.md), [BUILD-AND-TEST.md](BUILD-AND-TEST.md), and [StarCitizen/PROFILE-LAYOUT.md](StarCitizen/PROFILE-LAYOUT.md).

## Acceptance boundary

CI can validate source, profile files, installer behavior, and package contents. It cannot prove physical Creator Kit input/output, current live-game telemetry on the user's installed Star Citizen patch, or the user's personal keybindings. Those require acceptance testing on the target PC. No installation on the user's PC is authorized by a successful CI run.
