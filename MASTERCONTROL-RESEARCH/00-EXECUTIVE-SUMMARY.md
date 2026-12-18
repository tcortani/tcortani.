# MasterControl Star Citizen Control Systems Research — Executive Summary

**Research date:** 2026-12-18  
**Scope:** public CIG documentation, community control guides, current telemetry references, open-source integrations, and commercial smart-deck implementations.  
**Status:** Initial evidence-backed research packet. Hardware-specific claims require hands-on validation.

## Findings that materially change our design

1. **Treat the game's local telemetry interface as a first-class integration.** The current public data reference documents a local gRPC stream at `127.0.0.1:2942`, with 152 data points in eight sections: Player, Ship, Weapons, Game, Events, Force feedback, Turret, and Frame. The interface is provided by CIG, not owned by GameGlass. Fields can change and differ between LIVE and PTU. [S1][S2]
2. **Investigate the newer triggerable-action API before expanding keyboard simulation.** Community-maintained API/schema research documents `ListTriggerableActions` and `TriggerGameAction` in 5.0-era builds. It also reports build-dependent availability; do not assume every LIVE/PTU build exposes commands. [S2][S3]
3. **Dynamic page switching and visual feedback are proven product patterns.** A Dec. 15, 2026 Stream Deck Commander product advertises 140 actions, 319 icons, live telemetry, automatic ship/on-foot page switching, animated ship holograms, and rotary/touch controls. Treat it as a benchmark, not proof every function is available to our hardware. [S4]
4. **Community joystick systems solve device-order and modifier limitations with virtual devices and input middleware.** Joystick Gremlin, vJoy, HIDHide, and device-order practices can be valuable for HOSAS users, but MasterControl should avoid adding a mandatory middleware stack unless it solves a real user problem. [S5][S6]
5. **CIG supports portable XML control profiles.** Players can export/import XML mappings, share them, and use console commands to load or reorder devices. MasterControl should consider an optional binding audit/import-export utility, not silently rewrite user bindings. [S7]

## Priority recommendations

| Priority | Recommendation | Reason |
|---|---|---|
| P0 | Build a version-aware local telemetry adapter and diagnostic screen | It is the strongest route to accurate dynamic keys and dial telemetry. |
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
