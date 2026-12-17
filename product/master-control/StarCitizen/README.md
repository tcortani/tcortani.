# Star Citizen profile system

Master Control includes ten Star Citizen profiles and a separate Windows Controls desktop profile.

## Profile catalog

1. Ship Controls — spacecraft cockpit; Home/default.
2. Personal Controls — on-foot layout; automatically selected when Star Citizen becomes foreground.
3. Ground Rover.
4. Speeder Bike.
5. Racing Vehicle.
6. Industrial & Mining.
7. Cargo & Logistics.
8. Ground Combat.
9. Medical Ground.
10. Power Suit.

Windows Controls is the desktop startup/fallback profile whenever Star Citizen is not foreground. Vehicle profiles are selected only from fresh, recognized telemetry identities. Unknown or stale telemetry does not guess.

## Selector hierarchy

- Main dial rotation previews one of the ten Star Citizen profiles; pressing the same dial confirms.
- Knob 1 rotation previews a job; pressing Knob 1 confirms.
- Knob 2 rotation previews a station within the confirmed job; pressing Knob 2 confirms.
- Knob 3 remains unassigned until a safe and supported contextual precision function is verified.

The job/station catalog is a manual selection aid. Current telemetry does not reliably identify the operator's active crew seat, so specialist jobs are not auto-selected.

## Five sliders

All five Star Citizen slider targets are unassigned. Candidate continuous functions remain research notes until their current-patch bindings, game response, target tracking, and safe pickup are verified. No discrete weapon toggle is assigned to a slider. Windows Controls retains its desktop audio assignments.

## Dynamic icons and telemetry

Only fresh, reliable telemetry while Ship Controls is active can change these five key icons:

- LANDING — gear deployed/retracted.
- VTOL — VTOL deployed/retracted.
- NAV MODE — NAV/SCM master mode.
- ENGINES — engines online/offline.
- SHIELDS — shields online/offline.

Unknown, stale, disconnected, or unsupported values restore the authored icon. The Command Bridge is read-only and does not display weapon names, readiness counts, magazines, ammunition counters, or ammo warnings.

## Key maps and acceptance

See [PROFILE-LAYOUT.md](PROFILE-LAYOUT.md) for the Ship Controls and Personal Controls key layouts and [VEHICLE-PROFILE-LAYOUT.md](VEHICLE-PROFILE-LAYOUT.md) for vehicle keys and telemetry aliases. Every configured key must be checked against the current Star Citizen Keybindings screen. Physical Creator Kit behavior and current-patch telemetry require testing on the target PC.
