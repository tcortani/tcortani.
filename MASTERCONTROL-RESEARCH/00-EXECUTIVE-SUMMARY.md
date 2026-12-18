# MasterControl Star Citizen Control Systems Research — Executive Summary

**Research date:** 2026-12-18  
**Scope:** public CIG documentation, community control guides, current telemetry references, open-source integrations, and commercial smart-deck implementations.  
**Status:** Completed curated research pass; physical hardware/game validation remains a separate gate.

## Findings that materially change our design

1. **Treat the game's local telemetry interface as an optional, version-gated integration.** The public GameGlass reference catalogs 152 fields in eight sections, but this is an observed game interface rather than a CIG-published API specification. Its current status indicator marks LIVE 4.10.3 active and PTU 5.0 disabled; SC Telemetry Deck's build tests explain that later tested PTU builds stopped registering the service. [S17][S18][S19]
2. **Do not depend on the triggerable-action API yet.** `ListTriggerableActions` and `TriggerGameAction` were observed on earlier 5.0 PTU builds, but not on the latest tested PTU builds in the research matrix. Retain the existing keyboard-binding path unless runtime probing confirms the service and actions on the user's exact build. [S19]
3. **Dynamic page switching and visual feedback are proven product patterns.** A Dec. 15, 2026 Stream Deck Commander product advertises 140 actions, 319 icons, live telemetry, automatic ship/on-foot page switching, animated ship holograms, and rotary/touch controls. Treat it as a benchmark, not proof every function is available to our hardware. [S4]
4. **Community joystick systems solve device-order and modifier limitations with virtual devices and input middleware.** Joystick Gremlin, vJoy, HIDHide, and device-order practices can be valuable for HOSAS users, but MasterControl should avoid adding a mandatory middleware stack unless it solves a real user problem. [S5][S6]
5. **CIG supports portable XML control profiles.** Players can export/import XML mappings, share them, and use console commands to load or reorder devices. MasterControl should consider an optional binding audit/import-export utility, not silently rewrite user bindings. [S7]

## Priority recommendations

| Priority | Recommendation | Reason |
|---|---|---|
| P0 | Harden the existing telemetry adapter with runtime build detection, schema discovery and a diagnostic screen | It is the strongest route to accurate dynamic keys and dial telemetry. |
| P0 | Separate read-only telemetry from game-action dispatch | Different trust, failure, and compatibility requirements. |
| P0 | Verify 5.0 action RPC availability against actual target build | Potentially replaces fragile simulated input for supported actions. |
| P1 | Automatic context switching with manual override | Proven by current commercial cockpit implementations. |
| P1 | Bindings inventory/conflict checker based on exported XML | Community configs are portable and complex; preserve user control. |
| P1 | Data-driven key states with explicit unknown/stale states | Avoid presenting stale or unavailable telemetry as live. |
| P2 | Optional role/ship layouts, shield-direction interface, warnings | Valuable where the game exposes reliable data and actions. |
| P2 | Optional joystick middleware integration | Relevant to HOSAS owners, not required for MasterHUB-only use. |

## Critical architecture implication

MasterControl should have three distinct paths:

- **Input path:** physical MasterHUB event → profile/action resolver → validated game action or configured keyboard binding.
- **Telemetry path:** local gRPC stream → version/schema adapter → normalized state with timestamps and freshness → UI.
- **Presentation path:** normalized state → key/dial/knob/fader feedback and contextual profile selection.

Never let a display inference silently become a command. Every action needs a known binding, availability check, and safe failure behavior.

## Known limitations

- The current research has not physically tested the user's MasterHUB, Star Citizen LIVE build, or any Stream Deck competitor.
- Community telemetry references are useful but not a substitute for testing against the exact installed game build.
- The 5.0 action RPC is build-dependent; do not ship it as universally available.
- No claim is made that all 152 documented fields are present in every session.
- The user's current release audit still reports 0/165 production artwork files. This research branch does not alter that release blocker.

## Source key

See [13-SOURCE-REGISTER.md](13-SOURCE-REGISTER.md) for URLs, dates, evidence levels, and limitations.

## Final research pass — important corrections and additional evidence (2026-12-18)

This is the completed curated research pass across RSI Knowledge Base/Community Hub/Spectrum-indexed material, Reddit, YouTube, GitHub source code, hardware SDKs, and current third-party product documentation. It is broader than the initial packet, but it is not a claim that every post or video ever published has been reviewed. The coverage ledger and exact limitations are in [15-RESEARCH-COVERAGE-AND-VALIDATION.md](15-RESEARCH-COVERAGE-AND-VALIDATION.md).

### The most important correction: telemetry is build-dependent and presently unavailable on the latest tested PTU builds

The phrase “Star Citizen exposes a live local telemetry stream” needs a compatibility qualifier. The public GameGlass reference and SC Telemetry Deck build matrix documented the PTU service disabled through build 13284307 (Dec. 11). On Dec. 18, after PTU 5.0 RC1 build 13459838 and a subsequent small patch, multiple players reported that telemetry had been re-enabled with new options and actions. This later report supersedes the earlier disabled status for the newest build, but it has not yet been independently confirmed in the SC Telemetry Deck maintainer's build matrix. [S17][S18][S19][S47][S48]

Therefore:
- The 152-field reference is a schema/catalogue, not a promise that all 152 values are available in every channel/build.
- Do not use the old “5.0 and later” enablement instructions as proof that the endpoint is running.
- Runtime detection must confirm the service registration/port and actual stream, not merely the presence of a config flag.
- Do not make the product appear broken when the game build has disabled the endpoint; show “game telemetry unavailable on this build” with a diagnostic reason.
- The trigger-action RPC is not a generally available production interface. It was observed on earlier 5.0 PTU builds, while the later tested builds did not start the service. Keep the current keyboard-binding path as the dependable fallback. [S18][S19]

### The MasterHUB SDK situation is more promising than the initial packet suggested — but not ready-made

An unofficial Rust SDK, CoolTEK, now explicitly lists MasterHUB support as “partial.” Its code identifies the 15-key IPS, 5-fader, 3-knob, 2-roller, main dial IPS, and base modules by USB product ID. It can open HID devices, read serial numbers, and switch the 15-key and dial modules into software mode. It does not yet implement the complete input/output surface needed by MasterControl: key image transfer, key event decoding, RGB control, fader/knob/roller input handling, or dial-screen rendering. It is dual MIT/Apache-2.0. This is a useful protocol/USB reference and potential starting point, not a drop-in driver. [S20]

### The hardware research corrects a common “more buttons is always better” assumption

The best DIY examples repeatedly use tactile controls for high-frequency operations, guarded switches for dangerous functions, and screens for context/status. A 2025 low-cost build used wood, USB encoder boards, and laser-cut labels; a separate 2025 build used a Pro Mini and MMJoy2. A 2024 Drake startup panel used a Pro Micro and Arduino joystick library. These builds demonstrate that a practical panel can be made from inexpensive parts, but many are keyboard/HID-only and do not have authoritative game-state feedback. [S21][S22][S23][S24]

### Power/fader interpretation

Do not confuse six directional shield faces with six ship-power pools. Current reference key maps list three principal power-priority controls (weapons, thrusters/engines, shields) and six directional shield-rebalance commands. The current MasterControl design's six detent states (0–5) are a discrete control range for a selected target; they are not six independent systems. Current telemetry exposes on/off component flags and warning states, but not the numeric power-allocation value needed to synchronize an absolute slider position. [S25][S26][S27]

### Final recommendation

Proceed with MasterControl as a reliable local hardware/input layer plus optional telemetry enrichment, not as a telemetry-dependent cockpit. Keep the five faders relative and explicitly disengageable; use the dial for page/context navigation; keep the role selectors manual-first with telemetry assistance only when a field is present and fresh; and treat both rollers and knob 3 as intentionally unassigned until a verified use case appears.


## Breaking update — telemetry re-enabled reports (Dec. 18, 2026)

After the initial research conclusion, a December 18 community report and a separate discussion reported that a small PTU patch re-enabled the telemetry service after it had been disabled in builds 13273298 and 13284307. Users report new action coverage and optional LAN access. This is fresh community evidence, not yet a CIG-published API contract or a maintainer-verified build matrix. The 5.0 RC1 build 13459838 was posted Dec. 17; community reports say the service came back in a subsequent small patch. [S47][S48]

A current VerseGuide Desktop technical README documents the 5.0+ game telemetry passphrase, optional Local Services Access External setting, remote-PC connection, and bearer authorization. Its implementation describes gRPC over plaintext with the bearer passphrase; the passphrase is authentication, not transport encryption. Do not expose the game endpoint to the public internet. Keep it local unless remote access is actually needed, and use a firewall/private LAN. [S45][S46]

**Revised status:** treat telemetry as potentially available on the newest 5.0 PTU build, but require runtime proof from Game.log and a successful stream. Do not use the old “PTU disabled” status as the current answer; retain it in the build-history record. Likewise, do not assume the new actions, fields, or power-pip values until enumerated and tested against the actual build.

## Newly discovered projects

- **VerseMFD:** a free, modular MFD framework with a drag-and-drop panel builder, 70+ layouts, 12+ themes, automatic page switching, seat-aware action availability, and modules for Stream Deck, Corsair iCUE/XENEON EDGE, VIRPIL, OBS and ROG Azoth. No MasterHUB module is listed. It is a strong competitor and integration target, but not a reason to abandon MasterControl's hardware-specific work. [S43][S44]
- **Hardpoint:** an Apache-2.0 Rust app that reads telemetry, builds per-ship dashboards, sends actions through the game API, and includes companion/fleet status architecture. Its repository was last pushed Nov. 24, before the latest PTU telemetry changes, so it is a source/architecture reference until retested. [S49][S50]
- **HotasHelper:** a free community tool that reads exported bindings, visualizes them on 20+ supported devices, and can light up physical buttons for testing. It is a useful UX reference for an offline binding inspector. [S53]
