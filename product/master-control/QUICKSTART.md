# Master Control quick start

This guide takes you from download to a cautious first in-game test. Keep your normal keyboard/controller controls available until the Creator Kit mappings have been verified.

## 1. Download and install

1. Open the [Windows build and installer workflow](https://github.com/tcortani/tcortani./actions/workflows/master-control-build.yml).
2. Open the newest run with a green **Success** status.
3. Scroll to **Artifacts** and download **Master-Control-Windows-x64**.
4. Extract the ZIP you downloaded.
5. Run `Master-Control-Setup-2.0.0-dev.exe` and follow the installer.

The package includes Master Control and Windows Controls and both Star Citizen profiles. Setup starts with clean MasterHub user data: if %APPDATA%\\MasterHub already exists, the installer moves that entire folder to a timestamped %APPDATA%\\MasterHub-backup-before-clean-install-* folder before installing. The old settings and profiles are not imported. The backup is retained in case you need to recover anything manually. A separate profile-install step is not required. The app is published self-contained for Windows x64, so a separate .NET runtime installation should not be needed.

If Windows displays a security prompt, verify that the installer came from the repository's successful workflow artifact before choosing whether to run it.

## 2. Connect and confirm the hardware

- Connect the MasterHUB base and the modules you intend to use.
- Launch Master Control.
- Confirm that the expected 15 LCD keys and rotary dial appear.
- If the hardware is not detected, stop here; do not change firmware, reset the device, or alter calibration as a troubleshooting shortcut.

## 3. Choose a profile

- **Star Citizen - Ship Controls** is the blue/cyan cockpit profile.
- **Star Citizen - Personal Controls** is the amber/gold on-foot/general in-game profile and activates when Star Citizen is foreground.
- Press the dial to switch between the two profiles.
- Rotate the dial to cycle the Command Bridge pages: Flight, Combat, Navigation, Ground, Engineering, and Tactical.

Windows Controls is a separate desktop profile. Star Citizen foreground detection activates Personal Controls, and the dial switches between the two Star Citizen profiles. Setup does not import the prior MasterHub settings or profiles; it archives the old data folder separately.

## 4. Verify key bindings before flying

Open Star Citizen's current **Options / Keybindings** screen and compare the configured keys with your actual bindings. The profiles are configurations, not a guarantee that every key matches your custom setup or the current game patch.

Test one key at a time in a safe location. Keep your keyboard/controller available. If an action does not match, correct the binding in Star Citizen or adjust the profile only after confirming which binding you want.

Personal Controls' INTERACT key is configured as a 500 ms hold. Confirm that hold behavior feels right before depending on it.

## 5. Understand and test the faders

Ship Controls has five faders configured as 10-detent keyboard controls:

| Fader | Increase hotkey | Decrease hotkey |
|---|---|---|
| Engines | F6 | Alt+F6 |
| Shields | F7 | Alt+F7 |
| Weapons | F5 | Alt+F5 |
| Speed limiter | Alt+F8 | Alt+F9 |
| Acceleration limiter | Alt+F10 | Alt+F11 |

These are **not analog axes** and do not read the game's current setting back into the slider. Moving a fader across detents sends the configured increase/decrease hotkey once per detent crossed. The app sends these hotkeys only while Star Citizen is the foreground application. Personal Controls leaves all five faders unassigned.

Before testing, confirm that each increase/decrease key is actually bound to the intended action in your current game settings. Test small movements first in a safe situation. If a hotkey is unbound or does something unexpected, stop using that fader until the binding is corrected.

All three knobs and both rollers are intentionally unassigned.

## 6. Telemetry and the Command Bridge

The Command Bridge reads the game's local telemetry service when that service is available. Telemetry is read-only and optional: it does not control the ship, and the LCD key profiles/fader hotkeys do not depend on telemetry.

The local Star Citizen telemetry interface is unofficial and can change between game versions. **Do not rely on old version-specific instructions, registry edits, environment-variable commands, or PTU workarounds.** First confirm that the current Star Citizen client/build exposes the local telemetry service and that any required setup is documented for that exact build by a current RSI source. Then launch the game and check the dial. If the service is unavailable, Master Control should show a no-telemetry/standby state rather than inventing readings. This does not by itself mean the key controls are broken.

## 7. First-session sign-off

Before relying on the setup, check each item:

- [ ] Master Control detects the Creator Kit and all intended modules.
- [ ] Both profiles load and dial press switches between them.
- [ ] Dial rotation changes the Command Bridge page.
- [ ] Every key tested matches its intended in-game action.
- [ ] The INTERACT hold behaves as expected.
- [ ] Each fader's increase/decrease binding is verified and tested with a small movement.
- [ ] Knobs and rollers remain unassigned.
- [ ] Telemetry either displays live data or clearly reports that it is unavailable.

## 8. Customize artwork or add profiles

You can change button icons/images and the rotary dial artwork inside Master Control, then create separate profiles for other games, apps, home-computer tasks, or family members. No code edit or rebuild is required for normal profile and image changes.

Follow the step-by-step [Customize buttons, dial artwork, and profiles](CUSTOMIZING-PROFILES.md) guide. Use a `.mhdeck` export when you want a backup that includes supported pictures; JSON exports settings only.

## Optional profile-only install

The separate `Master-Control-Profiles.zip` also performs a clean profile setup. Extract it and run `INSTALL-PROFILES.ps1`; any existing `%APPDATA%\\MasterHub` folder is moved to a timestamped backup folder and is not imported.
