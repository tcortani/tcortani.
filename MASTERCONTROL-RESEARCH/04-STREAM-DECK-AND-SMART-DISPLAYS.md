# Stream Deck, Smart Displays and Dynamic Control Surfaces

## Competitive benchmark: Star Citizen Commander

Respawn Icons announced Star Citizen Commander for Stream Deck + on Dec. 15, 2026. The product page describes:
- 140 actions for flight, combat, mining, salvage, and on-foot play.
- 319 PNG icons.
- Live telemetry and automatic page switching between ship and on-foot contexts.
- More than 100 ship holograms, including a multi-key shield display.
- Rotary controls for weapon/thruster/shield power and configuration navigation.
- Notifications and warnings on the touch strip. [S4]

A companion XENEON EDGE release describes a 20-key touchscreen layout with 21 pages and similar automatic context changes. [S13]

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
