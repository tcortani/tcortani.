# HOTAS, HOSAS and Multi-Controller Systems

## What experienced users do

HOSAS layouts commonly allocate primary rotational flight axes to one stick and translational strafe axes to the other, while throttle/slider/pedals are assigned to additional continuous controls. Exact left/right assignments vary; verify the user's handedness and preference rather than prescribing one universal layout. NOMAN's guide covers inversion and device-order troubleshooting. [S10]

Community profiles often pair XML mappings with Joystick Gremlin configurations, diagrams, virtual joystick devices, and HIDHide filtering. This solves device ordering and adds modifier, long/short press, axis remapping, and macro behavior. [S5][S6]

## Analog versus discrete

Prefer analog for:
- 6DOF translation and rotation.
- Throttle/forward thrust.
- Fine aiming or turret movement.
- Variable zoom or sensitivity only where the game exposes a continuous axis.
- Any control where intermediate values are useful and predictable.

Prefer discrete buttons for:
- Toggles, mode changes, confirmations, target cycling, gear/lights, and emergency commands.
- Actions where an accidental intermediate value is meaningless or unsafe.

## Dead zones and curves

Do not copy a curve from another pilot. Device mechanics, stick tension, sensor noise, and desired precision differ. A sound process is:
1. Inspect raw axis behavior.
2. Calibrate in the device/middleware layer.
3. Apply a small dead zone only if drift requires it.
4. Tune curve with repeatable in-game tests.
5. Avoid stacking multiple curve/dead-zone layers without understanding combined response.

## MasterControl relevance

The MasterHUB is not a substitute for a full analog flight stick. Its faders/knobs can complement an existing controller but should not be presented as flight axes until their resolution, return behavior, and game binding support are verified.

Keep Joystick Gremlin/vJoy/HIDHide integration optional. MasterControl can offer export/import diagnostics and detect visible device-order changes without forcing a virtual-device architecture on all users.
