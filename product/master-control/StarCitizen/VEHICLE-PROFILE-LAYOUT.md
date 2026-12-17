# Star Citizen vehicle profile layouts

These eight profiles extend Ship Controls and Personal Controls. All use the existing 15-key Creator Kit layout. Key artwork is provided by the bundled Lucide icon library; no separate image download is required. The main dial previews all ten Star Citizen profiles and activates the preview when pressed.

Vehicle-aware Smart Profile selection uses fresh telemetry `ShipName` and `ShipClass` fields. The canonical `ShipClass` is matched first; `ShipName` is used only when the class field is absent, so a user-customized display name cannot override a known class. The longest matching alias wins, so a specific variant is not swallowed by a generic family. An unrecognized but non-empty canonical `ShipClass` falls back to Ship Controls so unrelated ground controls are not left active. If the canonical class is absent, a known display-name alias can still select a ground profile; an unrecognized display name alone never guesses. Absent or stale telemetry leaves the current profile unchanged.

The current ground-vehicle roster includes wheeled ground vehicles, grav-lev bikes, racing variants, mining/industrial vehicles, cargo/construction vehicles, anti-air and combat vehicles, medical vehicles, and powered suits.

## Fader and knob policy

- All five Star Citizen slider targets are **unassigned** in Ship Controls, Personal Controls, and all eight vehicle profiles.
- The five physical slider positions stay fixed; profile-specific assignments may be enabled only after the exact current-patch game binding, supported value range, target readback, and safe failure behavior are verified.
- Candidate functions below are investigation ideas, not active controls. Do not treat a label as a binding or map a discrete toggle to a slider.
- Ground Rover: investigate throttle/drive-rate and braking first; steering only if a supported axis is available.
- Speeder Bike: investigate thrust/speed or hover/maneuvering axes only where the game exposes them.
- Racing Vehicle: investigate throttle and brake modulation before considering other variables.
- Industrial & Mining: investigate mining-laser power/energy; discrete mining modes and module selection remain keys.
- Cargo & Logistics: investigate tractor-beam range/strength only if exposed as supported continuous values.
- Ground Combat: investigate supported turret/aim precision variables; weapon selection and firing controls remain keys.
- Medical Ground: leave sliders unassigned unless a real continuous medical function is verified.
- Power Suit: investigate movement/tool variables only where the suit exposes supported values.
- The fader state machine has an OFF zone, hysteresis, and pickup baseline to prevent a sudden change on re-engagement. Until a target can be read or safely tracked, its slider must remain disengaged.
- Knob 1 selects a job; Knob 2 selects a station. Knob 3 remains unassigned until a separate safe contextual precision function and click behavior are verified.
- Windows Controls retains desktop audio assignments; its sliders are not Star Citizen controls.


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

