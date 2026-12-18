# Recommended MasterControl Improvements

## P0 — architecture and reliability

1. Implement a version-aware gRPC telemetry client for the local CIG interface.
2. Add a telemetry diagnostics page: service enabled, endpoint reachable, schema/build, last frame, per-section age, missing fields.
3. Keep read-only telemetry and action dispatch in separate services.
4. Probe for action RPCs at runtime; do not assume their existence. If unavailable, fall back to explicitly configured user bindings.
5. Build a binding inventory and conflict report from exported XML, with user approval for changes.
6. Normalize every telemetry field with source, timestamp, optionality, and confidence.

## P1 — usability

1. Reliable ship/on-foot/vehicle context detection plus manual override.
2. Dynamic key feedback for gear, lights, weapon availability, warnings, and connection state where fields exist.
3. Role layouts with manual selection and telemetry-assisted hints.
4. Dial preview/confirm with safe cancellation and return-to-telemetry behavior.
5. Fader pickup/disengage semantics with actual analog-path verification.
6. Stable visual grammar separating profile hue, active state, availability, stale data, and warnings.

## P2 — advanced features

1. Ship hologram/diagram spanning multiple keys, if data supports directional state and image rendering constraints.
2. Notifications for warnings/invites only where the telemetry/event interface supports them.
3. Optional Gremlin/vJoy/HIDHide integration for users with complex HOTAS/HOSAS rigs.
4. Exportable control packs with XML binding references and diagrams.

## Avoid

- Memory reading or unsupported process injection.
- Blind macro chains that depend on UI timing.
- Pretending absent telemetry is zero.
- Automatically remapping user controls without consent.
- Mandatory external middleware for a MasterHUB-only user.
- Assigning rollers/knobs without a verified useful function.
- Shipping vendor icons or proprietary ship holograms without permission.

## Decision test

A proposed feature should be accepted only if it improves gameplay utility, reliability, or ergonomics enough to justify its maintenance burden. Record the actual game build and evidence.
