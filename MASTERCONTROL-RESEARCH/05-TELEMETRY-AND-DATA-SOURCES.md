# Telemetry and Live Cockpit Data

## Major finding: CIG local telemetry

The current public GameGlass data reference states that Star Citizen exposes a local gRPC telemetry stream on `127.0.0.1:2942`, service `sc.game.telemetry.v1.GameTelemetryService`. It documents 152 data points in eight sections: Player (30), Ship (73), Weapons (16), Game (21), Events (1), Force feedback (8), Turret (1), and Frame (2). The reference marks some fields optional and warns LIVE/PTU schemas can differ. [S2]

Enablement described by that reference:
- Before 5.0: Windows user environment variable `GRPC_CLIENT_SERVER_ENABLED=true`, then fully restart the RSI Launcher/game.
- 5.0 and later: `user.cfg` lines `server.game.telemetry.enabled = 1` and optionally `server.game.telemetry.debug.displayinfo = 1`.
- Stream endpoint: localhost port 2942. [S2]

An RSI Community Hub post also describes the telemetry interface as local to the PC, with values remaining local and blank/absent when the game does not provide them. [S13]

## Schema and action API

The community SC Telemetry Deck project documents response sections and a continuous stream, and describes 5.0-era RPCs `ListTriggerableActions` and `TriggerGameAction`. Its own notes state action availability differs by build; the project reports display-only behavior on a 4.10.3 LIVE build while action RPCs are associated with 5.0. [S3]

A schema extraction project documents extracting protobuf schema from the local StarCitizen executable and compiling it for gRPC clients. This is a community reverse-engineering tool; review its license and build-specific assumptions before reuse. [S14]

## Telemetry design rules for MasterControl

- Consume the documented local interface; do not read process memory.
- Keep telemetry read-only until action RPC support is verified for the exact build.
- Store per-section receive timestamps and freshness independently.
- Treat omitted fields as “not updated” only when the protocol semantics confirm partial updates; distinguish default values from absent values.
- Preserve last-known values only with a visible stale indicator and expiry policy.
- Never convert missing data to zero.
- Keep LIVE/PTU schemas/version identifiers explicit.
- Log raw frames to opt-in local diagnostic captures with privacy controls.
- Show “unavailable” rather than inventing a value.
- Reconnect with bounded backoff and expose connection diagnostics.

## Useful data opportunities

Prioritize: player vitals, vehicle identity/state, landing gear, lights, fuel, weapon status, shield/power where actually exposed, flight state, game state, and turret/force-feedback data where present. Check each exact field and optionality in the data reference before UI mapping.

## Not yet established

The cited source does not prove that every ship's complete MFD values, component damage, cargo contents, target details, or all engineering state are exposed. Validate field-by-field. Do not assume telemetry can reproduce the cockpit image itself.
