# Open-Source and Third-Party Project Review

## SC Telemetry Deck — Sokren

Repository: https://github.com/Sokren/sc-telemetry-deck  
Useful for: local gRPC telemetry client, schema notes, captures, data reference, action RPC research.  
Evidence: project documents stream sections and 5.0-era action RPCs; explicitly states 4.10.3 LIVE was display-only in its tested environment. [S3]  
Action: inspect architecture and protobuf handling; evaluate license before reusing code.

## Joystick Gremlin / GremlinEx

Project documentation: https://muchimi.github.io/JoystickGremlinEx/devices/star_citizen_user_guide/  
Useful for: device mapping, telemetry-driven input/state, virtual remapping, profile logic, cockpit panels.  
Caution: Star Citizen integration is described as experimental and build/vehicle dependent. [S16]  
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
