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
