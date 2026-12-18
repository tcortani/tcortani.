# Community Failure Modes and Lessons

## Documented problems

- Similar bindings across Joystick and Mouse categories can produce odd or conflicting behavior; CIG explicitly warns users to review such conflicts. [S8]
- Device enumeration can change when controllers are connected/disconnected; community guides recommend checking detected devices and using `i_DumpDeviceInformation` and `pp_resortdevices` only after confirming visible device order. [S5][S6][S1]
- Some community profiles require middleware, virtual devices, or HID hiding; users must install and configure those dependencies correctly. [S5][S6]
- Community telemetry/action tools explicitly warn that available fields and commands depend on game build and vehicle. [S3][S16]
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
