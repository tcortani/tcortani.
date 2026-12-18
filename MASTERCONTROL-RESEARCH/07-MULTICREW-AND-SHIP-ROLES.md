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
