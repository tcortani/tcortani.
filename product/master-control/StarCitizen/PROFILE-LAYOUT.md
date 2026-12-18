# Star Citizen MasterHUB layout

All eleven shipped profiles (ten Star Citizen profiles plus Windows Controls) have 15 LCD keys with readable labels and icons. Ship Controls and Personal Controls additionally use the custom 30-PNG artwork set; the other profiles use bundled Lucide vector icons. Ship Controls remains the Star Citizen Home/default profile; Windows Controls is the active desktop runtime layout whenever Star Citizen is not foreground. The icon library is packaged with MasterHub; no separate image files are required.

## Visual design and legibility

- All profiles use high-contrast readable labels and a coordinated dark instrument style, with profile-specific accent colors.
- Accent colors communicate control families: cyan for navigation/communications, mint for flight/movement/engines, violet for imaging/precision, amber for utilities/power, and coral red for defensive/combat controls.
- Every assigned key has a readable word label and icon. Ship Controls and Personal Controls use the custom PNG artwork set; vehicle and specialist profiles use bundled Lucide vector icons. Labels remain visible alongside the icon.
- The fader indicators retain their own functional colors. The three-knob rings, circular dial, and base lightbar use hardware-supported lighting controls; the two-roller module has no RGB lighting and therefore has no color controls.

## Star Citizen profiles

- **Ship Controls** (`star-citizen-cockpit`): spacecraft cockpit and flight systems; Star Citizen Home/default profile.
- **Personal Controls** (`personal-controls`): on-foot movement, equipment, and weapons.
- **Ground Rover**, **Speeder Bike**, and **Racing Vehicle**: ground transport and racing.
- **Industrial Mining**, **Cargo Logistics**, **Ground Combat**, and **Medical Ground**: specialist vehicle roles.
- **Power Suit**: powered-suit operation.
- **Windows Controls** is the separate desktop startup/fallback profile.

The main dial previews/selects the active vehicle/profile and cycles Command Bridge pages. Knob 1 previews/confirms the job; Knob 2 previews/confirms a station within that job. Knob 3 remains unassigned until a safe, verified operational function is available.

For adding other game, home-computer, or family layouts, see the [customization guide](../CUSTOMIZING-PROFILES.md). It explains how to change button and dial artwork, create profiles, link apps for automatic switching, and package images with a profile.

## Ship Controls — 15 keys

| Position | Label | Configured key |
|---:|---|---|
| 1 | MOBIGLAS | F1 |
| 2 | STARMAP | F2 |
| 3 | COMMS | F11 |
| 4 | CAMERA | F4 |
| 5 | LANDING | N |
| 6 | VTOL | K |
| 7 | LIGHTS | L |
| 8 | DECOUPLE | C |
| 9 | NAV MODE | B |
| 10 | CHAFF | J |
| 11 | DECOY | H |
| 12 | GIMBAL | G |
| 13 | POWER | U |
| 14 | ENGINES | I |
| 15 | SHIELDS | O |

These are the configured profile bindings, not a claim that they match every player's current Star Citizen keybindings. Verify them in the game's Keybindings menu before relying on them.

## Personal Controls — 15 keys

| Position | Label | Configured key |
|---:|---|---|
| 1 | INTERACT | F (500 ms hold) |
| 2 | INVENTORY | I |
| 3 | MOBIGLAS | F1 |
| 4 | STARMAP | F2 |
| 5 | COMMS | F11 |
| 6 | CHAT | F12 |
| 7 | SIDEARM | 3 |
| 8 | PRIMARY | 1 |
| 9 | SECONDARY | 2 |
| 10 | GADGET | 4 |
| 11 | GRENADE | G |
| 12 | RELOAD | R |
| 13 | FLASHLIGHT | T |
| 14 | JUMP | Space |
| 15 | PRONE | Ctrl |

These are the configured profile bindings. Check the in-game Keybindings menu if custom binds or game updates have changed the defaults.

## Five faders

The Ship Controls profile assigns all five physical faders as 10-detent relative controls. Each detent crossed sends one configured increase/decrease input. Engines and Shields use keyboard hotkeys; Speed Limiter and Acceleration Limiter use their modified mouse-wheel bindings. These are **not analog axes**, do not transmit a continuous value, and do not read the game's current value back. Input is gated so events are sent only while Star Citizen is the foreground application.

| Fader | Increase | Decrease |
|---|---|---|
| Engines | F6 | Left Alt+F6 |
| Shields | F7 | Left Alt+F7 |
| Weapons | F5 | Left Alt+F5 |
| Speed limiter | Left Alt+Wheel Up | Left Alt+Wheel Down |
| Acceleration limiter | Right Alt+Wheel Up | Right Alt+Wheel Down |

Engines and Shields are now fader assignments; their dedicated LCD keys remain separate on/off controls. Personal Controls retains the approved on-foot layout: Fader 1 Optic Zoom (wheel), Fader 2 Weapon Zeroing (Page Up/Down), Fader 3 unassigned, Fader 4 Movement Speed (wheel), and Fader 5 Look Sensitivity marked unbound. These candidate on-foot functions still require confirmation against the user's installed game bindings. Test assigned faders with a small movement in a safe situation.

## Knobs and rollers

Knob 1 previews/confirms the selected job and Knob 2 previews/confirms a crew station within that job. The same knob press confirms its own pending choice; previews time out rather than silently applying. Knob 3 and both rollers remain unassigned until a distinct, safe, verified function is available.

## Rotary dial and circular HUD

- The rotary display is a **small circular screen**. The HUD is clipped to a circular active area so its artwork and text stay inside the round display.
- Rotate the dial to cycle Flight, Combat, Navigation, Ground, Engineering, and Tactical.
- Star Citizen foreground detection activates Personal Controls; press the dial to switch between Ship Controls and Personal Controls. Windows Controls returns when Star Citizen is no longer foreground.
- The HUD includes a segmented perimeter status ring for shields, engines, and weapons, with normal, caution/unavailable, and offline/critical visual states.
- Mode pages show available flight, combat, navigation, ground, engineering, and tactical telemetry.

## Telemetry and safety

The engine reads Star Citizen's local gRPC telemetry endpoint at `127.0.0.1:2942`. The integration is read-only: it does not read game memory, modify game files, or send controls through the telemetry API. If telemetry is unavailable, the HUD shows a no-telemetry or standby state rather than inventing readings. The local telemetry API is unofficial and patch-sensitive. Do not use old version-specific setup commands; confirm current requirements for the exact game build using current RSI documentation.

The faders send keyboard hotkeys, not analog axes. Keep existing keyboard/controller controls available until the bindings have been verified in-game and the physical MasterHUB has been tested.
