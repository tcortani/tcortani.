# Stream Deck, Smart Displays and Dynamic Control Surfaces

## Competitive benchmark: Star Citizen Commander

Respawn Icons announced Star Citizen Commander for Stream Deck + on Dec. 15, 2026. The product page describes:
- 140 actions for flight, combat, mining, salvage, and on-foot play.
- 319 PNG icons.
- Live telemetry and automatic page switching between ship and on-foot contexts.
- More than 100 ship holograms, including a multi-key shield display.
- Rotary controls for weapon/thruster/shield power and configuration navigation.
- Notifications and warnings on the touch strip. [S4]

A companion XENEON EDGE release describes a 20-key touchscreen layout with 21 pages and similar automatic context changes. [S12]

These are vendor claims, not independent performance tests, but they are specific enough to serve as a feature benchmark.

## MasterControl opportunity

1. Automatic context detection with manual override and clear fallback.
2. Dynamic state-aware icons, not just static per-profile art.
3. A central multi-key ship visualization only if telemetry supports it and the image does not obscure action labels.
4. Physical dial navigation that previews the next destination and confirms on click.
5. Rotary controls for frequently adjusted system values only if the game's action/binding interface supports safe adjustment.
6. Warnings and notifications that do not require constant screen attention.

## Compatibility warning

The Commander product targets Stream Deck hardware/software and Corsair XENEON EDGE in separate editions. It does not establish Cooler Master MasterHUB compatibility. Reuse ideas, not proprietary assets or code.

## MasterHUB integration questions

- Does the Cooler Master SDK/API expose key image upload, key press/release, dial display, fader/knob values, and RGB control?
- What is the supported transport and reconnection model?
- Are image updates synchronous or queued?
- What are per-key image dimensions, format, and refresh constraints?
- How are device firmware and module identities discovered?

These must be answered from the actual MasterHUB SDK/software or source; do not infer API compatibility from other Stream Deck products.

## SDK and ecosystem research

### Stream Deck SDK: useful interaction reference, not a MasterHUB driver

Elgato's current SDK supports runtime key-image changes, action states, and dial/touch-strip layouts. It documents two supported key states for ordinary toggle patterns; dynamic state images are updated by the plugin. Stream Deck + dials receive rotation/touch events and can render runtime values and indicators on the touch strip. [S34]

This validates the design pattern of state-aware icons and a rotary preview surface. It does not imply MasterHUB exposes the same APIs or has the same display dimensions/refresh rate.

### Touch Portal

Touch Portal's plugin API supports both static fire-and-forget actions and dynamic plugins that exchange actions, states, and events over a local socket. It does not provide an official SDK; community-maintained language SDKs exist. It is useful as an optional bridge or comparison point, but not necessary inside MasterControl. [S35]

### GameGlass

GameGlass supports Star Citizen telemetry variables in Forge labels and gauges. Its own support documentation says the Star Citizen plugin is free, while some broader multi-device and advanced panel features require Pro. Its current pricing page lists monthly, annual, and lifetime plans; recheck before quoting prices in product decisions. [S36][S37]

### SC Telemetry Deck

The SC Telemetry Deck project is a particularly relevant open-source reference: Stream Deck plugin plus standalone web app, local gRPC telemetry, local REST bridge, logs, external tokens, plugin processes, and a VoiceAttack example. The repository is MPL-2.0; example folders may carry separate MIT notices. Review the exact file license before copying any code. [S19]

### Commercial benchmark

Star Citizen Commander advertises 140 actions, 319 icons, automatic pages, live telemetry, ship holograms, and rotary controls for Stream Deck +/XL. This is a vendor feature claim and a useful competitive benchmark, not independent verification or proof of MasterHUB compatibility. [S4]

### Practical MasterControl design patterns

- Make key imagery a render of the current action/state, not a mutable one-time assignment that can be lost on profile reload.
- Keep the desired state in the profile model; derive the displayed state from profile + telemetry + availability.
- Use explicit action-state transitions (unknown, unavailable, inactive, active, pending, error).
- Do not rely on two-state toggles alone for multi-step game values.
- On the dial, preview the pending selection, show the exact target, and confirm by click; return to the prior telemetry view only after confirmation/cancel timeout.


## New modular cockpit framework: VerseMFD

VerseMFD is a newly announced free MFD framework from the VerseGuide community. It describes a drag-and-drop panel builder for values, actions, custom elements and logic blocks; MFDs with multiple pages; automatic page switching based on being seated/on foot/flying/mining; seat-aware disabling/hiding of actions; and a module system for VIRPIL, Stream Deck, Corsair iCUE/XENEON EDGE, OBS, ASUS ROG Azoth, FleetYards and VerseGuide Desktop. Its website lists 70+ layouts and 12 themes; the launch post mentions example themes and an icon library. It is currently a new release/beta, and no Cooler Master MasterHUB module is listed. [S43][S44]

**Implication:** VerseMFD is the strongest newly discovered competitor for the general MFD/dashboard layer. MasterControl should not duplicate a complete multi-screen MFD designer unless we have a clear differentiator. Our defensible niche is the exact MasterHUB tactile surface, persistent smart-key art, physical fader/knob semantics, and a coherent control profile system. A future VerseMFD module could be evaluated, but its own app license and module API need review before code reuse.

## New companion and telemetry projects

- **Hardpoint:** Apache-2.0 dashboard and companion app with per-ship dashboards, action buttons through telemetry API, companion screens, and fleet/CIC status. It offers a good reference for schema-driven state, reconnect/replay, and explicit data-sharing permissions. The repo's last push predates the latest telemetry re-enable report, so compatibility is not confirmed. [S49][S50]
- **MFD DIY:** a no-code browser MFD builder is still labelled in development and sample data is marked DEMO DATA. Do not depend on it until a working release and live telemetry test exist. [S56]
- **Hardpoint/other community rigs:** a Dec. 13 player project describes MFD pages on any screen, Stream Deck keys with live values, automatic flight/on-foot/turret switching, voice callouts and MOZA force-feedback scripting. This is a useful demonstration of the expanding ecosystem, but its actual repo/license and current build compatibility need verification before integration. [S52]
