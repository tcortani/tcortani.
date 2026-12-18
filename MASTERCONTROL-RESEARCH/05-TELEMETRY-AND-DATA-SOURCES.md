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

## Current compatibility correction — 2026-12-18

The API is unofficial and CIG does not publish a protobuf service specification. The public GameGlass reference currently marks LIVE 4.10.3 active and PTU 5.0 disabled. SC Telemetry Deck's observed build matrix reports 5.0 PTU builds 13238477, 13248297, and 13260598 working, then builds 13273298 and 13284307 not starting the local service. Build 13284307 corresponds to 5.0.202.46035 PTU and was checked in the project notes on Dec. 11, 2026. Thus the endpoint must be probed at runtime; a correct user.cfg does not prove that the service registered. [S17][S18][S19]

### What is actually documented

The GameGlass reference catalogs 152 fields across Player (30), Ship (73), Weapons (16), Game (21), Events (1), Force feedback (8), Turret (1), and Frame (2). It separately catalogs 25 game-log tags. These are schema/reference counts, not a guarantee that all fields are emitted in LIVE or every PTU build. [S18]

Useful field groups include:
- **Actor/player:** health, oxygen, hunger, thirst, body temperature, heart rate, gravity, pressure; locomotion (on foot/EVA/seated); crew role (pilot/gunner/crew); seat name; location hierarchy/jurisdiction/armistice; external temperature and breathable atmosphere.
- **Vehicle:** identity/class/manufacturer/type; lights; landed/gear/VTOL; flight-assist settings; speed, hydrogen/quantum fuel, altitude/radar altitude, vertical speed, heading, boost; power component on/off flags; warning annunciators.
- **Weapons:** preset name/index, weapon readiness/power flags, gimbal state, countermeasure type/count.
- **Game:** game state, mode, menu state, performance/network/server data on later schema builds.
- **Other:** actor enter/leave seat events (observed inconsistently), force-feedback values, turret light amplification.
- **Later/PTU-only in the published catalogue:** operator mode, CrimeStat, tracked contract, location metadata, master mode, shield faces, quantum travel details, debug/network/server performance. [S18][S19]

### Data that is not safely inferable

- No numeric per-component power allocation value is listed in the current reference. The documented power section reports boolean on/off state, not the MFD's current allocation slider/pip value.
- Shield faces are an array of four floats in observed PTU schema, but the order is explicitly unconfirmed. Do not label them front/rear/left/right until verified.
- Door open/lock state was optional in the schema but was never observed in the cited test ships; door action calls failed in the tested PTU build.
- Flashlight has an action but no corresponding state field in the observed schema.
- Downed state was not detectable in the cited captures; death/respawn events were not reliably delivered.
- The actor enter/leave seat events arrived inconsistently. Seat/crew fields may help context but should not be the only trigger for safety-critical automatic profile changes.
- Altitude can report FLT_MAX while landed or far from a surface; clamp/validate sentinel values.
- Missing parent section is not equivalent to false. Proto3 default values can be omitted; an absent field must be interpreted using parent presence, optionality, and the schema version. [S19]

### Action RPC status and safety

Earlier 5.0 PTU builds exposed ListTriggerableActions and TriggerGameAction; 112 actions were observed in builds 13248297 and 13260598. The documented status responses include OK, UNKNOWN_ACTION, MAP_INACTIVE, RATE_LIMITED, FAILED, HOLD_NOT_ALLOWED, and FILTERED. Some actions are high consequence (eject, self-destruct, door/lock operations); the project recommends explicit action allowlists and prefers explicit _on/_off calls over blind toggles when state is known. Later PTU builds did not start the service, so no production integration should depend on the RPC until it is confirmed on the user's exact build. [S19]

### Network and privacy

The observed service listens on 127.0.0.1:2942, gRPC over HTTP/2 plaintext, with no authentication and no reflection. It is loopback-only by default. Do not expose this raw endpoint to the LAN. If remote tablet access is ever added, put an authenticated, encrypted, read-only gateway in front of it and keep command rights separate. [S19][S20]

### Recommended telemetry contract

Each normalized field should carry: value, present, sourceBuild, receivedAt, section, optional, freshness, and quality. Maintain per-section freshness and merge partial frames only within the same schema/build. Use the observed ~17 frames/sec as a benchmark, not a guaranteed cadence. A 3-second stale threshold is used by the community implementation; MasterControl should make it configurable and test with live captures. [S19]


## Breaking update — 5.0 RC1 telemetry may be re-enabled (Dec. 18, 2026)

The disabled-service matrix above remains accurate for the exact builds it records (13273298 and 13284307). It is no longer safe to extrapolate that status to the newest PTU. On Dec. 18, users reported that a small patch after the 5.0 RC1 release-candidate build re-enabled telemetry and added new options/actions. One thread reports new LAN binding; a separate thread confirms users were seeing it enabled after the overnight update. These are fresh, multiple-user reports, but the current SC Telemetry Deck API page has not yet added the new build to its matrix. [S47][S48][S19]

### New remote-access security model

VerseGuide Desktop's current technical documentation says 5.0+ can expose telemetry to another PC when the user enables Local Services Access External and supplies the game telemetry passphrase. The client sends the passphrase as a Bearer authorization value over gRPC. The documented game transport is plaintext (no TLS), so the passphrase is an authentication gate, not encryption. Do not forward this endpoint through a router, expose it to the public internet, or trust arbitrary LAN clients. Prefer loopback; if a tablet/second PC is needed, use a private trusted LAN, firewall rules, and a local authenticated/encrypted gateway for any other app-facing access. [S45][S46]

### Runtime verification now required for every build

1. Record exact channel and build.
2. Confirm the user enabled Game Telemetry in the game's own options.
3. If remote access is required, verify Local Services Access External and the game passphrase; do not store the passphrase in logs or export it.
4. Inspect Game.log for telemetry service registration and the port actually opened.
5. Connect and verify a stream after character spawn; check field presence and timestamps.
6. Enumerate triggerable actions from the running game; never hardcode the previous 112-action count.
7. Test one harmless action (for example, lights) and verify a corresponding state change before enabling any further actions.

### Unknowns after the new patch

- Exact new PTU build number that re-enabled the service is not established by the sources reviewed here.
- Whether the service binds loopback only by default or changes its bind address only after External access is enabled must be checked on the installed build.
- Whether the action list changed, which new actions are safe, and whether power-pip adjustment was added remain unverified.
- Whether numerical power allocation and shield-face values are exposed in the new schema remains unverified. The older schema conclusions above must not be carried forward as facts about the new build until the new descriptor is scanned.
