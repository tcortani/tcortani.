# MasterControl 2.0 — Reuse and Integration Audit

**Execution branch:** `master-control-2.0/execution`  
**Audit date:** 2026-12-18  
**Status:** Active engineering record; decisions below distinguish source review from integrated code and physical verification.

## Evidence rules

- **Inspected** means repository files and applicable license text were reviewed.
- **Adapted/integrated** means code or assets have been committed into MasterControl. A citation or design influence is not integration.
- **Automated-tested** means a named automated test or CI gate passed.
- **Physically verified** requires the actual MasterHUB hardware or live game; CI simulation is not sufficient.

## Reuse decision matrix

| Subsystem | Existing MasterControl | External source inspected | Decision | Current evidence / remaining work |
|---|---|---|---|---|
| MasterHUB discovery and HID | `src/MasterHub.Core/Devices/MasterHubManager.cs`, `Native/*`, `HardwareWatchdog.cs` | CoolTEK SDK: `module.rs`, `hid/handle.rs`, `product_id.rs`, module capability files | **Retain current C# driver; adapt device-ID/protocol findings selectively.** Do not embed Rust SDK into .NET app merely to reuse code. | CoolTEK SDK is dual MIT/Apache-2.0 and currently models HID modules/capabilities, serial numbers and software mode. Its documented scope is not proof of complete IPS key/fader/dial/knob support. Compare product IDs and handshake behavior against our native implementation; physical test still required. |
| MasterHUB input/output modules | Existing manager exposes 15 keys, 5 sliders, 2 rollers, 3 knobs and dial events; setters cover LEDs and displays. | CoolTEK SDK module definitions and capability implementations. | **Retain pending physical protocol comparison.** | Existing C# surface is broader than the inspected SDK module abstractions. Verify exact module PIDs, reports, display protocol, RGB and reconnect behavior on physical hardware. |
| Star Citizen gRPC transport | `StarCitizenTelemetryService.cs` uses HTTP/2 plaintext gRPC framing on loopback `127.0.0.1:2942`. | SC Telemetry Deck `docs/api/game-telemetry-api.md`; CIC/Hardpoint `crates/sc-game/src/client.rs`, `schema.rs`, `replay.rs`. | **Retain C# transport; adapt dynamic-schema and replay design.** | Hardpoint's Apache-2.0 Rust client uses dynamic protobuf descriptors, explicit RPC paths, frame conversion and replay. Porting the Rust crate wholesale is not justified. Current C# client is schema-specific and needs version compatibility fixtures and explicit unsupported-schema reporting. |
| Telemetry schema and parsing | `StarCitizenTelemetryService.cs` contains framing and parsing/accumulation; tests under `tests/MasterHub.Core.Tests/StarCitizen`. | SC Telemetry Deck API documentation and captured schema; Hardpoint `schema.rs`, `PROTOCOL.md`. | **Adapt schema strategy and fixtures; do not copy a stale schema as current truth.** | CIG telemetry is build-dependent and has no gRPC reflection. Add versioned schema fixtures, unknown-field handling where possible, and replay tests. Verify current LIVE build separately. |
| Telemetry replay/testing | Existing parser/state tests; no evidence of a full replay subsystem. | Hardpoint `crates/sc-game/src/replay.rs` and replay tests. | **Adapt the replay contract into C# test infrastructure.** | Apache-2.0 permits adaptation with license/NOTICE obligations. Implement deterministic frame playback/fakes and malformed/out-of-order fixtures; not yet integrated. |
| Star Citizen keybinding discovery | Product profile JSON currently contains explicit key parameters. | Archived MIT `mhwlng/streamdeck-starcitizen`: `SC/SCDefaultProfile.cs`, `SC/SCFile.cs`, `SC/SCUiText.cs`, `p4kFile/*`, README. | **Reuse parsing approach selectively; avoid importing unrelated Stream Deck UI and legacy dependencies.** | The project reads the game's P4K data, extracts defaultProfile.xml and localization, and resolves localized keyboard names. Its MIT license allows reuse with notice. Need inspect extraction dependencies and separate third-party SharpZipLib license before importing. Runtime parsing of user keybindings should be added as an optional binding-discovery feature, not silently overwrite profiles. |
| Star Citizen key artwork | Original generator `product/master-control/GENERATE-ARTWORK.py`; 165 manifest-mapped assets generated during CI. | STARCONS actual PNG/SVG collection; license text inspected. | **Do not bundle STARCONS. Build optional local import only if feasible and user-local.** | STARCONS contains 138 288px button/icon assets but license explicitly prohibits redistribution and commercial use. No STARCONS assets have been committed. Current generated set needs visual/semantic quality inspection; file count alone is not acceptance. |
| Other community artwork | Current generated art only. | Beyond0Studio, KVT Korp, Glitched in Orbit candidates identified; individual asset licenses not verified. | **No import until license is verified.** | Treat as research candidates, not redistributable assets. Obtain permission or use local-only workflow where terms allow. |
| Profile coordination | `StarCitizenProfileCoordinator.cs`, role coordinator and 11 JSON profile definitions. | Hardpoint role/state model and telemetry concepts. | **Retain current C# coordinators; use external telemetry semantics as cross-check.** | Automated profile validation exists. Verify all role selection semantics and current user-approved personal key assignments. |
| Fader state machine | `StarCitizenFaderPickupState.cs`; six detents with bottom OFF and pickup. | No directly comparable MasterHUB fader implementation established from candidates. | **Retain and strengthen tests.** | CI profile test reports five faders mapped to Engines, Shields, Weapons, Speed Limiter and Acceleration Limiter. This is not six independent allocation-channel control; reconcile the product requirement and actual game semantics before claiming six-way control. |
| Dial and knob selection | Dial/knob view models and hardware events; product selector configuration. | Stream Deck+ dial behavior in archived MIT plugin; CoolTEK module capability definitions. | **Retain product-specific UI; borrow interaction test cases only.** | Verify preview/confirm/return-to-telemetry and all three knob clicks with hardware. |
| Installer and release | Existing PowerShell/Windows packaging workflows. | No external installer donor required. | **Retain; fix release pipeline.** | Current CI passed. Windows product pipeline failed at artwork validation due one stale manifest flag; corrected on execution branch and must rerun. |

## License and redistribution register

| Source | License evidence | Redistribution decision |
|---|---|---|
| CoolTEK SDK | Repository includes MIT and Apache-2.0 license files. | Reusable with applicable notices if code is adapted; currently source reviewed, not embedded. |
| CIC / Hardpoint | Apache-2.0 `LICENSE` and `NOTICE`. | Reusable/adaptable with license and NOTICE preservation; no Rust crate copied into MasterControl yet. |
| SC Telemetry Deck | Repository MPL-2.0 license. Example subdirectories may have their own MIT licenses. | Treat each source file by its governing license; do not assume examples inherit the root license. |
| Stream Deck Star Citizen | MIT `LICENSE`. | Code reuse permitted with copyright/license notice. Bundled SharpZipLib subtree has its own license and must be audited separately. |
| STARCONS | Custom personal/educational license; no redistribution, no commercial use, attribution required. | Not included in public source, installer or bundled assets. |
| Beyond0Studio / KVT / Glitched in Orbit | License not yet verified for the exact asset packages. | No redistribution until verified. |

## Immediate engineering actions

1. Rerun the Windows product workflow after correcting the manifest's stale legacy-artwork flag.
2. Inspect all 165 generated assets via contact sheets at actual key dimensions; correct semantically inaccurate glyph mappings and remove generic fallback art for important controls.
3. Compare MasterHUB product IDs, handshake and report formats against CoolTEK SDK; physical validation remains a hard gate.
4. Add a versioned telemetry schema/replay fixture strategy informed by SC Telemetry Deck and Hardpoint.
5. Prototype optional Star Citizen keybinding discovery using the MIT Stream Deck project's P4K/XML/localization approach, with a separate SharpZipLib license audit.
6. Preserve a clear distinction between source-level evidence, automated tests and physical validation.

## Known release blockers

- Physical MasterHUB protocol and all modules are not yet verified on the user's hardware.
- Current telemetry schema compatibility with the user's installed LIVE build has not been verified.
- Artwork has been generated but still requires visual and semantic review.
- No community artwork has been legally integrated; STARCONS is restricted against redistribution.
- Keybinding discovery is researched but not integrated.
- Hardpoint replay/schema design is researched but not integrated.
- The Windows product pipeline must pass after the manifest correction.
