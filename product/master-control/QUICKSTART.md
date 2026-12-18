# Master Control quick start

This guide takes you from download to a cautious first in-game test. Keep your normal keyboard/controller controls available until the Creator Kit mappings have been verified.

## 1. Download and install

1. Open the [Windows build and installer workflow](https://github.com/tcortani/tcortani./actions/workflows/master-control-build.yml).
2. Open the newest run with a green **Success** status.
3. Scroll to **Artifacts** and download **Master-Control-Windows-x64**.
4. Extract the ZIP you downloaded.
5. Run `Master-Control-Setup-2.0.0-dev.exe` and follow the installer.

The package includes Master Control, Windows Controls, and all ten Star Citizen profiles. The installer seeds them automatically. On a clean first install, existing %APPDATA%\\MasterHub data is archived to a timestamped backup before new defaults are seeded; old settings and profiles are not imported. A separate profile or artwork download is not required. The app is self-contained for Windows x64.

## 2. Connect and confirm the hardware

- Connect the MasterHUB base and the modules you intend to use.
- Launch Master Control.
- Confirm that the expected 15 LCD keys and rotary dial appear.
- If the hardware is not detected, stop here; do not change firmware, reset the device, or alter calibration as a troubleshooting shortcut.

## 3. Understand the profiles and encoder

The included Star Citizen profiles are:

- **Ship Controls** — spacecraft cockpit and flight systems; Home/default profile.
- **Personal Controls** — on-foot movement, equipment, and weapons; activates when Star Citizen becomes foreground.
- **Ground Rover** — wheeled/tracked ground transport.
- **Speeder Bike** — grav-lev and lightweight bikes.
- **Racing** — dedicated racing variants.
- **Industrial & Mining** — ROC/ROC-DS, ATLS GEO, and mining/industrial vehicles.
- **Cargo & Logistics** — Mule, CSV, ATLS cargo, and utility carriers.
- **Ground Combat** — tanks, anti-air, and combat variants.
- **Medical Ground Vehicle** — Ursa Medivac.
- **Power Suit** — ATLS IKTI and related powered suits.

Windows Controls is the separate desktop startup/fallback profile. The encoder behaves as a profile browser while Star Citizen is foreground:

1. Turn left/right to preview the previous/next profile on the circular display.
2. Press to activate the highlighted profile.
3. Press without a pending preview to advance the Command Bridge telemetry page.

A recognized, fresh telemetry vehicle class can automatically select its matching vehicle profile. The canonical class is matched first; the display name is used only if the class field is absent. An identified but unclassified canonical class returns to Ship Controls. An unknown display name without a class, absent identity, or stale telemetry leaves the current profile unchanged.

## 4. Verify key bindings before gameplay

The vehicle profiles use the documented default ground-vehicle controls where available: W/S drive, A/D steering, X brake, Left Shift boost, Space horn, F4 camera, Z freelook, Y exit seat, F1 MobiGlas, F2 Starmap, F11 toggle cursor input, Right Alt+K port lock, and Right Alt+R systems ready. Some specialized vehicle actions vary by vehicle and game patch.

Open Star Citizen's current **Options / Keybindings** screen and compare the configured keys with your actual bindings. The profiles are configurations, not a guarantee that every key matches your custom setup or the current game patch.

Test one key at a time in a safe location. Keep your keyboard/controller available. If an action does not match, correct the binding in Star Citizen or adjust the profile only after confirming which binding you want.

Personal Controls' INTERACT key is configured as a 500 ms hold. Confirm that hold behavior feels right before depending on it.

## 5. Understand and test the faders

**Ship Controls** uses all five physical faders as 10-detent relative controls:

| Fader | Increase hotkey | Decrease hotkey |
|---|---|---|
| Engines | F6 | Left Alt+F6 |
| Shields | F7 | Left Alt+F7 |
| Weapons | F5 | Left Alt+F5 |
| Speed limiter | Left Alt+Wheel Up | Left Alt+Wheel Down |
| Acceleration limiter | Right Alt+Wheel Up | Right Alt+Wheel Down |

Engines and Shields are now assigned to faders; their dedicated LCD keys remain separate on/off controls. These faders are not analog axes and do not read the game's current setting back. Moving across detents sends the configured increase/decrease hotkey or modified mouse-wheel event once per detent crossed. The app sends these hotkeys only while Star Citizen is the foreground application.

**Windows Controls** faders are assigned to master output, microphone input, foreground-app volume, other-app audio, and Spotify volume. The Spotify fader only affects Spotify when it has an active audio session.

**Personal Controls** uses Fader 1 for Optic Zoom (wheel), Fader 2 for Weapon Zeroing (Page Up/Down), leaves Fader 3 blank, uses Fader 4 for Movement Speed (wheel), and marks Fader 5 Look Sensitivity as unbound. Confirm these candidate actions against your installed game bindings before relying on them. Vehicle profiles also leave faders unassigned until there is a validated vehicle-specific use.

Knob 1 previews/confirms the selected job and Knob 2 previews/confirms a crew station. Knob 3 and both rollers remain unassigned until a distinct, safe, verified function is available.

## 6. Telemetry and dynamic icons

The Command Bridge reads the game's local telemetry service when available. Telemetry is read-only and optional: it does not control the ship, and the LCD key profiles/fader hotkeys do not depend on telemetry.

When live data is fresh, Ship Controls can change the icons for LANDING, VTOL, NAV MODE, ENGINES, and SHIELDS. Unknown, transitional, stale, or unavailable data restores the authored artwork rather than guessing.

The local Star Citizen telemetry interface is unofficial and can change between game versions. If the service is unavailable, Master Control should show a no-telemetry/standby state rather than inventing readings. That does not by itself mean the key controls are broken.

## 7. First-session sign-off

Before relying on the setup, check each item:

- [ ] Master Control detects the Creator Kit and all intended modules.
- [ ] All ten Star Citizen profiles and Windows Controls load.
- [ ] Dial rotation previews profiles and dial press selects the preview.
- [ ] A press without a preview advances the Command Bridge page.
- [ ] Vehicle-aware auto-selection activates only for recognized live vehicle identities.
- [ ] Every key tested matches its intended in-game action.
- [ ] The INTERACT hold behaves as expected.
- [ ] Ship and Windows faders have the intended behavior; unsupported personal faders remain blank.
- [ ] Dynamic Ship Controls icons change only with fresh telemetry.
- [ ] Telemetry either displays live data or clearly reports that it is unavailable.

## 8. Customize artwork or profiles

You can change button icons/images and the rotary dial artwork inside Master Control, then create additional profiles for other games, apps, home-computer tasks, or family members. No code edit or rebuild is required for normal profile and image changes.

Follow the step-by-step [Customize buttons, dial artwork, and profiles](CUSTOMIZING-PROFILES.md) guide. Use a `.mhdeck` export when you want a backup that includes supported pictures; JSON exports settings only.

See [VEHICLE-PROFILE-LAYOUT.md](StarCitizen/VEHICLE-PROFILE-LAYOUT.md) for the vehicle key/icon/alias maps.
