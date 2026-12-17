# Master Control — Windows and Star Citizen control deck

A Windows x64 application for the Cooler Master MasterHUB Creator Kit, based on the independent open-source MasterHub hardware engine.

## Included
- Self-contained Windows x64 installer and portable build.
- Three bundled profiles: **Ship Controls** (blue/cyan, Star Citizen Home/default), **Personal Controls** (amber/gold, on-foot game profile), and **Windows Controls** (desktop startup).
- Fifteen LCD keys in each profile, with bundled Lucide vector icons.
- Star Citizen automatically activates Personal Controls when `StarCitizen.exe` is foreground. Dial press switches between Personal Controls and Ship Controls; dial rotation cycles six Command Bridge views.
- Five Ship Controls faders send configured keyboard hotkeys only while Star Citizen is the foreground application. They are stepped hotkey controls, **not analog axes**.
- All three knobs and both rollers remain unassigned.

## Quick start and download

Start with [QUICKSTART.md](QUICKSTART.md). To get the latest tested Windows package:

1. Open the [Windows build and installer workflow](https://github.com/tcortani/tcortani./actions/workflows/master-control-build.yml).
2. Open the newest run marked **Success** (green check).
3. In **Artifacts**, download **Master-Control-Windows-x64**.
4. Extract the downloaded ZIP, then run `Master-Control-Setup-2.0.0-dev.exe`.

The workflow artifact contains the installer and portable package. Both include the application, profiles, default settings, and artwork. GitHub Actions artifacts are retained for **90 days**; use the newest successful run rather than an older download.

## First-run checklist

- Connect the Creator Kit and let Windows detect it.
- Install and launch Master Control.
- Confirm the 15 LCD keys and dial are detected.
- Windows Controls is the desktop default. Star Citizen automatically activates Personal Controls when `StarCitizen.exe` is foreground; press the dial to switch to Ship Controls.
- Verify each key against your current in-game Keybindings before relying on it.
- Test faders only in a safe situation after confirming the matching in-game increase/decrease bindings.
- Confirm the Command Bridge shows real telemetry when the local game API is available. Telemetry is optional; controls do not depend on it.

See [QUICKSTART.md](QUICKSTART.md) for the detailed sequence, [CUSTOMIZING-PROFILES.md](CUSTOMIZING-PROFILES.md) for adding profiles and changing artwork, and [StarCitizen/PROFILE-LAYOUT.md](StarCitizen/PROFILE-LAYOUT.md) for every configured binding.

## Build and validation

- Automated: [Windows build and installer workflow](https://github.com/tcortani/tcortani./actions/workflows/master-control-build.yml).
- Local build/test: run `dotnet build MasterHub.slnx --nologo -c Release` and `./.github/scripts/run-tests.ps1` from the repository root on Windows.
- Profile validation: run `TEST-PROFILES.ps1`.

See [BUILD-AND-TEST.md](BUILD-AND-TEST.md).

## Important implementation boundary

The maintained engine fork reads Star Citizen's local gRPC telemetry stream and renders available ship/game data on the physical dial in Flight, Combat, Navigation, Ground, Engineering, and Tactical views. The integration is read-only and displays a no-telemetry state if the game API is unavailable. Faders send configured keyboard hotkeys; knobs and rollers remain unassigned.

## Testing limits

CI builds and tests the source, validates both profile JSON files and their key/icon/fader assignments, and packages the installer. Automated checks cannot prove physical LCD rendering, module hot-plug, your personal in-game keybinds, or real-world fader feel. Those require testing with the actual Creator Kit and target PC. This project does not claim a finished analog-control implementation.

No firmware flashing, factory reset, or calibration writes are part of this project.

## Upstream attribution

The hardware engine is maintained in the [tcortani/tcortani. fork](https://github.com/tcortani/tcortani.), based on [Dreyark/MasterHub](https://github.com/Dreyark/MasterHub). The upstream MIT license and attribution notice are retained in the fork.
