# MasterControl 2.0 — Ecosystem and Telemetry Update

**Research date:** 2026-12-18  
**Branch:** `master-control-2.0/execution`  
**Purpose:** Append a same-day research update to the preserved research packet. This document distinguishes source-backed facts from fresh community reports that still need runtime verification.

## Executive changes since the existing packet

The existing research packet correctly identified the Star Citizen local gRPC telemetry interface as undocumented, build-sensitive, and previously disabled on some 5.0 PTU builds. A same-day community report now says a small patch re-enabled telemetry and added actions, including LAN binding. This is a meaningful change in the opportunity landscape, but it is not yet confirmed by the current SC Telemetry Deck build matrix or by a live game test.

The implementation must therefore:
- probe the exact installed build at runtime;
- inspect the game log for service registration;
- query the schema/capabilities exposed by that build rather than assuming an action count;
- retain loopback-only, read-only behavior as the default;
- keep remote/LAN access disabled unless the user explicitly configures a secure, authenticated path;
- fail closed when authentication, schema, or action semantics are unknown.

## New and updated projects

### SC Telemetry Deck

- Repository: https://github.com/Sokren/sc-telemetry-deck
- Current observed release page: https://github.com/Sokren/sc-telemetry-deck/releases
- Latest visible release at research time: **0.5.0-beta.1**, released Dec. 12, 2026.
- License: repository reports MPL-2.0 for the application; examples are MIT-licensed. Preserve notices and review file-level licensing before reuse.
- Useful engineering ideas: schema scan, raw game fields in views, a documented local web API, explicit access tokens with Read/Pilot/Full-pilot tiers, revocable tokens, request logs, external tool/VoiceAttack plugin, encrypted HTTPS pairing for remote companion clients.
- Important caveat: the 0.5.0-beta.1 release notes still say the 5.0 PTU telemetry service had not started on the builds tested through Dec. 11. The beta passphrase behavior was not yet tested against a running game. The Dec. 18 re-enable report postdates that release.
- Recommendation: use its schema-discovery and access-control design as a technical reference. Do not depend on its executable or treat its older build matrix as current proof.

Sources:
- https://github.com/Sokren/sc-telemetry-deck
- https://github.com/Sokren/sc-telemetry-deck/releases
- https://github.com/Sokren/sc-telemetry-deck/blob/main/docs/api/game-telemetry-api.md
- https://github.com/Sokren/sc-telemetry-deck/blob/main/CHANGELOG.md

### Hardpoint / CIC

- Repository: https://github.com/SpyIncognito/cic-hardpoint
- Related fleet server: https://github.com/SpyIncognito/cic-panel
- License: Apache-2.0, including the Hardpoint repository; verify third-party notices for any reuse.
- Current project description: native Windows Rust application; local gRPC telemetry client; replay/scrub; per-ship dashboards; native windows; local HTTP/WebSocket dashboard bus; optional companion tablet/laptop; optional read-only Stream Deck fleet-status plugin; separate fleet/CIC features using TLS and pinned identity keys.
- Useful engineering ideas: one canonical telemetry schema shared by clients, replayable telemetry for tests, headless service mode, bounded local bus, explicit opt-in for network listeners, explicit field-level consent for fleet sharing, verified release hashes/attestations.
- Recommendation: study its telemetry client, state model, replay harness, and consent/security boundaries. Fleet features are not a MasterControl dependency. Do not copy Apache-licensed code without retaining notices and reviewing compatibility with the product's MIT license.

Source:
- https://github.com/SpyIncognito/cic-hardpoint

### VerseMFD / VerseGuide

- Announcement/discussion: https://www.reddit.com/r/starcitizen/comments/1yn4atr/versemfd_mfdverseguidecom_modular_fully/
- Project portal: https://mfd.verseguide.com/
- VerseMFD was announced Dec. 17 as a modular MFD framework with a web-based panel builder, multiple pages, conditional page logic, themes, icon packs, and modules for Virpil HOTAS, Stream Deck, iCUE/XENEON EDGE, OBS, ROG Azoth, VerseGuide, and FleetYards.
- The announcement described it as 5.0 LIVE-focused at launch. The thread author described open-source example add-ons; that does not establish that the whole application or all assets are open source.
- Recommendation: learn from its composable panels, conditional pages, and hardware-module adapter design. Verify repository license and API before any code reuse or integration.

VerseGuide Desktop local API documentation:
- https://gitlab.com/verseguide/VerseGuide-Desktop/-/blob/main/docs/local-api.md
- The documented local API is off by default, loopback-bound by default, and uses pairing/restriction rules. The current documentation describes access intended for VerseMFD rather than a general third-party telemetry gateway.
- Recommendation: do not depend on this API as MasterControl's primary telemetry source.

### Respawn Icons — Star Citizen Commander

- Stream Deck + release: https://respawnicons.com/news/product-starcitizen-plus
- Stream Deck + XL release: https://respawnicons.com/news/product-starcitizen-plus-xl
- XENEON EDGE update: https://respawnicons.com/news/update-eb4f1e88-1962-4692-bb1b-51bad9d27bb6
- Release dates: Dec. 15–16, 2026.
- Vendor-described capabilities include 140 actions, 319 PNG icons, 107 ship holograms, automatic context/page switching, live telemetry, dials/touch strip, and ship/role-specific layouts.
- Evidence level: MEDIUM for product feature descriptions; these are vendor release claims, not independent hardware/game acceptance results.
- Recommendation: study the interaction hierarchy, contextual page switching, dial usage, and per-ship visual treatment. Do not reuse proprietary artwork, icons, or code.

### GameGlass

- Star Citizen telemetry changelog: https://updates.gameglass.gg/changelog/star-citizen-game-telemetry
- Data reference: https://gameglass.gg/games/star-citizen/data
- Help article: https://support.gameglass.gg/en/articles/11034560-game-telemetry-and-hardware-monitoring
- Its current public reference describes 152 data points across eight sections and indicates LIVE active / PTU disabled at the time captured. The Hub added Star Citizen telemetry support in its Nov. 27, 2026 changelog. The data reference explicitly says fields can differ between LIVE and PTU.
- Recommendation: use the field catalogue as a cross-check for telemetry naming/coverage, but not as a replacement for the exact schema and stream emitted by the user's installed build. GameGlass is a useful UX reference for gauges, variables, and state-driven UI; do not make it a runtime dependency.

### Official Star Citizen Community Hub telemetry demonstration

- https://robertsspaceindustries.com/community-hub/post/sc-telemetry-beta-live-data-as-overlay-YEGOoAdSoqn6q
- A community post describes the SC Desktop Launcher telemetry add-on, local data, optional paired LAN display with an access key, and a deliberately limited optional action list.
- The post is not a formal CIG API specification. Treat it as a first-party-community demonstration, not a guaranteed interface contract.
- Useful lesson: preserve local-first privacy, leave remote access disabled by default, and require explicit opt-in for actions.

## Dec. 18 telemetry re-enable report — confidence and implications

Community thread:
- https://www.reddit.com/r/starcitizen/comments/1yntpge/telemetry_is_back_lets_see_everyones_projects/

The post reports that a small patch re-enabled the local telemetry port and added actions, with a LAN-bound listener in addition to local access. Replies corroborate the report but some users had not personally tested it at the time of posting.

This conflicts with the older SC Telemetry Deck build matrix, which was last verified on earlier 5.0 PTU builds. Neither source currently provides a verified exact post-patch build number and reproducible schema/action dump in this research pass.

**Status: unverified community report, high implementation relevance.**

Required next validation on the user's actual PC:
1. Record exact LIVE/PTU channel and build number.
2. Inspect the relevant `Game.log` for telemetry setting values, service registration, and player telemetry initialization.
3. Check listening sockets without assuming the old port/bind behavior.
4. Query the service descriptor/schema and enumerate actions from the running game.
5. Compare loopback and LAN binding; do not enable LAN exposure during initial discovery.
6. Validate one harmless read-only field and one low-risk reversible action only if action calls are explicitly enabled and the user's consent is recorded.
7. Capture unknown/missing fields and errors as diagnostics; never infer unavailable values.

## MasterHUB SDK status

- CoolTEK SDK: https://github.com/projectzero7/cooltek-sdk
- License: dual MIT / Apache-2.0.
- Repository describes MasterHUB support as **partial**. The inspected source and prior research identify device recognition and basic HID/software-mode primitives, not a complete implementation of key image streaming, faders, rollers, knobs, dial rendering, and RGB.
- Recommendation: treat it as a protocol cross-reference and license-reviewed reference only. The existing native C# HID implementation remains the primary candidate, subject to physical validation of every report and module.

## Updated architecture implications

1. Keep the current app's local-only telemetry client as the safe baseline until the new game API is probed.
2. Introduce a capability-discovery boundary separate from typed telemetry parsing. A discovered action must carry its name, parameters, risk classification, source build, and validation state.
3. Keep read and act permissions separate. Default permission is read-only. Unknown/new action categories remain disabled.
4. If a LAN companion is ever added, use authenticated, encrypted pairing with revocable tokens and an explicit network-boundary control. Do not bind the game API directly to 0.0.0.0 or the public internet.
5. Add telemetry replay fixtures so partial messages, unknown fields, action results, and disconnects can be tested without a running game.
6. Keep a build-compatibility ledger; do not convert a community report into a hard-coded protocol assumption.

## Confidence summary

| Finding | Confidence | Reason |
|---|---|---|
| SC Telemetry Deck 0.5.0-beta.1 exists and includes schema scan/access-token work | HIGH | Published release notes and source docs |
| Hardpoint is an Apache-2.0 Rust telemetry/dashboard project with replay and optional fleet features | HIGH | Repository README and license |
| VerseMFD offers modular panels and hardware modules | MEDIUM | Maintainer's current announcement; full licensing/API scope needs inspection |
| Respawn Icons Commander offers a rich Stream Deck+ Star Citizen integration | MEDIUM | Vendor release descriptions |
| GameGlass supports Star Citizen telemetry and publishes a field catalogue | HIGH for product support; MEDIUM for current game-build coverage | Product changelog/help and live field reference |
| Dec. 18 patch restored telemetry and added LAN/action features | LOW–MEDIUM pending exact-build test | Fresh community report and replies, no verified build/schema dump yet |
| MasterHUB CoolTEK SDK is complete | FALSE | Repository marks MasterHUB support partial |

