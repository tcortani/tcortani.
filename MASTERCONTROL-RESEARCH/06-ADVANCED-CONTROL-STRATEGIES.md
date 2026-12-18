# Advanced Control Strategies

## Patterns worth evaluating

- Contextual layers: ship, on-foot, ground vehicle, and specialist role.
- Shift/modifier layers: increase action capacity but can increase cognitive load.
- Short/long press and double-tap: useful for secondary actions, but only with clear feedback and no latency surprises.
- Safe confirmation: preview then click-confirm for destructive or mode-changing actions.
- Automatic context switch: switch when telemetry reliably reports seat/vehicle state, but always provide manual override.
- Input pickup: for non-centering faders, wait until physical position crosses current logical value before taking control to avoid jumps.
- Fail-safe neutral/disengaged state: a disabled fader must not hold or freeze a prior value unintentionally.
- Explicit action availability: gray/disable unavailable commands rather than pretending they are executable.

## Recommended interaction contract

Every control definition should include:
- Action ID.
- Contexts in which it is valid.
- Input gesture and debounce.
- Confirmation requirement.
- Telemetry state expected after action.
- Timeout and retry policy.
- Feedback state: pending, accepted, rejected, unavailable, unknown.

Avoid macros that depend on timing through menus or UI coordinates. Prefer game-supported actions or direct configured bindings.
