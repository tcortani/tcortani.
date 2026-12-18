# Star Citizen Telemetry Update and Integration Decision — 2026-12-18

## Findings verified from current source material

### The local API is undocumented and build-sensitive

SC Telemetry Deck's current API reference states that the game embeds the protobuf schema in `StarCitizen.exe`, does not expose gRPC reflection, and can change the schema between patches. It documents three RPCs: `TelemetryStream`, `ListTriggerableActions`, and `TriggerGameAction`. The action RPCs are documented for 5.0-era builds, but the exact build currently running on the user's PC has not been established.

Source: https://github.com/Sokren/sc-telemetry-deck/blob/main/docs/api/game-telemetry-api.md

### Known schema expansion

The documented 5.0 schema adds a frame header, game state, actor vitals and role/location information, vehicle flight settings, quantum travel state, force feedback, and turret state. The reference also documents proto3 omission behavior: absent zero/false/default fields cannot be interpreted as false unless the relevant parent/message presence semantics establish that meaning.

The existing MasterControl parser currently handles only a subset of vehicle, weapons, actor operator mode, and game mode data. It does not yet represent many of the newly documented fields, including character vitals, crew role, locomotion, manufacturer/type, ship lights, detailed power groups, flight settings, quantum travel ratios/distance, frame number/game time, force feedback, turret night vision, and game debug metrics.

### API availability is not established for every 5.0 build

The SC Telemetry Deck API reference lists builds 13273298 and 13284307 as not starting the local service. Its release page repeats that the service was unavailable through the last build it checked on Dec. 11. A community discussion dated Dec. 18 reports that an overnight patch restored telemetry and added action support, but that report is not a reproducible validation of the user's current LIVE build.

Sources:
- https://github.com/Sokren/sc-telemetry-deck/blob/main/docs/api/game-telemetry-api.md
- https://github.com/Sokren/sc-telemetry-deck/releases
- https://www.reddit.com/r/starcitizen/comments/1ynuhoh/state_of_50_telemetry/
- https://www.reddit.com/r/starcitizen/comments/1yntpge/telemetry_is_back_lets_see_everyones_projects/

### Official community feature description

An RSI Community Hub post describing the SC Telemetry beta says the game exposes local telemetry; its listed data includes character, ship, systems, and weapons. It says optional actions are disabled by default and intentionally excludes critical commands such as self-destruct, eject, power, doors, and locks from its limited action set. This supports a conservative design: local-only by default, read-only by default, and an explicit allowlist for any future actions.

Source: https://robertsspaceindustries.com/community-hub/post/sc-telemetry-beta-live-data-as-overlay-YEGOoAdSoqn6q

## Integration decision

Do not blindly import a new schema or enable game actions based on a community post. The next implementation should be a version-aware telemetry compatibility layer with these properties:

1. Keep the current read-only stream client as a fallback for builds it actually supports.
2. Identify the running game build and the local telemetry service availability before selecting a schema adapter.
3. Where technically and legally appropriate, extract or load the schema corresponding to the user's installed game build; do not assume gRPC reflection exists.
4. Prefer generated protobuf types or a schema-driven decoder over expanding a fragile handwritten field-number parser indefinitely. Compare implementation cost, dependency size, and license obligations before choosing.
5. Preserve section presence and per-section freshness. Treat omitted proto3 defaults correctly; do not turn a missing parent into false/zero.
6. Add data models and replay fixtures for character vitals/role/seat, vehicle state and systems, quantum travel, game state, weapons, turret, and frame sequencing.
7. Discover triggerable actions from the running game using `ListTriggerableActions`; never hardcode the full action list as current truth.
8. Keep all action execution disabled unless the user explicitly enables it. Use an allowlist of low-risk actions, reject dangerous actions, validate holdability and context, rate-limit, and log the result. Do not add self-destruct, eject, emergency exit, power-off, door/lock/port actions, or any similarly destructive action to a key profile.
9. Add clear status states for API disabled, service not registered, connected/no player data, stale section, unsupported schema, and live data.
10. Do not claim support for the Dec. 18 patch until the exact current build and RPC behavior are validated on the user's machine.

## Evidence boundary and next acceptance step

No live game instance or user game executable is available to this remote branch audit. Therefore the current patch's schema, service registration, action availability, and actual data values remain unverified. The next external acceptance step is to capture the user's exact LIVE build number and a sanitized game log showing whether the telemetry gRPC service registers. The app should be designed to collect this diagnostic locally without uploading personal/game data.
