# Star Citizen vehicle profile layouts

These eight profiles extend Ship Controls and Personal Controls. All use the existing 15-key Creator Kit layout. Key artwork is provided by the bundled Lucide icon library; no separate image download is required. The main dial previews all ten Star Citizen profiles and activates the preview when pressed.

Vehicle-aware Smart Profile selection uses fresh telemetry `ShipName` and `ShipClass` fields. The canonical `ShipClass` is matched first; `ShipName` is used only when the class field is absent, so a user-customized display name cannot override a known class. The longest matching alias wins, so a specific variant is not swallowed by a generic family. An identified but unclassified craft falls back to Ship Controls so unrelated ground controls are not left active. Absent or stale telemetry never guesses and leaves the current profile unchanged.

The current ground-vehicle roster includes wheeled ground vehicles, grav-lev bikes, racing variants, mining/industrial vehicles, cargo/construction vehicles, anti-air and combat vehicles, medical vehicles, and powered suits.

## Fader assignments

- **Ship Controls:** 1 Engines, 2 Shields, 3 Weapons, 4 Speed Limiter, 5 Acceleration Limiter. Speed and acceleration limiter controls use the agreed custom in-game hotkeys.
- **Personal Controls:** 1 Optic Zoom (mouse wheel), 2 Weapon Zeroing Distance (Page Up/Down), 3 Unassigned, 4 Movement Speed (mouse wheel), 5 Look Sensitivity is visibly marked unbound. Star Citizen exposes look sensitivity as a settings value, not a keyboard action that Master Control can safely drive; it must not be represented as working until a supported in-game control exists.
- **Vehicle-specific profiles:** all five faders remain unassigned rather than inventing analog vehicle actions that have not been validated. Their key layouts and telemetry matching are ready.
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
| 13 | EXIT SEAT | `Y` | `log-out` |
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
| 13 | EXIT SEAT | `Y` | `log-out` |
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
| 15 | EXIT SEAT | `Y` | `log-out` |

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
| 11 | HORN | `Space` | `volume-2` |
| 12 | FREELOOK | `Z` | `scan-eye` |
| 13 | EXIT SEAT | `Y` | `log-out` |
| 14 | PORT LOCK | `RightAlt+K` | `lock` |
| 15 | SYSTEMS READY | `RightAlt+R` | `power` |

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
| 11 | INTERACT | `F` | `hand` |
| 12 | INVENTORY | `I` | `package` |
| 13 | FREELOOK | `Z` | `scan-eye` |
| 14 | PORT LOCK | `RightAlt+K` | `lock` |
| 15 | EXIT SEAT | `Y` | `log-out` |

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
| 13 | EXIT SEAT | `Y` | `log-out` |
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
| 11 | INTERACT | `F` | `hand` |
| 12 | INVENTORY | `I` | `package` |
| 13 | VISOR WIPE | `LeftAlt+X` | `eye` |
| 14 | FLASHLIGHT | `T` | `flashlight` |
| 15 | EXIT SEAT | `Y` | `log-out` |

## Power Suit

**Automatic vehicle aliases:** `atls ikti`, `atls geo ikti`, `atls ikti akuma`, `atls ikti rad`, `akuma`

| Key | Action | Default binding | Artwork |
|---:|---|---|---|
| 1 | INTERACT | `F` | `hand` |
| 2 | INVENTORY | `I` | `backpack` |
| 3 | MOBIGLAS | `F1` | `scan-eye` |
| 4 | STARMAP | `F2` | `map` |
| 5 | CONTACTS | `F11` | `users` |
| 6 | CHAT | `F12` | `messages-square` |
| 7 | SIDEARM | `1` | `wrench` |
| 8 | PRIMARY | `2` | `hammer` |
| 9 | GADGET | `4` | `package` |
| 10 | GRENADE | `G` | `bomb` |
| 11 | RELOAD | `R` | `refresh-cw` |
| 12 | SUIT LIGHT | `T` | `flashlight` |
| 13 | JUMP | `Space` | `move-up` |
| 14 | BOOST | `LeftShift` | `zap` |
| 15 | EXIT SUIT | `Y` | `log-out` |

## Binding notes

- Common ground-vehicle controls: W/S drive, A/D steering, X brake, Left Shift boost, Space horn, F4 camera, Z freelook, Y (hold) exit seat, F1 MobiGlas, F2 Starmap, F11 toggle cursor input, Right Alt+K port lock, and Right Alt+R systems ready. Racing profile adds C for automatic braking while stopped.
- The vehicle roster contains specific variants. Racing variants such as Dragonfly Black, Star Kitten, Yellowjacket, Cyclone RC, Ranger RC, Pulse LX, X1 Velocity, and G12r resolve to Racing before their generic family profile.
- Some game actions are mouse-only or differ by vehicle. Profiles do not invent keyboard bindings for those actions; verify every mapping against the current in-game Keybindings screen.
- Vehicle-profile faders remain unassigned until a vehicle-specific analog action is validated. No profile claims that the Creator Kit faders are true analog axes.
- The vehicle selector only runs while Star Citizen is foreground. Windows Controls remains the desktop fallback.
