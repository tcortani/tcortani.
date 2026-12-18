# Ergonomics, Accessibility and Human Factors

## Principles

- Keep high-frequency and emergency functions in stable physical locations.
- Group controls by task and operational phase.
- Use shape/icon plus color; never encode meaning by color alone.
- Use high contrast and large symbols for television-distance viewing.
- Keep inactive keys dark and active keys bright, but ensure active state is not confused with telemetry state.
- Avoid text/icon overlap and avoid tiny labels.
- Confirm high-consequence actions; do not require confirmation for every routine tap.
- Maintain consistent key positions across related profiles where muscle memory matters.
- Provide a keyboard fallback and a clear no-telemetry mode.
- Avoid rapid automatic page changes that steal control during a critical action.

## Suggested visual state model

Separate:
1. Profile identity color.
2. Action availability.
3. Action active/inactive state.
4. Telemetry freshness/connection state.
5. Error or warning state.

These dimensions should not all be represented by the same hue. Use icon shape, border/pulse, and explicit status markers in addition to color.

## Additional human-factors findings from physical builds

Firsthand panel builders repeatedly use guards/covers for emergency ejection or jettison, large easy-to-locate momentary controls for high-frequency functions, tactile toggles where state is obvious, and labels/engraving for muscle memory. One 2025 builder explicitly reported discovering after fabrication that a cooler power binding did not behave as expected. That is a strong reason to validate every mapping in game before producing permanent art or enclosure labels. [S21][S22][S31]

For MasterControl:
- Keep dangerous commands away from routine controls and require a deliberate confirmation.
- Make the same high-frequency action occupy the same physical key across related contexts where possible.
- Never rely on color alone: use distinct icon silhouettes and labels.
- At television distance, favor simple high-contrast icons and short labels over tiny numerical readouts.
- Show connection/freshness separately from action active state.
- Avoid automatic context switching during a combat interaction; debounce, require stable telemetry, and preserve manual override.
