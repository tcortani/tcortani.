# Master Control — Windows and Star Citizen control deck

> **Release gate: NOT INSTALL-READY.** The execution branch builds and runs automated tests, but the full product pipeline is being brought onto this branch. The required 165 original 72×72 production PNGs are generated from the approved manifest by `GENERATE-ARTWORK.py` during the full product workflow, then decoded, uniqueness-checked, mapped, staged, and packaged. That generator and the full asset gate must pass before an installer or portable release can be produced. Do not treat a successful solution build as a finished package.

A Windows x64 application for the Cooler Master MasterHUB Creator Kit, based on the independent open-source MasterHub hardware engine.

## Included
- Self-contained Windows x64 installer and portable build.
- Eleven bundled profiles: **Windows Controls** plus ten Star Citizen profiles covering cockpit, on-foot, ground vehicles, mining, logistics, combat, racing, medical vehicles, and powered suits.
- Fifteen LCD keys per profile are configured in JSON. **Production artwork is incomplete:** the current manifest requires 165 unique 72×72 PNGs, and those assets are not present in this branch. Lucide icon previews and legacy artwork do not satisfy the production artwork gate.
- Star Citizen foreground detection and live vehicle identity drive profile selection. The main dial previews/selects the active vehicle profile and cycles six Command Bridge views; Knob 1 previews/confirms the job and Knob 2 previews/confirms a crew station. Knob 3 remains unassigned until a safe, verified function is defined.
- All five Ship Controls faders are assigned as 10-detent relative controls: Engines (F6 / Left Alt+F6), Shields (F7 / Left Alt+F7), Weapons (F5 / Left Alt+F5), Speed Limiter (Left Alt+mouse wheel), and Acceleration Limiter (Right Alt+mouse wheel). They send stepped inputs only while Star Citizen is foreground; they are **not analog axes**.
- Knob 1 previews/confirms the job; Knob 2 previews/confirms a crew station. Knob 3 and both rollers remain unassigned.

## Quick start and download

Start with [QUICKSTART.md](QUICKSTART.md). To get the latest tested Windows package:

1. Open the [Windows build and installer workflow](https://github.com/tcortani/tcortani./actions/workflows/master-control-build.yml).
2. Open the newest run marked **Success** (green check).
3. In **Artifacts**, download **Master-Control-Windows-x64**.
4. Extract the downloaded ZIP, then run `Master-Control-Setup-2.0.0-dev.exe`.

Only download an artifact from a successful run that completed the full artwork, packaging, and installer smoke-test stages. A green solution-build/automated-test CI run alone does not produce a validated release. GitHub Actions artifacts are retained for **90 days**; use the newest successful full product run rather than an older download.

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

- Automated: [Windows build and installer workflow](https://github.com/tcortani/tcortani./actions/workflows/master-control-build.yml) and the branch CI workflow. The full product workflow is now configured for `master-control-2.0/execution`.
- Local build/test: run `dotnet build MasterHub.slnx --nologo -c Release` and `./.github/scripts/run-tests.ps1` from the repository root on Windows.
- Profile validation: run `TEST-PROFILES.ps1`.

See [BUILD-AND-TEST.md](BUILD-AND-TEST.md).

## Important implementation boundary

The maintained engine fork reads Star Citizen's local gRPC telemetry stream and renders available ship/game data on the physical dial in Flight, Combat, Navigation, Ground, Engineering, and Tactical views. The integration is read-only and displays a no-telemetry state if the game API is unavailable. Faders send configured keyboard hotkeys. Knob 1 and Knob 2 provide the job and crew-station selectors; Knob 3 and both rollers remain unassigned.

## Testing limits

CI builds and tests the source, validates all eleven profile JSON files and their key/icon/fader assignments, and packages the installer. Automated checks cannot prove physical LCD rendering, module hot-plug, your personal in-game keybinds, or real-world fader feel. Those require testing with the actual Creator Kit and target PC. This project does not claim a finished analog-control implementation.

No firmware flashing, factory reset, or calibration writes are part of this project.

## Upstream attribution

The hardware engine is maintained in the [tcortani/tcortani. fork](https://github.com/tcortani/tcortani.), based on [Dreyark/MasterHub](https://github.com/Dreyark/MasterHub). The upstream MIT license and attribution notice are retained in the fork.
