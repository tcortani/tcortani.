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


## New projects: VerseMFD and Hardpoint

### VerseMFD / VerseGuide

Website: https://verseguide.com/tools/versemfd  
Launch discussion: https://www.reddit.com/r/starcitizen/comments/1yn4atr/versemfd_mfdverseguidecom_modular_fully/  
Capabilities advertised: modular panels and MFDs, drag-and-drop values/actions/logic, automatic context pages, seat-aware action availability, 70+ layouts, 12+ themes, and modules for Stream Deck, Corsair iCUE, VIRPIL, OBS, ROG Azoth, FleetYards and VerseGuide. Free to use; open-source example add-ons are advertised. No MasterHUB module is listed. The app's source/license terms were not established from the reviewed public pages, so do not reuse its app code or assets without confirming the license. [S43][S44]

Recommendation: benchmark the page builder and seat-aware control model; consider a module integration only if its API is public and the license is suitable. Do not make MasterControl dependent on a separate dashboard app.

### Hardpoint / CIC

Repository: https://github.com/SpyIncognito/cic-hardpoint  
Fleet server: https://github.com/SpyIncognito/cic-panel  
License: Apache-2.0 for both repositories. The Hardpoint README describes a Rust app with a gRPC telemetry client, replay/scrub, schema crate, per-ship dashboards, game-action buttons through the telemetry API, native windows, companion tablet/laptop links, and optional fleet/CIC integration. Its README explicitly says it does not inject keys or modify game files. The repository metadata showed its last push on Nov. 24, 2026, before the later PTU telemetry outage/re-enable changes. [S49][S50]

Recommendation: inspect its telemetry client/schema design and action safety model as a possible Apache-licensed reference. Do not copy blindly or assume it works on the newest PTU until the maintainer updates and tests it. MasterControl does not need fleet infrastructure.

### VerseGuide Desktop local API

VerseGuide Desktop exposes a separate WebSocket API (default port 2950) for paired local apps, with explicit read/control scopes, pairing tokens, subscriptions, and event/state updates. The reviewed documentation says it serves VerseMFD only, and it does not forward the entire game telemetry stream—only selected derived guide information. The desktop app is PolyForm Noncommercial 1.0.0. This is an example of a narrow, permissioned companion API, not a general Star Citizen telemetry gateway or a dependency MasterControl should assume it can use. [S45][S46]
