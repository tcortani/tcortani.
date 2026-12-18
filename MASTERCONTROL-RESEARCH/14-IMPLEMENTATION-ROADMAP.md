# MasterControl Research-Driven Implementation Roadmap

## Phase 0 — verify current game environment

- Record exact Star Citizen channel/build.
- Confirm local telemetry service enablement and port reachability.
- Capture a telemetry session in menus, on foot, entering a ship, seated pilot, turret, and vehicle exit.
- Save schema/build metadata and redact personal identifiers from captures.
- Determine whether `ListTriggerableActions` and `TriggerGameAction` are present and functional in this build.
- No command dispatch until the exact behavior and allowed action set are validated.

## Phase 1 — telemetry foundation

- Implement a gRPC adapter and generated schema strategy.
- Add build-aware capability negotiation.
- Normalize data sections with timestamps and optional fields.
- Add reconnect, stale expiry, diagnostics, and opt-in frame capture.
- Unit-test partial updates, omitted fields, out-of-order frames, reconnect, and schema mismatch.

## Phase 2 — binding intelligence

- Parse exported XML mappings.
- Inventory keyboard/mouse/joystick bindings.
- Detect conflicts and device-order dependencies.
- Display recommended mappings but require user approval before any changes.
- Preserve source XML backups and reversible import/export.

## Phase 3 — context and smart-key UX

- Build ship/on-foot/vehicle context state machine with manual override.
- Implement dynamic icon/label states for verified telemetry.
- Add availability/stale/unknown states.
- Keep emergency and core controls stable across profiles.

## Phase 4 — hardware controls

- Validate MasterHUB SDK/device API for key image, RGB, fader, encoder, knob, and dial screen support.
- Test input pickup/disengage and analog output end-to-end.
- Keep five faders mapped only to verified analog controls.
- Keep rollers unassigned until a measurable use case exists.

## Phase 5 — release validation

- Test on actual hardware and current LIVE game build.
- Verify all 11 profile mappings and assets independently.
- Test reconnect, game patch, device disconnect, profile switch, telemetry-off fallback, and action unavailable behavior.
- Update release audit with evidence. Never claim physical or live-game verification from source inspection alone.

## Revised roadmap after the full research pass

### Phase 0 — verify the actual Star Citizen channel/build
- Record LIVE/PTU and exact build number.
- Confirm whether the local gRPC service actually registers and listens on loopback.
- Check the game log for the service-registration line; do not infer availability from a config file.
- Capture one session each for on-foot, EVA, pilot, turret, mining, salvage, and ground vehicle where possible.
- Confirm the trigger-action RPCs are present before considering any command dispatch.

### Phase 1 — reliability and diagnostics
- Add explicit telemetry capability states: disabled by user, unsupported build, service not registered, waiting for character spawn, connected, stale, schema mismatch, disconnected.
- Preserve per-section freshness and field presence.
- Add schema/build metadata and safe local diagnostic export.
- Keep the current keyboard fallback operational.

### Phase 2 — binding intelligence and cockpit coverage
- Parse exported XML and map each MasterControl action to the actual current user binding.
- Detect conflicts and missing bindings.
- Add Combat and Navigation pages for the high-value omissions found in community research.
- Do not alter the base 15-key layout until the context pages are validated.

### Phase 3 — MasterHUB hardware completeness
- Use CoolTEK only as a partial reference for USB IDs and software mode.
- Reverse/document actual HID input and output reports from the user's modules.
- Test key image persistence, RGB, dial display, fader detents, knob/roller events, reconnect and profile transitions on the physical device.
- Do not declare the device driver complete from source compilation alone.

### Phase 4 — telemetry-enhanced context and role UX
- Use only verified fresh fields for vehicle/seat context.
- Keep job and station selection manual-first.
- Add state-aware icons for lights, gear, VTOL, warnings, weapons and countermeasures when supported.
- Show “unknown/unavailable” for unexposed or build-disabled fields.

### Phase 5 — release gates
- Validate all 165 original artwork files and profile mappings.
- Complete .NET, PowerShell, installer, packaging and smoke tests on the latest development head.
- Perform physical MasterHUB tests and live-game tests on the user's actual build.
- Re-run the independent release audit. No research result alone proves release readiness.
