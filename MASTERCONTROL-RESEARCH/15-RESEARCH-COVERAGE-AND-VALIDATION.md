# Research Coverage, Validation and Remaining Unknowns

**Research date:** 2026-12-18  
**Repository scope:** Research branch only. No production code or production branch files were changed.  
**Purpose:** Record what was investigated, how strong the evidence is, and what still requires direct validation.

## Coverage matrix

| Area requested | Research completed | Evidence base | Confidence / limitation |
|---|---|---|---|
| Star Citizen keybindings | Keyboard/mouse, ship, on-foot, EVA, ground vehicle, combat, targeting, shields, power, mining, salvage, scanning and MFD workflows reviewed. | RSI keybinding/profile docs, community key maps, Reddit, GremlinEx docs, video tutorials. | HIGH for official XML workflow; MEDIUM/LOW for individual default key maps because some are dated and user bindings vary. |
| HOTAS/HOSAS | Dual-stick, stick/throttle, pedals, omni-throttle, modifier workarounds, axis allocation and device-order problems reviewed. | BuzZzKiller XML profiles, Subliminal's docs, Reddit firsthand layouts, YouTube demonstrations. | MEDIUM; axis choice is personal and no controlled performance study was found. |
| Custom cockpit/button boxes | Arduino Pro Micro, Teensy, Raspberry Pi Pico, USB encoders, 3D printing, laser cutting, wooden panels, modular simpit builds and displays reviewed. | RSI Community Hub, Reddit, Arduino Blog, YouTube, Thingiverse references. | MEDIUM; build descriptions are firsthand but do not prove every binding works on current builds. |
| Stream Deck/smart displays | Dynamic key images, state models, dial/touch-strip, Stream Deck Commander, GameGlass, Touch Portal, VoiceAttack and local telemetry bridges reviewed. | Elgato SDK, product release pages, app docs, open-source code and demonstrations. | HIGH for documented SDK behavior; MEDIUM for vendor feature claims and game integration compatibility. |
| Telemetry | Local gRPC protocol, schema, fields, action RPCs, version changes, optionality, partial frames, staleness, privacy, PTU outage and Dec. 18 re-enable reports reviewed. | GameGlass field catalogue, SC Telemetry Deck source/docs/changelog, VerseGuide Desktop implementation docs, Reddit reports, RSI Community Hub and PTU channel status. | MEDIUM-HIGH for observed builds; Dec. 18 re-enable is freshly reported and still needs exact-build confirmation. |
| Advanced controls | Context switching, layers, manual overrides, preview/confirm, fader pickup, action result states and emergency safeguards reviewed. | Commercial product patterns, telemetry RPC status codes, joystick middleware docs, DIY cockpit examples. | MEDIUM; recommendations are engineering synthesis rather than a universal player standard. |
| Multi-crew roles | Pilot/gunner/crew/seat fields, PTU operator-mode list and role-specific gameplay categories reviewed. | Telemetry schema, community guides and game data references. | MEDIUM; current telemetry does not reliably identify every station or engineer role. |
| Ergonomics/accessibility | Reachability, tactile control, guarded switches, display distance, stable positions, color/icon semantics and cognitive load reviewed. | Physical build descriptions and human-factors design principles. | MEDIUM; no formal usability study was found for the MasterHUB specifically. |
| Failure analysis | Binding conflicts, device order, missing state feedback, telemetry service outage, invalid action status, and fabricated-but-unverified controls reviewed. | RSI docs, telemetry source, Reddit build reports and GremlinEx docs. | MEDIUM; no statistical frequency claims are made. |
| MasterControl hardware | Actual 15 keys, 5 faders, 2 rollers, dial IPS and 3 knobs compared with current profile files and partial SDK. | Current repository profiles/docs, CoolTEK SDK source, Elgato/Touch Portal docs. | HIGH for current repository declarations and inspected SDK source; physical behavior remains untested. |
| Open-source alternatives | SC Telemetry Deck, CoolTEK SDK, GremlinEx, Subliminal bindings, GameGlass, Touch Portal and VoiceAttack examples reviewed. | Source repositories, licenses, official docs. | HIGH for inspected code/licensing statements; exact integration compatibility still requires a build/test. |

## Most important validated conclusions

1. Star Citizen keybinding XML is portable and is the best source for a user's actual mappings. MasterControl should parse/audit it read-only before suggesting changes.
2. HOSAS offers a useful axis advantage for 6DOF combat, but HOTAS can work with adequate extra axes/pedals; neither should be treated as mandatory.
3. Tactile controls are most valuable for frequent or safety-critical operations. Dynamic displays are valuable for context and state, but a static button box can misrepresent game state.
4. The local telemetry interface is an observed, undocumented game interface. Its availability varies by game build. The latest tested PTU builds in the source register did not start the service.
5. The telemetry schema includes useful ship/player state, but does not expose all cockpit/MFD information. Numeric power-allocation values and confirmed shield-face ordering are not available in the reviewed reference.
6. TriggerGameAction existed on earlier 5.0 PTU builds, but it must not be treated as a stable production command interface.
7. The CoolTEK SDK is not a complete MasterHUB driver. It currently supplies device identification and limited HID software-mode primitives.
8. MasterControl's dial preview/confirm and manual role selectors are sound patterns. Telemetry should assist, not take away manual control.
9. The five faders should remain relative/discrete and visibly unsynchronized unless a verified numeric feedback source becomes available.
10. Leaving knob 3 and both rollers unassigned is a valid design decision until a tested task justifies using them.

## Evidence quality rules used

- **HIGH:** official documentation, inspected source code, repeatable protocol/schema documentation, or a demonstrated API contract.
- **MEDIUM:** detailed firsthand implementation, product documentation, or multiple consistent community reports.
- **LOW:** isolated anecdote, speculation, old/unverified mapping, or incomplete evidence.

A high confidence rating for a repository means the source code was inspected; it does not mean the software works with the user's current game/hardware. Vendor feature lists are labelled as vendor claims. Reddit votes and comments are not treated as proof of consensus.

## Remaining questions that require physical or live-game access

These cannot be resolved reliably from public web research alone:

1. What exact Star Citizen LIVE/PTU build is installed on the user's PC, and does its local telemetry service register?
2. Does the user's game log show the gRPC service registration and initialization messages?
3. Which fields are actually emitted for the user's ships and stations, and which values are omitted?
4. Does the MasterHUB firmware expose the exact HID input/output reports needed for every key, fader, knob, roller and display?
5. What are the image dimensions, payload format, refresh rate, RGB report format, and reconnect semantics for the user's modules?
6. Do all five faders produce reliable values/detents through the current driver, and does OFF/pickup prevent jumps under rapid profile changes?
7. Do the current power bindings move exactly one level per event, and does holding a key cause repeat/full allocation?
8. Does the custom acceleration-limiter binding exist in the user's exported XML and game settings?
9. Do gear, VTOL, lights, weapon readiness, and other telemetry states update correctly during real gameplay?
10. Do ship-specific roles, turrets, scanners, mining and salvage seats expose reliable seat/crew/operator data?

## Research-only change boundary

This branch contains research documents only. The existing development branch and draft PR #6 were not merged, reset, or edited by this research pass. The research packet does not claim that the production code is complete, that all 165 art assets exist, or that hardware/game integration has passed physical testing.

## Recommended next validation sequence

1. Obtain the exact installed game build and inspect the local game log.
2. Export the user's current keybinding XML.
3. Run a read-only telemetry availability probe and capture the stream if available.
4. Inspect the MasterHUB HID report behavior on each physical module.
5. Build a control-by-control verification sheet and test the existing mappings.
6. Only after those results, decide which research recommendations become implementation tasks.


## Same-day breaking update — telemetry status and new ecosystem projects

On Dec. 18, multiple community posts reported that a small patch after the 5.0 RC1 PTU build re-enabled telemetry and added new actions/options. A community advisory earlier that morning still showed telemetry disabled, and the SC Telemetry Deck build matrix had last tested the prior disabled build. Therefore the correct evidence classification is **MEDIUM / freshly reported / not yet independently build-verified**, not confirmed official capability. [S47][S48][S19]

VerseGuide Desktop's current README and local API docs describe a passphrase-authenticated gRPC connection to the game, optional external/LAN access, and a separate paired WebSocket API for VerseMFD. The game gRPC is described as plaintext; the passphrase is not TLS. Remote access should remain disabled unless needed. [S45][S46]

VerseMFD is a new free modular MFD framework with automatic context switching and seat-aware actions. Hardpoint is an Apache-2.0 telemetry dashboard/fleet project, but its last repository push predates the latest PTU changes. HotasHelper provides a useful bindings visualization/testing pattern. [S43][S44][S49][S53]

### Spectrum coverage note

Search-indexed Spectrum forum discussions specifically about MasterHUB/Stream Deck/HOSAS were not reliably surfaced in this pass. RSI Community Hub project posts, official Knowledge Base pages, the DevTracker and Reddit were accessible and reviewed. The packet does not claim to have exhaustively read private/login-gated Spectrum threads. Relevant official Community Hub posts are listed separately in the source register.


**Source register size:** 57 numbered references are catalogued in 13-SOURCE-REGISTER.md. The packet distinguishes official documentation, inspected source code, firsthand community demonstrations, vendor claims, and breaking reports.
