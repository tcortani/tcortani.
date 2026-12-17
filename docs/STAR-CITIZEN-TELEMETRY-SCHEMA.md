# Star Citizen telemetry schema reference

## Provenance and compatibility

The game does not publish an official protobuf schema for its local telemetry service. This implementation is checked against the community-extracted schema in [SC Telemetry Deck](https://github.com/Sokren/sc-telemetry-deck), pinned here to commit `9470c6d90f4ae7617941a234ec157fd72c910985` (2026-12-12):

- [Extracted protobuf schema](https://github.com/Sokren/sc-telemetry-deck/blob/9470c6d90f4ae7617941a234ec157fd72c910985/schema/sc_extrait.proto)
- [Observed API behavior and build compatibility](https://github.com/Sokren/sc-telemetry-deck/blob/9470c6d90f4ae7617941a234ec157fd72c910985/docs/api/game-telemetry-api.md)

This is an unofficial, observed schema, not a CIG compatibility guarantee. Re-check it against the user's installed `StarCitizen.exe` build after game patches. The reference documents that the telemetry service did not register on PTU builds 13273298 and 13284307; a closed local port is a game-side availability issue, not proof that Master Control's parser is broken.

## Fields used by Dynamic Button States

The current UI only consumes these fields, and only while the Ship Controls profile is active:

| State | Protobuf path | Field numbers | Interpretation |
|---|---|---|---|
| Landing gear | `vehicle.state.flight.state.gear` | response.vehicle=3, VehicleFrame.state=2, VehicleState.flight=8, VehicleFlight.state=1, gear=2 | 1=retracted, 3=deployed; 0/2/4 remain unknown |
| VTOL | `vehicle.state.flight.state.vtol` | same path, vtol=3 | 1=retracted, 3=deployed; 0/2/4 remain unknown |
| Master mode | `vehicle.state.master_mode.mode` | VehicleState.master_mode=12, mode=1 | 1=NAVIGATION, 2=SCM, 3=STEALTH |
| Engines | `vehicle.state.power.engines` | VehicleState.power=9, engines=2 | Proto3 false default is treated as off when the power message exists |
| Shields | `vehicle.state.power.shield_generators` and `shield_emitters` | power fields 8 and 9 | UI reports online only when both components are powered |

Gear and VTOL transitions (DEPLOYING=2, RETRACTING=4) are intentionally not coerced into deployed/retracted. Unknown or transitional values do not cause an icon guess.

## Partial frames and staleness

A `TelemetryStreamResponse` may contain only one section. The accumulator therefore retains the last value for each independently arriving section rather than treating every message as a complete snapshot. A section is considered stale after three seconds without an update; stale values are cleared. The entire snapshot is cleared on EOF, incomplete frame, idle timeout, or reconnect.

The HTTP/2 stream is read from loopback only (`127.0.0.1:2942`). The client is read-only: it does not read process memory, alter game files, or invoke game actions.

## Test coverage

`StarCitizenTelemetryParserTests` covers:
- known gear, VTOL and master-mode values;
- partial-section merging and section expiry;
- omitted proto3 power booleans;
- shield generator/emitter interpretation;
- truncated length-delimited data, oversized varints and unknown protobuf groups.

These tests validate the pinned community schema interpretation. They do not replace a live test against the user's installed game build.
