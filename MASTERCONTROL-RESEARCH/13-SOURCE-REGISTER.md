# Source Register

Accessed: 2026-12-18. Confidence is per finding, not an endorsement of every statement on the page.

| ID | Source | Date / status | Evidence level | Relevant finding |
|---|---|---|---|---|
| S1 | RSI Knowledge Base — Create, export, import custom profiles: https://support.robertsspaceindustries.com/hc/en-us/articles/360000183328-Create-export-and-import-custom-profiles | Updated Feb 17, 2026 | HIGH | XML profiles, file path, import/export, console commands, official Thrustmaster dual-stick profile. |
| S2 | GameGlass Star Citizen data reference: https://gameglass.gg/games/star-citizen/data | Live reference, accessed Dec 18, 2026 | HIGH for published field inventory; verify in-game | CIG telemetry source, 152 fields/eight sections, gRPC endpoint and enablement guidance; LIVE/PTU differences. |
| S3 | Sokren SC Telemetry Deck API docs: https://github.com/Sokren/sc-telemetry-deck/blob/main/docs/api/game-telemetry-api.md | Repository current, accessed Dec 18, 2026 | MEDIUM-HIGH | Stream sections, schema, triggerable action RPCs and build caveats; community implementation. |
| S4 | Respawn Icons Commander for Stream Deck +: https://respawnicons.com/news/product-starcitizen-plus | Released Dec 15, 2026 | MEDIUM | Vendor-described 140 actions, 319 icons, telemetry, automatic pages, holograms, rotary controls. |
| S5 | Subliminal's Curated Bindings FAQ: https://subs-curated-bindings.github.io/docs/faq/general-joystick-star-citizen-faq/ | Current docs, accessed Dec 18, 2026 | MEDIUM | Device order, vJoy/HIDHide/Gremlin workflows and modifier/axis remapping rationale. |
| S6 | Subliminal's Curated Bindings docs repository: https://github.com/Subs-Curated-Bindings/docs | Current repository | MEDIUM | Profiles, diagrams, middleware workflows. |
| S7 | RSI Knowledge Base — custom profiles: same as S1 | Feb 17, 2026 | HIGH | Mapping XML location and console commands. |
| S8 | RSI Knowledge Base — Set up keybindings: https://support.robertsspaceindustries.com/hc/en-us/articles/360000134267-Set-up-keybindings-for-your-peripherals | Accessed Dec 18, 2026 | HIGH | Per-peripheral profiles and warning about similar Joystick/Mouse bindings. |
| S9 | BuzZzKiller downloadable bindings Reddit thread: https://www.reddit.com/r/starcitizen/comments/1hf870i/buzzzkillers_downloadable_joystick_bindings/ | Dec 16, 2024 | MEDIUM | Long-running community profile author; joystick modifier workaround and multiple hardware layouts. |
| S10 | NOMAN's Joystick Guide: https://www.nomans.space/guide/nomans-joystick-guide/ | Accessed Dec 18, 2026 | MEDIUM | HOSAS axis inversion, device order, profile save practices. |
| S11 | Reddit DIY button-box / tablet discussion: https://www.reddit.com/r/hotas/comments/1lfy73h | Jun 20, 2025 | LOW | Individual low-cost tablet/button-box examples only. |
| S12 | Respawn Icons Commander for XENEON EDGE: https://respawnicons.com/news/update-eb4f1e88-1962-4692-bb1b-51bad9d27bb6 | Dec 16, 2026 | MEDIUM | 20-key, 21-page touchscreen layout; auto context switching and plugin architecture (vendor-described). |
| S13 | RSI Community Hub — SC Telemetry (Beta): https://robertsspaceindustries.com/community-hub/post/sc-telemetry-beta-live-data-as-overlay-YEGOoAdSoqn6q | Published ~Dec 6, 2026 | MEDIUM-HIGH | Local telemetry, no game memory access, absent values remain blank. Community Hub post, not a formal API specification. |
| S14 | Purzifal sc_make_proto: https://github.com/Purzifal/sc_make_proto | Current repository | MEDIUM | Community schema extraction from StarCitizen.exe; license and version constraints matter. |
| S15 | GremlinEx Star Citizen module: https://muchimi.github.io/JoystickGremlinEx/devices/star_citizen_user_guide/ | Current docs, accessed Dec 18, 2026 | MEDIUM | Telemetry-driven input/state and action integration; explicitly experimental. |
| S16 | Star Citizen Commander product announcement: https://respawnicons.com/news/product-starcitizen-plus-xl | Dec 15, 2026 | MEDIUM | XL Stream Deck edition and five MFD pages with ship power/shield/flight/gunnery/HUD controls. |

## Additional useful sources

- GameGlass telemetry changelog: https://updates.gameglass.gg/changelog/star-citizen-game-telemetry
- GameGlass telemetry help: https://support.gameglass.gg/en/articles/11034560-game-telemetry-and-hardware-monitoring
- NOMAN mouse/keyboard keybind reference: https://www.nomans.space/starcitizen/settings.keybinds.mkb/
- Star Citizen GremlinEx demo: https://muchimi.github.io/JoystickGremlinEx/use_cases_and_solutions/

## Research caveats

- Search-index snippets and vendor pages can be incomplete; verify product claims independently before implementation.
- Community code may be GPL or another license; do not copy code into MasterControl without license review.
- Current game version and exact LIVE/PTU build must be recorded in every implementation test.

## Additional sources from the final research pass

| ID | Source | Date / status | Evidence level | Relevant finding |
|---|---|---|---|---|
| S17 | RSI PTU FAQ: https://support.robertsspaceindustries.com/hc/en-us/articles/115013195927-Public-Test-Universe-PTU-FAQ | Updated Dec. 9, 2026 | HIGH | Official channel status: PTU 5.0, LIVE 4.10.3 at that time. |
| S18 | GameGlass Star Citizen data reference: https://gameglass.gg/games/star-citizen/data | Live reference, accessed Dec. 18, 2026 | HIGH for published catalogue; runtime still needs validation | 152 telemetry fields/eight sections, 25 game-log tags; LIVE active/PTU disabled indicator; field paths and optionality. |
| S19 | Sokren SC Telemetry Deck API docs and README: https://github.com/Sokren/sc-telemetry-deck and https://github.com/Sokren/sc-telemetry-deck/blob/main/docs/api/game-telemetry-api.md | Updated through Dec. 12, 2026 | MEDIUM-HIGH | Observed build matrix, gRPC protocol, action RPCs, status codes, missing/optional fields, staleness and current PTU service failure. Unofficial reverse-engineered interface. |
| S20 | CoolTEK SDK: https://github.com/projectzero7/cooltek-sdk | Last pushed July 23, 2026; repo metadata updated Dec. 6, 2026 | HIGH for inspected source; partial feature status | MIT/Apache SDK identifies MasterHUB modules and implements HID connection, serial and software mode only. |
| S21 | Reddit — My Star Citizen setup with a DIY button box: https://www.reddit.com/r/starcitizen/comments/1if8x36 | Feb. 1, 2025 | MEDIUM | Virpil HOSAS, 3D-printed guards, Inkscape artwork, aluminium-composite face, Leo Bodnar interfaces. |
| S22 | Reddit — I built a cheap button box: https://www.reddit.com/r/starcitizen/comments/1mfxi51 | Aug. 2, 2025 | MEDIUM | Wooden enclosure, arcade USB encoders, laser-cut face; binding validation failure discovered after build. |
| S23 | YouTube — Building a DRAKE Startup Panel for Star Citizen: https://www.youtube.com/watch?v=uFDso9GMOOQ | May 7, 2024 | MEDIUM | Pro Micro, Arduino Joystick Library, 3D-printed panel, STL/sketch, in-game setup. |
| S24 | YouTube — Customize Your Space Sim Experience: DIY Button Box Part 2: https://www.youtube.com/watch?v=EA3Jp_nVHqw | May 13, 2023 | MEDIUM | Pro Micro/Arduino HID button box. |
| S25 | Star Citizen Wiki — Guide:Controls/keybind: https://starcitizen.tools/Guide:Controls/keybind | Last edited Dec. 23, 2023 | MEDIUM for checklist, LOW for current defaults | Broad on-foot, ship, mining, salvage, scan and ground-vehicle binding list; stale date must be disclosed. |
| S26 | Reddit — What's even worth binding?: https://www.reddit.com/r/starcitizen/comments/1snisl1 | Apr. 16, 2026 | LOW-MEDIUM | Player checklist for combat, mining, salvage, landing, VTOL, flight-ready. Individual advice, not consensus. |
| S27 | GremlinEx — Use Cases and Solutions: https://muchimi.github.io/JoystickGremlinEx/use_cases_and_solutions/ | Current docs, accessed Dec. 18, 2026 | MEDIUM | Power allocation page with F5/F6/F7 and Alt+F5/F6/F7, reset F8; component allocations beyond three groups require MFD in the cited build. |
| S28 | Reddit — BuzZzKiller recommended bindings: https://www.reddit.com/r/starcitizen/comments/1e0h4g9/buzzzkillers_recommended_bindings_for_star/ | July 11, 2024 | MEDIUM | Device-specific HOSAS/HOTAS XML and JoyToKey keyboard modifier workaround. |
| S29 | Reddit — PvP and HOTAS: https://www.reddit.com/r/starcitizen/comments/1q677df/pvp_and_hotas/ | Jan. 7, 2026 | LOW-MEDIUM | Recent firsthand axis assignment examples and HOSAS/pedals preferences. |
| S30 | Reddit — HOTAS or HOSAS: https://www.reddit.com/r/starcitizen/comments/1snxcfi/hotas_or_hosas/ | Apr. 17, 2026 | LOW-MEDIUM | Community debate on six-axis coverage and pedals; not a controlled comparison. |
| S31 | RSI Community Hub — Star Citizen Simpit Cockpit Setup Showcase: https://robertsspaceindustries.com/community-hub/post/star-citizen-simpit-cockpit-setup-showcase-e4azmd60g59mx | Approx. 2022 | MEDIUM | Hand-built MDF/styrene simpit, three displays, Thrustmaster MFD Cougar, modular USB HID panels, Virpil HOSAS and pedals. |
| S32 | RSI Community Hub — Star Citizen Simulation Cockpit 3.0: https://robertsspaceindustries.com/community-hub/post/star-citizen-simulation-cockpit-3-0-pt9jb2hfkdqfz | Approx. 2022 | MEDIUM | Plywood cockpit, 3D-printed power panel, laser engraving, trackball, reused PSU for lighting, convertible HOSAS/HOTAS. |
| S33 | RSI Community Hub — Star Trek LCARs inspired Controls for SC: https://robertsspaceindustries.com/community-hub/post/star-trek-lca-rs-inspired-controls-for-sc-1US5FOaBE2hcj | Approx. 2022 | MEDIUM | Two Lenovo M10 tablets, printed stands, MATRIC touch interface and joystick/axis controls. |
| S34 | Elgato Stream Deck SDK — Keys and Dials: https://docs.elgato.com/streamdeck/sdk/guides/keys/ and https://docs.elgato.com/streamdeck/sdk/guides/dials/ | SDK 3.0.6, accessed Dec. 18, 2026 | HIGH | Runtime key images/states and dial/touch-strip event/layout model; hardware-specific, not MasterHUB-compatible by implication. |
| S35 | Touch Portal Plugin API: https://touchportal.com/api/ | API v13.0, accessed Dec. 18, 2026 | HIGH | Static/dynamic plugins, action/state/event exchange, local socket; community SDKs rather than official SDK. |
| S36 | GameGlass Help — Game Telemetry and Hardware Monitoring: https://support.gameglass.gg/en/articles/11034560-game-telemetry-and-hardware-monitoring | Updated within week, accessed Dec. 18, 2026 | HIGH for product behavior | Star Citizen telemetry plugin is free; data variables populate Forge labels/gauges when plugin enabled. |
| S37 | GameGlass pricing: https://gameglass.gg/pricing | Current page, accessed Dec. 18, 2026 | HIGH for displayed plan structure | Pro features include unlimited devices/panels and advanced creation; pricing can change. |
| S38 | RSI Community Hub — SC Telemetry (Beta): https://robertsspaceindustries.com/community-hub/post/sc-telemetry-beta-live-data-as-overlay-YEGOoAdSoqn6q | Approx. Dec. 2026 | MEDIUM | Third-party app description of local-only telemetry, overlay, optional limited actions; not CIG-authored API documentation. |
| S39 | Reddit — How to allocate power segments for engineering: https://www.reddit.com/r/starcitizen/comments/1un88ku/how_to_properly_allocate_power_segments_for/ | July 4, 2026 | LOW-MEDIUM | Community discussion of ship-specific power-segment strategy; values are ship/component dependent. |
| S40 | ExpCarry — Star Citizen Engineering & Resource Network Guide: https://expcarry.com/star-citizen-engineering-resource-network-guide | Updated Oct. 15, 2026 | MEDIUM | Engineering/resource-network explanation; third-party guide, validate against current in-game behavior. |
| S41 | Star Docs — Configure MFDs: https://docs.sc/topics/ships/configure-mfds/ | Last updated Alpha 4.1 | MEDIUM | MFDs are configurable, seat/ship-dependent, and require in-game interaction. |
| S42 | YouTube — Keybinding MFDs for Star Citizen: https://www.youtube.com/watch?v=GwpeNiSiZ-o | Apr. 3, 2025 | MEDIUM | Walkthrough of MFD keybinding approach. |

### Corrections to earlier source notes

- S2/S18 field counts describe the published schema catalogue, not live availability across all game builds.
- S3/S19 action RPCs are build-specific and were not available in the latest tested PTU build matrix.
- The RSI Community Hub SC Telemetry post is a community-authored tool announcement, not an official CIG API specification.
- S25's keybind guide was last edited in 2023; use it as a checklist, not a current authoritative binding file.


## Dec. 18 telemetry and ecosystem additions

| ID | Source | Date / status | Evidence level | Relevant finding |
|---|---|---|---|---|
| S43 | VerseMFD official page: https://verseguide.com/tools/versemfd | Accessed Dec. 18, 2026 | MEDIUM-HIGH for advertised feature set | Free modular MFD framework, 70+ layouts, auto context pages, seat-aware controls, Stream Deck/iCUE/VIRPIL/OBS/ROG Azoth modules; no MasterHUB module listed. |
| S44 | VerseMFD launch discussion: https://www.reddit.com/r/starcitizen/comments/1yn4atr/versemfd_mfdverseguidecom_modular_fully/ | Dec. 17, 2026 | MEDIUM | Author explains modular panel builder, pages, themes, add-ons and device modules; community feedback. |
| S45 | VerseGuide Desktop README: https://gitlab.com/verseguide/VerseGuide-Desktop/-/blob/main/README.md | Updated Dec. 18, 2026 | HIGH for inspected technical description | 5.0+ game telemetry, passphrase, optional remote-PC connection, Local Services Access External, game gRPC transport and PolyForm Noncommercial 1.0.0 license. |
| S46 | VerseGuide Desktop Local API: https://gitlab.com/verseguide/VerseGuide-Desktop/-/blob/main/docs/local-api.md | Accessed Dec. 18, 2026 | HIGH for published API contract | Separate WebSocket API, pairing, read/control scopes, token, subscriptions and access restrictions; not a full game telemetry relay. |
| S47 | Reddit — Telemetry is back! Lets see everyone's projects: https://www.reddit.com/r/starcitizen/comments/1yntpge/telemetry_is_back_lets_see_everyones_projects/ | Dec. 18, 2026 | LOW-MEDIUM / breaking report | Users report a small patch re-enabled telemetry, expanded actions and optional LAN binding; not yet in maintainer's build matrix. |
| S48 | Reddit — State of 5.0 telemetry: https://www.reddit.com/r/starcitizen/comments/1ynuhoh/state_of_50_telemetry/ | Dec. 18, 2026 | LOW-MEDIUM / corroborating report | Multiple users say an overnight/small patch restored telemetry; no exact build/API schema verified. |
| S49 | Hardpoint source repository: https://github.com/SpyIncognito/cic-hardpoint | Created Nov. 22, last pushed Nov. 24, 2026 | HIGH for inspected source/metadata | Apache-2.0 Rust app, gRPC client, replay/scrub, schema crate, per-ship dashboards, game actions, companion and fleet features; not verified on newest PTU. |
| S50 | Hardpoint CIC server: https://github.com/SpyIncognito/cic-panel | Last pushed Nov. 30, 2026 | HIGH for repository metadata/license | Apache-2.0 fleet/CIC server; probably unnecessary for MasterControl's single-user device focus. |
| S51 | Hardpoint developer discussion: https://www.reddit.com/r/starcitizen/comments/1y4mlkr/new_telemetry_isnt_just_a_dashboard_so_much_more/ | Approx. Nov. 2026 | MEDIUM | Developer describes opt-in field sharing, local API-only actions, TLS fleet/companion links and open-source architecture. |
| S52 | Reddit — A better experience for pilots: https://www.reddit.com/r/starcitizen/comments/1yjy9es/a_better_experience_for_pilots_mfd_screens_cougar/ | Dec. 13, 2026 | LOW-MEDIUM | Player describes MFD pages on external displays, Stream Deck live values, auto flight/on-foot/turret pages, voice callouts and MOZA force-feedback script. |
| S53 | RSI Community Hub — HotasHelper.com: https://robertsspaceindustries.com/community-hub/post/hotas-helper-com-mEyGVkaG1q72J | Approx. July 2026 | MEDIUM | Free binding visualizer/tester; upload XML, visualize supported device maps and highlight button presses; author reports 20+ devices. |
| S54 | YouTube — Building a 3D Printed and Laser Engraved Button Box: https://www.youtube.com/watch?v=Mrhiw4ZQZ5Y | May 5, 2022 | MEDIUM | End-to-end CAD, 3D printing, painting, laser engraving, LEDs, assembly and cockpit test. |
| S55 | YouTube — How To Import My Custom Bindings in Star Citizen Alpha 3.22+: https://www.youtube.com/watch?v=47rOd69XFmE | Jan. 14, 2024 | MEDIUM | Detailed joystick profile import, JoyToKey setup, device numbering, inversion and testing walkthrough; version-specific. |
| S56 | MFDIY development observation: https://mfdiy.app/ and https://domainarrivals.com/issues/2026-11-27/domains/mfdiy-app/ | Observed Nov. 27, 2026 | LOW-MEDIUM | In-development no-code browser MFD builder; demo data explicitly labelled; not a dependable integration dependency yet. |
| S57 | RSI Spectrum — Alpha 5.0 RC1 PTU Patch Notes 13459838: https://robertsspaceindustries.com/spectrum/community/SC/forum/190048/thread/all-waves-star-citizen-alpha-5-0-ptu-patch-notes-3 | Dec. 17, 2026 | HIGH for the published patch notes | Official RC1 build/version and patch focus; telemetry re-enable was reported in a later small patch and is not documented in these notes. |

### Status note for breaking telemetry reports

The S47/S48 reports appeared after the earlier S19 build matrix was published. The matrix remains correct for the builds it lists, but it is stale for the latest reported patch. Do not treat the new availability as confirmed until a developer or user tests the exact current build and captures service registration plus a successful stream. The S45/S46 documentation provides the current passphrase/remote-access model, but should also be checked against the exact PTU build.
