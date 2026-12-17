# Master Control quick start

This guide covers installation and a cautious first session. Keep your normal keyboard/controller controls available until the Creator Kit and current game bindings have been verified.

## 1. Download and install

1. Open the [Master Control Windows build workflow](https://github.com/tcortani/tcortani./actions/workflows/master-control-build.yml).
2. Open the newest run marked **Success**.
3. Download the **Master-Control-Windows-x64** artifact.
4. Extract the artifact ZIP and run `Master-Control-Setup-2.0.0-dev.exe`.

The installer includes the application, eleven profile files, settings defaults, and artwork. On a clean first install, existing `%APPDATA%\MasterHub` data is archived before new defaults are installed; incomplete prior settings and profiles are not imported. In-place updates preserve existing user settings and profile customizations.

## 2. Confirm the hardware

- Connect the Creator Kit and intended modules.
- Launch Master Control.
- Confirm the expected 15 LCD keys, five sliders, three knobs, and main dial are detected.
- Do not change firmware, factory-reset the device, or alter calibration as a shortcut for troubleshooting.

## 3. Understand the profiles

The ten Star Citizen profiles are Ship Controls, Personal Controls, Ground Rover, Speeder Bike, Racing Vehicle, Industrial & Mining, Cargo & Logistics, Ground Combat, Medical Ground, and Power Suit. Windows Controls is the separate desktop profile.

Ship Controls remains the Star Citizen Home/default profile. Windows Controls is the active desktop startup/fallback profile. When `StarCitizen.exe` becomes foreground, Personal Controls activates automatically. Fresh recognized vehicle telemetry can select the matching vehicle profile; stale or unknown telemetry must not guess.

The main dial is the Star Citizen profile selector:

1. Rotate to preview an adjacent Star Citizen profile.
2. Press the same dial to confirm the preview.
3. With no preview pending, a dial press advances the Command Bridge page.

Knob 1 previews jobs and confirms with its own press. Knob 2 previews stations within the confirmed job and confirms with its own press. Knob 3 remains unassigned. Job and station selections are manual where the game telemetry does not reliably identify the active operator seat.

## 4. Verify key bindings

Profile JSON files contain intended mappings, not a guarantee that they match every custom keybind or the current game patch. Compare the keys with Star Citizen's current Options / Keybindings screen and test one action at a time in a safe location.

High-consequence controls must remain deliberate key actions. Selecting a profile, job, or station must never arm or fire a system.

## 5. Sliders and knobs

The five physical sliders retain their fixed positions. **All Star Citizen profile sliders are deliberately unassigned** until exact current-patch game bindings, supported continuous/stepped behavior, target readback, and safe pickup behavior are verified. A candidate label is not an executable mapping. Binary toggles do not belong on sliders.

The slider safety logic includes OFF disengagement, hysteresis, and pickup baselines. However, no Star Citizen slider target is enabled in the shipped profiles at this stage.

Windows Controls retains its desktop audio assignments: master output, microphone input, foreground-app volume, other-app audio, and Spotify volume.

Knob 1 and Knob 2 are the job/station selectors. Knob 3 has no action until a verified contextual precision function is approved. Unsupported controls remain unassigned.

## 6. Dynamic icons and telemetry

Only these five Ship Controls icons may change from fresh, reliable telemetry: LANDING (gear state), VTOL, NAV MODE (NAV/SCM), ENGINES, and SHIELDS. If telemetry is unknown, stale, or unavailable, authored artwork is restored.

The Command Bridge is read-only. It does not control the ship and does not display weapon names, weapon readiness counts, magazines, ammunition counters, or ammo warnings. Telemetry availability is patch-sensitive and is not required for ordinary key actions.

## 7. First-session checklist

- [ ] The Creator Kit and intended modules are detected.
- [ ] All ten Star Citizen profiles and Windows Controls load.
- [ ] Ship Controls is marked Home/default; Windows Controls is desktop fallback.
- [ ] Windows Controls keys 12–14 open Gmail, GitHub, and ChatGPT; key 15 is Reserved/unassigned.
- [ ] The main dial previews and confirms profiles.
- [ ] Knob 1 previews/confirms jobs; Knob 2 previews/confirms stations.
- [ ] Knob 3 and all Star Citizen sliders remain unassigned.
- [ ] Keys match the current in-game bindings.
- [ ] Dynamic Ship Controls icons change only from fresh telemetry.
- [ ] Unavailable telemetry is clearly reported rather than estimated.

See [PROFILE-LAYOUT.md](StarCitizen/PROFILE-LAYOUT.md) and [VEHICLE-PROFILE-LAYOUT.md](StarCitizen/VEHICLE-PROFILE-LAYOUT.md) for the profile catalog and configured key maps.
