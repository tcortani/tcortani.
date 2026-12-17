# Star Citizen vehicle profile layouts

These eight profiles extend Ship Controls and Personal Controls. All use the existing 15-key Creator Kit layout. Key artwork is provided by the bundled Lucide icon library; no separate image download is required. The main dial previews all ten Star Citizen profiles and activates the preview when pressed.

Vehicle-aware Smart Profile selection uses fresh telemetry `ShipName` and `ShipClass` fields. The canonical `ShipClass` is matched first; `ShipName` is used only when the class field is absent, so a user-customized display name cannot override a known class. The longest matching alias wins, so a specific variant is not swallowed by a generic family. An unrecognized but non-empty canonical `ShipClass` falls back to Ship Controls so unrelated ground controls are not left active. If the canonical class is absent, a known display-name alias can still select a ground profile; an unrecognized display name alone never guesses. Absent or stale telemetry leaves the current profile unchanged.

The current ground-vehicle roster includes wheeled ground vehicles, grav-lev bikes, racing variants, mining/industrial vehicles, cargo/construction vehicles, anti-air and combat vehicles, medical vehicles, and powered suits.

## Fader assignments

- **Ship Controls:** 1 Engines, 2 Shields, 3 Weapons, 4 Speed Limiter, 5 Acceleration Limiter. Speed and acceleration limiter controls use the agreed custom in-game hotkeys.
- **Personal Controls:** 1 Optic Zoom (mouse wheel), 2 Weapon Zeroing Distance (Page Up/Down), 3 Unassigned, 4 Movement Speed (mouse wheel), 5 Look Sensitivity is visibly marked unbound. Star Citizen exposes look sensitivity as a settings value, not a keyboard action that Master Control can safely drive; it must not be represented as working until a supported in-game control exists.
- **Vehicle-specific profiles:** all five faders remain unassigned until each vehicle's actual supported controls and Master Control's input path are verified. Do not copy Ship Controls or Personal Controls assignments into vehicle profiles by default.
- Treat the five physical fader positions as stable hardware; their logical targets are profile-specific. Assign only genuinely continuous or safely stepped variables. Do not use a fader for a binary toggle that belongs on a key.
- **Ground Rover:** investigate throttle/drive-rate and braking/retarding variables first. Steering is a candidate only if the vehicle exposes a usable axis and the device mapping is practical.
- **Speeder Bike:** investigate forward thrust/speed and any supported hover/vertical-thrust or maneuvering axes. Do not assume a wheeled-vehicle brake or steering model applies.
- **Racing:** investigate throttle and brake modulation first; consider another driving variable only if it is exposed as an axis and provides a meaningful advantage.
- **Industrial & Mining:** investigate mining-laser power/energy and other continuous mining-tool controls. Discrete mining modes and module selection remain buttons.
- **Cargo & Logistics:** investigate continuous tractor-beam controls such as range or strength only if the relevant vehicle/tool exposes them. Cargo interaction and discrete grid operations remain buttons.
- **Ground Combat:** investigate supported turret/aim zoom or other continuous vehicle-weapon controls. Do not map weapon selection, firing modes, or toggles to sliders.
- **Medical Ground:** do not assume the vehicle has a continuous medical control. Leave all faders unassigned unless an actual supported variable is found.
- **Power Suit:** investigate suit movement or tool-control variables only where the suit exposes a supported axis. Keep equipment selection and discrete actions on keys.
- These are role-based investigation targets, not confirmed bindings. Until validated in the current game build and the user's control configuration, the profile JSON must retain TargetType None for those faders. A profile may legitimately use fewer than five faders.
- **Fader safety applies to every assigned profile:** the bottom zone is OFF/disengaged, not zero. Entering OFF must stop sending changes without altering the current in-game value. Re-engagement must use safe pickup/soft takeover to avoid a sudden jump. Use hysteresis; if the current target cannot be read or safely tracked, remain disengaged until a safe pickup condition is established. This behavior is a required design item and is not yet implemented.
- Personal fader wheel actions emit actual mouse-wheel events only while Star Citizen is the foreground application. Page Up/Down are sent as game scan-code hotkeys.
 See the [ground vehicle catalog](https://starcitizen.tools/Land_vehicles) for the current model/role list and [default keybind guide](https://starcitizen.tools/Keybinds) for baseline controls.

## Ground Rover

**Automatic vehicle aliases:** `ursa`, `ursa fortuna`, `lynx`, `cyclone`, `cyclone rn`, `ptv`, `stv`, `spartan`, `utv`, `auxilia`, `little guy`, `g12`, `pelican`, `mtc`

| Key | Action | Default binding | Artwork |
|---:|---|---|---|
| 1 | MOBIGLAS | `F1` | `scan-eye` |
| 2 | STARMAP | `F2` | `map` |
| 3 | CURSOR | `F11` | `mouse-pointer` |
| 4 | CAMERA | `F4` | `camera` |
| 5 | DRIVE FWD | `W` | `arrow-up` |
| 6 | REVERSE | `S` | `arrow-down` |
| 7 | STEER LEFT | `A` | `arrow-left` |
| 8 | STEER RIGHT | `D` | `arrow-right` |
| 9 | BRAKE | `X` | `pause` |
| 10 | BOOST | `LeftShift` | `zap` |
| 11 | HORN | `Space` | `volume-2` |
| 12 | FREELOOK | `Z` | `scan-eye` |
| 13 | EXIT SEAT | `Y` (hold 500 ms) | `log-out` |
| 14 | PORT LOCK | `RightAlt+K` | `lock` |
| 15 | SYSTEMS READY | `RightAlt+R` | `power` |

## Speeder Bike

**Automatic vehicle aliases:** `dragonfly`, `nox`, `nox kue`, `hoverquad`, `pulse`, `x1`, `x1 force`, `ranger cv`

| Key | Action | Default binding | Artwork |
|---:|---|---|---|
| 1 | MOBIGLAS | `F1` | `scan-eye` |
| 2 | STARMAP | `F2` | `map` |
| 3 | CURSOR | `F11` | `mouse-pointer` |
| 4 | CAMERA | `F4` | `camera` |
| 5 | DRIVE FWD | `W` | `arrow-up` |
| 6 | REVERSE | `S` | `arrow-down` |
| 7 | STEER LEFT | `A` | `arrow-left` |
| 8 | STEER RIGHT | `D` | `arrow-right` |
| 9 | BRAKE | `X` | `pause` |
| 10 | BOOST | `LeftShift` | `zap` |
| 11 | HORN | `Space` | `volume-2` |
| 12 | FREELOOK | `Z` | `scan-eye` |
| 13 | EXIT SEAT | `Y` (hold 500 ms) | `log-out` |
| 14 | PORT LOCK | `RightAlt+K` | `lock` |
| 15 | SYSTEMS READY | `RightAlt+R` | `power` |

## Racing

**Automatic vehicle aliases:** `cyclone rc`, `ranger rc`, `pulse lx`, `x1 velocity`, `g12r`, `dragonfly black`, `dragonfly star kitten`, `dragonfly yellowjacket`

| Key | Action | Default binding | Artwork |
|---:|---|---|---|
| 1 | MOBIGLAS | `F1` | `scan-eye` |
| 2 | STARMAP | `F2` | `map` |
| 3 | CURSOR | `F11` | `mouse-pointer` |
| 4 | CAMERA | `F4` | `camera` |
| 5 | DRIVE FWD | `W` | `arrow-up` |
| 6 | REVERSE | `S` | `arrow-down` |
| 7 | STEER LEFT | `A` | `arrow-left` |
| 8 | STEER RIGHT | `D` | `arrow-right` |
| 9 | BRAKE | `X` | `pause` |
| 10 | BOOST | `LeftShift` | `zap` |
| 11 | AUTO BRAKE | `C` | `gauge` |
| 12 | HORN | `Space` | `volume-2` |
| 13 | FREELOOK | `Z` | `scan-eye` |
| 14 | PORT LOCK | `RightAlt+K` | `lock` |
| 15 | EXIT SEAT | `Y` (hold 500 ms) | `log-out` |

## Industrial & Mining

**Automatic vehicle aliases:** `roc`, `roc-ds`, `atls geo`, `harvester`, `raptor`

| Key | Action | Default binding | Artwork |
|---:|---|---|---|
| 1 | MOBIGLAS | `F1` | `scan-eye` |
| 2 | STARMAP | `F2` | `map` |
| 3 | CURSOR | `F11` | `mouse-pointer` |
| 4 | CAMERA | `F4` | `camera` |
| 5 | DRIVE FWD | `W` | `arrow-up` |
| 6 | REVERSE | `S` | `arrow-down` |
| 7 | STEER LEFT | `A` | `arrow-left` |
| 8 | STEER RIGHT | `D` | `arrow-right` |
| 9 | BRAKE | `X` | `pause` |
| 10 | BOOST | `LeftShift` | `zap` |
| 11 | MINING MODE | `M` | `hammer` |
| 12 | GIMBAL | `G` | `crosshair` |
| 13 | MODULE 1 | `LeftAlt+1` | `zap` |
| 14 | MODULE 2 | `LeftAlt+2` | `zap` |
| 15 | EXIT SEAT | `Y` (hold 500 ms) | `log-out` |

## Cargo & Logistics

**Automatic vehicle aliases:** `mule`, `csv-sm`, `csv-fm`, `atls`, `mfc`

| Key | Action | Default binding | Artwork |
|---:|---|---|---|
| 1 | MOBIGLAS | `F1` | `scan-eye` |
| 2 | STARMAP | `F2` | `map` |
| 3 | CURSOR | `F11` | `mouse-pointer` |
| 4 | CAMERA | `F4` | `camera` |
| 5 | DRIVE FWD | `W` | `arrow-up` |
| 6 | REVERSE | `S` | `arrow-down` |
| 7 | STEER LEFT | `A` | `arrow-left` |
| 8 | STEER RIGHT | `D` | `arrow-right` |
| 9 | BRAKE | `X` | `pause` |
| 10 | BOOST | `LeftShift` | `zap` |
| 11 | INTERACT | `F` (hold 500 ms) | `hand` |
| 12 | INVENTORY | `I` | `package` |
| 13 | FREELOOK | `Z` | `scan-eye` |
| 14 | PORT LOCK | `RightAlt+K` | `lock` |
| 15 | EXIT SEAT | `Y` (hold 500 ms) | `log-out` |

## Ground Combat

**Automatic vehicle aliases:** `atlas`, `ballista`, `ballista dunestalker`, `ballista snowblind`, `centurion`, `cyclone aa`, `cyclone mt`, `cyclone tr`, `nova`, `storm`, `storm aa`, `mdc`, `g12a`, `ranger tr`

| Key | Action | Default binding | Artwork |
|---:|---|---|---|
| 1 | MOBIGLAS | `F1` | `scan-eye` |
| 2 | STARMAP | `F2` | `map` |
| 3 | CURSOR | `F11` | `mouse-pointer` |
| 4 | CAMERA | `F4` | `camera` |
| 5 | DRIVE FWD | `W` | `arrow-up` |
| 6 | REVERSE | `S` | `arrow-down` |
| 7 | STEER LEFT | `A` | `arrow-left` |
| 8 | STEER RIGHT | `D` | `arrow-right` |
| 9 | BRAKE | `X` | `pause` |
| 10 | BOOST | `LeftShift` | `zap` |
| 11 | HORN | `Space` | `volume-2` |
| 12 | FREELOOK | `Z` | `scan-eye` |
| 13 | EXIT SEAT | `Y` (hold 500 ms) | `log-out` |
| 14 | PORT LOCK | `RightAlt+K` | `lock` |
| 15 | SYSTEMS READY | `RightAlt+R` | `power` |

## Medical Ground Vehicle

**Automatic vehicle aliases:** `ursa medivac`, `ursa medivac wikelo special`

| Key | Action | Default binding | Artwork |
|---:|---|---|---|
| 1 | MOBIGLAS | `F1` | `scan-eye` |
| 2 | STARMAP | `F2` | `map` |
| 3 | CURSOR | `F11` | `mouse-pointer` |
| 4 | CAMERA | `F4` | `camera` |
| 5 | DRIVE FWD | `W` | `arrow-up` |
| 6 | REVERSE | `S` | `arrow-down` |
| 7 | STEER LEFT | `A` | `arrow-left` |
| 8 | STEER RIGHT | `D` | `arrow-right` |
| 9 | BRAKE | `X` | `pause` |
| 10 | BOOST | `LeftShift` | `zap` |
| 11 | INTERACT | `F` (hold 500 ms) | `hand` |
| 12 | INVENTORY | `I` | `package` |
| 13 | VISOR WIPE | `LeftAlt+X` | `eye` |
| 14 | FLASHLIGHT | `T` | `flashlight` |
| 15 | EXIT SEAT | `Y` (hold 500 ms) | `log-out` |

## Power Suit

**Automatic vehicle aliases:** `atls ikti`, `atls geo ikti`, `atls ikti akuma`, `atls ikti rad`, `akuma`

| Key | Action | Default binding | Artwork |
|---:|---|---|---|
| 1 | INTERACT | `F` (hold 500 ms) | `hand` |
| 2 | INVENTORY | `I` | `backpack` |
| 3 | MOBIGLAS | `F1` | `scan-eye` |
| 4 | STARMAP | `F2` | `map` |
| 5 | CONTACTS | `F11` | `users` |
| 6 | CHAT | `F12` | `messages-square` |
| 7 | SIDEARM | `1` | `crosshair` |
| 8 | PRIMARY | `2` | `swords` |
| 9 | GADGET | `4` | `package` |
| 10 | GRENADE | `G` | `bomb` |
| 11 | RELOAD | `R` | `refresh-cw` |
| 12 | SUIT LIGHT | `T` | `flashlight` |
| 13 | JUMP | `Space` | `move-up` |
| 14 | BOOST | `LeftShift` | `zap` |
| 15 | EXIT SUIT | `Y` (hold 500 ms) | `log-out` |

