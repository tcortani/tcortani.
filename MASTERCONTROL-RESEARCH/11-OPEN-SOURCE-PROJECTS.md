# Open-Source and Third-Party Project Review

## SC Telemetry Deck — Sokren

Repository: https://github.com/Sokren/sc-telemetry-deck  
Useful for: local gRPC telemetry client, schema notes, captures, data reference, action RPC research.  
Evidence: project documents stream sections and 5.0-era action RPCs; explicitly states 4.10.3 LIVE was display-only in its tested environment. [S3]  
Action: inspect architecture and protobuf handling; evaluate license before reusing code.

## Joystick Gremlin / GremlinEx

Project documentation: https://muchimi.github.io/JoystickGremlinEx/devices/star_citizen_user_guide/  
Useful for: device mapping, telemetry-driven input/state, virtual remapping, profile logic, cockpit panels.  
Caution: Star Citizen integration is described as experimental and build/vehicle dependent. [S15]  
Action: learn patterns; do not add as required dependency.

## Subliminal's Curated Bindings

Documentation: https://subs-curated-bindings.github.io/docs/  
Useful for: real-world HOSAS profile layouts, diagrams, device-order troubleshooting, Gremlin/HIDHide workflows. [S5][S6]  
Action: use as a reference for device management and binding diagnostics.

## GameGlass

Data reference: https://gameglass.gg/games/star-citizen/data  
Useful for: field inventory and telemetry onboarding. The reference says telemetry comes from CIG and is not exclusive to GameGlass. [S2]  
Action: use as a schema discovery/reference source, not as a dependency.

## Respawn Icons — Star Citizen Commander

Product announcement: https://respawnicons.com/news/product-starcitizen-plus  
Useful for: commercial benchmark for dynamic Stream Deck actions, telemetry, icons, ship holograms, rotary controls, and automatic context switching. [S4]  
Action: compare interaction patterns; do not reuse proprietary assets/code.

## GameGlass Shards / Touch Portal / VoiceAttack / SimHub

These are potential adjacent tools, but this initial source set does not establish current direct MasterHUB compatibility or full Star Citizen API support for each. Evaluate them only against a concrete requirement and current official documentation.

## Additional project audit: CoolTEK SDK

Repository: https://github.com/projectzero7/cooltek-sdk  
License: MIT OR Apache-2.0.  
Repository status at research time: active public repository, last pushed July 23, 2026; repo metadata updated Dec. 6, 2026.  
MasterHUB status: **partial**.

Inspected module identifiers:
- Base 4×6: product ID 0x01F6.
- 15×Key IPS: 0x01FE.
- 5×Fader: 0x0200.
- 3×Knob: 0x0202.
- 2×Roller: 0x0204.
- 1×Dial IPS: 0x0206.

Implemented capabilities found in source:
- HID device discovery/open through hidapi.
- Read module serial number.
- Enter software mode for the 15-key IPS and dial IPS.
- Type-state connection/disconnection wrapper.

Not implemented in the inspected source:
- Decoding physical key/fader/knob/roller events.
- Sending key image data.
- Sending RGB/lighting state.
- Rendering/updating dial IPS content.
- Reading fader/knob/roller positions.
- Full module state/firmware management.

Recommendation: inspect and potentially reuse the MIT/Apache-licensed device-identification and software-mode primitives after compatibility review, but do not add the SDK as if it completes MasterHUB integration. MasterControl still needs its own tested HID report implementation or a more complete upstream contribution. [S20]
