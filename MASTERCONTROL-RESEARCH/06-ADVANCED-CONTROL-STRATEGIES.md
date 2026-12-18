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

## Additional state-machine findings

The local telemetry research demonstrates that a game action can be context-inactive, rate-limited, filtered, unknown, or refused. A control system therefore needs more than a boolean “pressed” result. Model action lifecycle as: available → requested → accepted/rejected → observed state change (if a matching telemetry field exists). If no observation field exists, label the result “sent/accepted” rather than “state confirmed.” [S19]

For toggles, prefer explicit on/off actions when the API offers them and the current state is known; blindly sending a toggle after a stale reading can invert the desired result. For keyboard fallback, do not claim that the game accepted the command unless a state change is observed.

### Recommended layers

- **Stable base layer:** always-accessible high-frequency ship controls.
- **Context layer:** Combat, Navigation, Industrial, Ground, On-foot.
- **Role layer:** Pilot, Co-pilot, Engineer, Turret, Scanner, Mining/Salvage, Medical.
- **Emergency layer:** a small guarded set, not a general macro page.
- **Manual override:** always available when telemetry is missing or wrong.

### Fader pickup

For the current non-motorized faders, OFF means “send no events.” Re-engagement should establish a fresh baseline and require crossing the current logical detent before output resumes. This is soft takeover, not telemetry synchronization. If the game's current setting cannot be read, show the fader as “relative/un-synced” and never imply its physical position equals the in-game value.
