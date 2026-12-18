# MasterControl 2.0 — Free-First Implementation Plan

## Product decision
MasterControl is a personal-use project. The implementation will prioritize free community resources and open-source code. No commercial icon packs, paid plugins, subscriptions, or new purchases are required by the design.

## What we reuse
- STARCONS as the first artwork candidate after license verification.
- Beyond0Studio and other community icon/profile packs as personal-local candidates pending creator terms.
- SC Telemetry Deck for schema discovery, local API design, action permissions, and MIT example-plugin patterns.
- Hardpoint for telemetry replay, per-ship state, and local security boundaries.
- MIT Stream Deck Star Citizen plugin for dynamic keybinding discovery concepts.
- CoolTEK SDK as a partial MasterHUB protocol reference only.

## What we retain
- Existing MasterControl native hardware driver and device model.
- Existing 15-key / five-fader / dial / three-knob profile and interaction model.
- Existing profile definitions, coordinators, fader pickup state machine, telemetry accumulator, and dial preview behavior unless code audit demonstrates a specific defect.
- Existing production branch, release artifacts, and draft PR history untouched.

## Deliverables
1. Third-party source/license inventory with attribution and checksums.
2. Asset importer and semantic action-to-artwork manifest.
3. Profile coverage report across all existing profiles.
4. Telemetry schema discovery and build compatibility layer.
5. Replay fixtures and tests for telemetry edge cases.
6. Keybinding discovery adapter and mismatch reporting.
7. MasterHUB HID/protocol conformance tests, with physical acceptance clearly marked pending where hardware is unavailable.
8. Installer/package validation only after the artwork and profile asset gate passes.

## Acceptance rules
- No guessed asset mappings.
- No missing image silently replaced with generic art.
- No third-party artwork altered unless its license allows it.
- No network listener enabled by default.
- No action-triggering telemetry enabled without explicit user approval and risk classification.
- No claim of hardware/game testing without actual hardware/game evidence.
- No paid dependency introduced.
- User's existing Personal Controls request remains in scope: update the probe and jump assignments to Equipment and Gadget 2 after verifying their actual profile slots.
- Existing Windows Controls default and Star Citizen profile activation behavior remain intact.

## Current status
This is an implementation plan. Research candidates have been identified; imports and acceptance tests are not yet complete.
