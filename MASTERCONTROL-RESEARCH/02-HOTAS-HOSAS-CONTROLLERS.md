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

## Additional firsthand controller findings

A large HOSAS community author publishes multiple device-specific XML profiles and diagrams, with support for dual T.16000M, VKB Gladiator, Virpil Alpha/Alpha Prime, and HOTAS combinations. The author uses JoyToKey to translate a joystick button into a keyboard modifier because native joystick modifiers are not available in the cited setup. [S28]

Recent player discussions show no single universal HOSAS axis map. Common patterns split rotation and translation between hands; an omni-throttle angle can make twist/translation more intuitive. Some users add rudder pedals for forward/reverse or yaw; others use a thumb hat for vertical strafe. HOTAS remains viable when the throttle has enough additional axes or pedals fill the missing degrees of freedom. HOSAS is frequently preferred for precise 6DOF combat maneuvering, but HOTAS can be more economical or more comfortable for industrial/large-ship work. These are firsthand preferences, not measured performance trials or consensus statistics. [S29][S30]

### MasterControl implications

- Do not try to emulate a flight stick with the five faders. They are discrete/relative controls in the current implementation, not 6DOF axes.
- Do not impose HOSAS assumptions on a keyboard/controller user.
- For future integrations, offer optional binding templates for HOSAS, HOTAS, HOSAM, and gamepad users.
- Preserve the player's existing joystick XML and device order. Device-order errors can make correct bindings appear swapped; Subliminal's guide recommends correcting order in Star Citizen with pp_resortdevices, not editing exported XML by hand. [S5][S6]
- Avoid stacking joystick firmware curves, Gremlin curves, and in-game sensitivity curves without measuring the combined result.
