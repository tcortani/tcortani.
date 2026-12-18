# MasterControl 2.0 — Free and Open Community Ecosystem

**Research date:** 2026-12-18  
**Target branch:** `master-control-2.0/execution`  
**Policy:** personal-use project; no paid assets, subscriptions, or commercial-pack dependencies.

## Selection rules

1. Prefer permissive or copyleft open-source code with a clear license.
2. Keep third-party assets separate until their redistribution/modification terms are verified.
3. Never assume a free download is open source.
4. Do not copy proprietary logos, artwork, or vendor assets without permission.
5. Record source, license, version/commit, attribution, and any modifications for every imported component.
6. Preserve MasterControl's existing implementation unless a community component is demonstrably better and passes compatibility tests.

## Candidate asset libraries

### STARCONS — first-choice visual candidate
- Source: https://github.com/CitizenRen/STARCONS
- Public repository describes 138 Star Citizen button designs, PNG and SVG formats, including unframed icons and manufacturer themes (RSI, DRAKE, Anvil).
- Repository includes LICENSE.txt. **Import gate:** inspect the exact license text and any asset-specific notices before copying files into MasterControl. Do not infer terms from the word “public”.
- Best use: source artwork for key backgrounds/icons where the action matches; map existing artwork to MasterControl key definitions without changing the original source files.
- Adaptation: build MasterControl's neon profile treatment as a separate runtime frame/background layer; retain source artwork unchanged where the license requires it.
- Status: candidate identified; files not yet imported or validated.

### Beyond0Studio — animated icon/profile candidate
- Community announcement: https://robertsspaceindustries.com/community-hub/post/stream-deck-animated-icons-for-star-citizen-1HrVN5dhaQUHr
- Download: https://beyond0studio.com/o7/
- Announcement describes a free animated GIF collection and a prestructured Stream Deck profile, with categories including ship systems, communications, cargo, vehicle, infantry, turret, targeting, mining, and salvage.
- License/redistribution terms were not established in this research pass. **Do not copy assets into a redistributable build until terms are confirmed.** A user-local personal import may be possible subject to the creator's terms.
- Best use: inspect category coverage and profile hierarchy; evaluate GIFs for MasterHUB IPS-key support only after confirming format/protocol behavior.
- Status: candidate identified; terms and files pending inspection.

### Other community packs
- KVT Korp SC-K3: free community icon pack and Stream Deck XL profile; source discussion: https://www.reddit.com/r/starcitizen/comments/1dvfeq6/icon_pack_and_streamdeck_profiles_by_kvt_korp/
- Glitched in Orbit pack: https://robertsspaceindustries.com/community-hub/post/free-star-citizen-stream-deck-icons-hkrdHGRCM8hTt
- These are useful references for action coverage and profile organization. Their asset-specific licenses/permissions must be checked before importing or redistributing.
- Commercial Respawn Icons packs are explicitly excluded from the project dependency plan.

## Code and telemetry candidates

### SC Telemetry Deck
- Source: https://github.com/Sokren/sc-telemetry-deck
- Application license: MPL-2.0 from 0.4.0; example plugins are MIT-licensed. The project states its own logos/icons are all-rights-reserved and excluded from those licenses.
- Relevant ideas/code: game schema scan, dynamic field discovery, local documented API, explicit access rights, action audit logs, build-aware compatibility, and example plugin patterns.
- Critical compatibility issue: repository documentation reports that the local telemetry service was unavailable on certain 5.0 PTU builds through Dec. 11, 2026. A later Dec. 18 community report says telemetry may be restored; this must be validated against the user's exact game build before relying on it.
- Integration rule: keep imported MPL-covered files under MPL-2.0 and retain required notices/source availability. MIT examples may be used with their copyright/license notices. Do not import reserved logos/icons.
- Status: high-priority technical reference and potential code donor after file-level license review.

### Hardpoint / CIC
- Source: https://github.com/SpyIncognito/cic-hardpoint
- License: Apache-2.0; preserve LICENSE and NOTICE requirements.
- Relevant ideas: telemetry replay, per-ship dashboard model, common telemetry schema, local-only default, explicit opt-in for network sharing, bounded local bus, verified releases.
- Status: high-priority architecture/test reference; avoid adding fleet networking to MasterControl unless separately requested.

### Stream Deck Star Citizen keybinding plugin
- Source: https://github.com/mhwlng/streamdeck-starcitizen
- License reported as MIT; verify repository LICENSE before code import.
- Relevant ideas: derive displayed bindings from Star Citizen's own binding data, support localized key labels, and avoid hard-coded keyboard assumptions.
- Limitation: project documentation says its static buttons do not provide live game-state feedback and it does not include artwork or ready-made profiles.
- Status: study binding discovery/parser approach; do not adopt its UI as a dependency.

### STARCONS
- Source: https://github.com/CitizenRen/STARCONS
- Relevant assets described above; inspect license before import.
- Status: visual asset candidate, not a runtime dependency.

### VerseMFD / VerseGuide
- Announcement: https://www.reddit.com/r/starcitizen/comments/1yn4atr/versemfd_mfdverseguidecom_modular_fully/
- Modular panel builder and community add-ons are interesting UX references. The announcement's open-source example add-ons do not establish that the full application or all content is open source.
- Status: architecture reference only until repository/API/license scope is confirmed.

## MasterHUB hardware candidate

### CoolTEK SDK
- Source: https://github.com/projectzero7/cooltek-sdk
- Dual MIT/Apache-2.0.
- Repository describes MasterHUB support as partial. Treat as a protocol cross-reference and test reference, not a complete hardware driver.
- Existing native C# HID implementation remains the primary path until the SDK demonstrates full coverage and passes real-device acceptance tests.

## Proposed integration architecture

1. Keep MasterControl's profile model and hardware driver as the controlling layer.
2. Add a manifest-driven asset importer. It should preserve original filenames, source URL, author, license, checksum, dimensions, animation format, and attribution.
3. Build a semantic action map: game action -> MasterControl action ID -> source asset candidate -> key slot/profile. Never map by filename guess alone.
4. Provide an asset preview and unresolved/missing-asset report before writing mappings.
5. Render profile neon backgrounds and active/inactive states as MasterControl-owned UI layers; do not alter third-party artwork unless its license permits it.
6. Use a shared telemetry schema with per-field source/build metadata and freshness state.
7. Add recorded telemetry fixtures and replay tests for partial updates, unknown fields, false/zero values, expiry, disconnect, and reconnect.
8. Discover keybindings from the user's Star Citizen mapping data where possible; label unknown or unbound actions explicitly.
9. Default to local-only and read-only telemetry. Any game action path must be separately permissioned and logged.
10. Keep commercial/proprietary asset packs out of the source repository and installer.

## Immediate import sequence

- [ ] Inspect STARCONS LICENSE.txt and asset directory structure.
- [ ] Inspect Beyond0Studio archive and terms; if direct retrieval is unavailable, request the user-provided archive.
- [ ] Inspect KVT Korp and Glitched in Orbit licenses/terms.
- [ ] Inventory all existing MasterControl artwork/profile mappings before importing anything.
- [ ] Create a source-attributed asset inventory and semantic action mapping report.
- [ ] Import only files with confirmed permissions; keep uncertain personal-use files user-local.
- [ ] Run image-format, dimensions, animation, missing-file, duplicate, and profile-coverage validators.
- [ ] Build and run all automated tests; physical MasterHUB acceptance remains required for hardware claims.

## Evidence boundary

This document records research candidates, not completed imports. No third-party artwork or code is considered integrated until the source archive/repository files have been inspected, license requirements recorded, and the resulting assets/code validated in the 2.0 branch.
