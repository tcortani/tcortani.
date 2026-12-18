# Community Failure Modes and Lessons

## Documented problems

- Similar bindings across Joystick and Mouse categories can produce odd or conflicting behavior; CIG explicitly warns users to review such conflicts. [S8]
- Device enumeration can change when controllers are connected/disconnected; community guides recommend checking detected devices and using `i_DumpDeviceInformation` and `pp_resortdevices` only after confirming visible device order. [S5][S6][S1]
- Some community profiles require middleware, virtual devices, or HID hiding; users must install and configure those dependencies correctly. [S5][S6]
- Community telemetry/action tools explicitly warn that available fields and commands depend on game build and vehicle. [S3][S15]
- GameGlass' reference notes telemetry is actively developed and can differ between LIVE and PTU. [S2]

## MasterControl failure prevention

- Do not assume fixed joystick IDs.
- Do not silently duplicate keyboard/mouse bindings.
- Do not assume telemetry schema is static.
- Do not show stale data as live.
- Do not trigger actions without checking availability and context.
- Do not auto-switch profiles without a manual override.
- Do not let a missing image token silently become a misleading default icon.
- Do not make optional middleware a hard dependency.
- Test reconnect, profile transition, and game patch changes.

## Evidence limitation

This initial packet captures documented failure patterns, not a statistical survey of community complaints. More firsthand forum/video research is needed before claiming frequency or consensus.

## Additional documented failure modes

- A 2025 wooden button-box builder reported that cooler-power controls did not work as expected after fabrication. This illustrates the risk of trusting an untested label/binding pair. [S22]
- Community telemetry/action integration reports that recent 5.0 PTU builds stop registering the local gRPC service even when telemetry config is set. This is a game-build compatibility break, not a local MasterControl parsing defect. [S19]
- The telemetry schema explicitly warns that fields can be absent, optional, or default-suppressed; shield-face order is unknown, door state was not observed, and seat events are inconsistent. [S19]
- HOSAS users report left/right device order swaps after controller changes; fix the game device order rather than editing the XML chart by hand. [S5][S6]
- A custom cockpit can be visually convincing but have no game feedback. A 2025 printed panel builder noted that their landing-gear indicator was only a switch state, not the actual in-game gear state. This is precisely the distinction MasterControl's telemetry layer must preserve. [S21]

### Do not reproduce these failure patterns

1. Treat a physical switch state as proof of in-game state.
2. Treat a command send as proof of game acceptance.
3. Treat a missing field as false/zero.
4. Assume a telemetry endpoint exists because its config flag is present.
5. Trust a fixed action list across game patches.
6. Label a control “working” because a community XML contains a binding.
7. Use a toggle when a reliable explicit set-state action exists.
