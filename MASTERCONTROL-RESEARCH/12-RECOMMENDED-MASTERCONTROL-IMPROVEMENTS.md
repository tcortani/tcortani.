# Recommended MasterControl Improvements

## P0 — architecture and reliability

1. Implement a version-aware gRPC telemetry client for the local CIG interface.
2. Add a telemetry diagnostics page: service enabled, endpoint reachable, schema/build, last frame, per-section age, missing fields.
3. Keep read-only telemetry and action dispatch in separate services.
4. Probe for action RPCs at runtime; do not assume their existence. If unavailable, fall back to explicitly configured user bindings.
5. Build a binding inventory and conflict report from exported XML, with user approval for changes.
6. Normalize every telemetry field with source, timestamp, optionality, and confidence.

## P1 — usability

1. Reliable ship/on-foot/vehicle context detection plus manual override.
2. Dynamic key feedback for gear, lights, weapon availability, warnings, and connection state where fields exist.
3. Role layouts with manual selection and telemetry-assisted hints.
4. Dial preview/confirm with safe cancellation and return-to-telemetry behavior.
5. Fader pickup/disengage semantics with actual analog-path verification.
6. Stable visual grammar separating profile hue, active state, availability, stale data, and warnings.

## P2 — advanced features

1. Ship hologram/diagram spanning multiple keys, if data supports directional state and image rendering constraints.
2. Notifications for warnings/invites only where the telemetry/event interface supports them.
3. Optional Gremlin/vJoy/HIDHide integration for users with complex HOTAS/HOSAS rigs.
4. Exportable control packs with XML binding references and diagrams.

## Avoid

- Memory reading or unsupported process injection.
- Blind macro chains that depend on UI timing.
- Pretending absent telemetry is zero.
- Automatically remapping user controls without consent.
- Mandatory external middleware for a MasterHUB-only user.
- Assigning rollers/knobs without a verified useful function.
- Shipping vendor icons or proprietary ship holograms without permission.

## Decision test

A proposed feature should be accepted only if it improves gameplay utility, reliability, or ergonomics enough to justify its maintenance burden. Record the actual game build and evidence.

## Final gap analysis against the current repository

| Category | Current MasterControl state | Community/game evidence | Gap | Recommended action |
|---|---|---|---|---|
| Keybinding source of truth | Profiles contain hardcoded hotkeys | RSI supports per-device XML export/import and conflict reporting | Profile defaults can diverge from user bindings | Add read-only XML import/audit and conflict report; never overwrite silently. |
| Ship key coverage | 15-key base page covers navigation, landing, VTOL, lights, decoupled, NAV, countermeasures, gimbal, power toggles | Players frequently prioritize targeting, missile mode, scanning/ping, boost, brake, cruise and flight-ready | Important actions are buried or absent | Fill Combat/Navigation context pages before changing the stable base map. |
| Telemetry compatibility | Read-only gRPC client and parser are present | Latest tested 5.0 PTU builds did not start the endpoint; LIVE 4.10.3 marked active | Current product messaging risks implying telemetry is always available | Add explicit build/service availability state and a diagnostic reason. |
| Telemetry semantics | Partial-section merge, 3-second expiry, parser tests | Missing/default/optional values and sentinel values are common; some fields unreliable | Some UI may overstate confidence if it treats fields as always present | Preserve presence, optionality, schema version, timestamps and stale status per section. |
| Game actions | Current MasterControl uses keyboard fallback; telemetry is read-only | Trigger RPC existed on earlier 5.0 PTU builds but is unavailable on latest tested PTU builds | No dependable native action endpoint yet | Keep keyboard path. Build a feature probe/allowlist only when service is present and validated. |
| Faders | Five relative detent controls; 0–5 discrete levels; OFF zone/pickup | Power pools have discrete allocation; telemetry does not expose numeric allocations | Cannot sync exact in-game values; repeat can overshoot | Keep relative, suppress repeat, show “relative/un-synced,” validate all increase/decrease bindings. |
| Dynamic key states | Gear/VTOL/master-mode/power state parser | Telemetry can expose lights, warning annunciators, weapon readiness, countermeasure counts and flight instruments on supported builds | More useful state fields could be added, but build support differs | Expand only when each field is present and live-tested. |
| Crew/job selection | Manual preview/confirm selectors | Crew role and seat name available; operator mode PTU-only and incomplete | Automatic station inference unreliable | Keep manual-first, telemetry-assisted; do not equate generic CREW with Engineer. |
| Hardware driver | Existing custom device service | CoolTEK only provides partial HID/serial/software-mode primitives | Full input/output protocol remains a risk | Audit CoolTEK as a reference, then document/implement HID reports with hardware tests. |
| Knobs/rollers | Two selectors; knob 3 and rollers unassigned | Community cockpit practice favors tactile controls, but no compelling proven MasterHUB roller mapping found | Filling unused controls would add complexity | Keep them unassigned until a tested use case exists. |
| Visual feedback | Profile-driven icon system and state rendering | Stream Deck SDK demonstrates runtime key-image updates and dial feedback | MasterHUB behavior and image persistence still need physical verification | Keep single authoritative render state; add reconnect/profile-switch regression tests. |

## Prioritized implementation decisions

### Essential corrections (P0)
1. Telemetry capability negotiation and explicit unavailable status by game build.
2. Preserve read-only telemetry as a separate subsystem from input dispatch.
3. XML binding inventory/conflict audit; validate every profile key against current game bindings.
4. Maintain unknown/stale/present distinctions; do not convert absent to zero or false.
5. Verify fader single-step/repeat behavior and keep OFF/pickup semantics.

### High-value improvements (P1)
1. Add Combat and Navigation key pages for target pins/lock, missile operator/type, ping/scanning, boost/brake/cruise.
2. Add dynamic key feedback for lights, warning annunciators, weapon readiness and countermeasure counts when supported.
3. Improve role detection using locomotion, crew role and seat name when fresh, while retaining manual override.
4. Use CoolTEK as a low-level device reference, not as a drop-in dependency.
5. Add diagnostics that distinguish endpoint disabled, endpoint not registered, no character spawned, stale stream, schema mismatch, and unsupported build.

### Optional advanced capabilities (P2)
1. Telemetry-driven warnings/alerts and a compact ship status diagram.
2. Optional VoiceAttack or Touch Portal bridge via a local, permission-limited adapter.
3. HOSAS/HOTAS binding template import/export and device-order diagnostics.
4. Multi-key shield visualization only after face order is verified.

### Deliberately avoid
- Making the application unusable when telemetry is disabled by the game.
- Treating a 5.0 PTU action API as guaranteed or stable.
- Exposing the unauthenticated plaintext gRPC endpoint to the LAN.
- Claiming exact power allocation values from on/off telemetry.
- Assigning both rollers or knob 3 merely to use every control.
- Mandatory purchases, premium tablet apps, or virtual joystick middleware for the MasterHUB-only setup.
- Reusing proprietary Stream Deck/Commander artwork or code without rights.

### Cost-aware implementation
Everything in P0 can be researched and prototyped with the existing MasterHUB, existing PC, user-exported XML, and local captures. No additional controller, screen, or subscription is required.


## Dec. 18 telemetry update: revised priority

The December 18 reports that telemetry was re-enabled on a newer PTU patch mean the correct P0 is no longer “assume the PTU endpoint is unavailable.” It is **runtime capability negotiation and schema discovery**. The newest build may expose more fields/actions and may support remote access with a game passphrase. The old disabled-build matrix remains historically useful but is not current for the latest patch report. [S47][S48][S45]

### Additional competitor gap

VerseMFD already covers much of the general external-MFD space: modular page builder, telemetry/action panels, automatic context pages, seat-aware action filtering, and broad screen/module support. Hardpoint covers per-ship dashboards, game actions and fleet status. MasterControl should differentiate on reliable MasterHUB hardware integration, the 15 IPS keys' persistent art, fader/knob/roller handling, profile UX and gamepad/keyboard fallback—not spend months rebuilding a generic tablet dashboard. [S43][S44][S49]

### New P0/P1 decisions
- **P0:** Probe current 5.0 telemetry endpoint, authenticate with the passphrase only if the game requires it, scan schema at runtime, and enumerate actions from the running service.
- **P0:** If LAN access is enabled, keep it private; do not expose plaintext game gRPC to the internet. Use a local authenticated/encrypted proxy for any remote client.
- **P1:** Evaluate the Hardpoint schema/replay architecture and VerseMFD module model as references; no dependency until build compatibility and licensing are proven.
- **P1:** Build an offline binding visualization/test utility inspired by HotasHelper, using the user's XML locally.
