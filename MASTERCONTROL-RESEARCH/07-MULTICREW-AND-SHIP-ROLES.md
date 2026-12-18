# Multi-Crew and Ship Roles

## Role model

Potential role profiles:
- Pilot/captain: flight, navigation, targeting, landing, communication.
- Co-pilot: shared flight/navigation and support controls, subject to seat permissions.
- Engineer: ship status, power/component state where exposed, repair/maintenance interactions.
- Turret operator: turret-specific controls, targeting, night vision if supported.
- Missile/torpedo operator: weapon-group and missile functions where exposed.
- Scanner operator: scanning and sensor workflow.
- Mining/salvage operator: tool mode, extraction/collection, beam control where the game provides bindings.
- Medical/on-foot support: vitals, equipment, medical tools.

These are functional categories, not a claim that every ship has all stations or that every role has distinct game permissions.

## MasterControl design

Keep role profiles data-driven. A role should alter key labels/actions only when seat or user selection is reliable. If telemetry cannot determine a role, retain the last user-confirmed role and label it manual.

Prioritize the user's requested pilot, co-pilot, engineering, turret, torpedo, salvage, EMP, interdiction, and bombing contexts, but mark ship-specific and patch-sensitive actions as requiring in-game binding verification.

## Telemetry-supported versus manual role selection

The published schema includes actor crew role values Pilot, Gunner, and Crew, plus a seat-name string. A later/PTU-only operator-mode enum includes Flight, Combat, Turret, Missile, Scanning, Mining, Quantum Navigation, Refuel, and Salvage. This is useful but does not identify every named ship station or every specialized job. The later operator-mode fields are not currently available on all builds and the PTU API has been reported disabled on recent tested builds. [S18][S19]

Therefore:
- Keep Knob 1 job selection and Knob 2 crew-station selection manual-first.
- Use telemetry as a validation hint when available (e.g. seated + pilot/gunner), not as a mandatory switch.
- Never infer “Engineer” solely from generic CREW; it may represent several non-pilot roles.
- Distinguish the player's station from the vehicle's equipment. A turret action should be exposed only when the player is in a compatible turret/seat and the command is available.
- If a ship lacks a co-pilot, scanner, missile, or engineering station, mark the role unavailable rather than reusing an unrelated layout.
