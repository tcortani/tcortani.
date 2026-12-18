# Star Citizen Keybindings and Control Model

## Official workflow

CIG documents Advanced Controls Customization, per-peripheral selection, saving/exporting mappings as XML, importing community profiles, and console commands. Mapping files live under the game install's `USER\Client\0\Controls\Mappings` directory. CIG also documents `pp_rebindkeys`, `pp_resortdevices`, `pp_rebindkeys export all <name>`, and `i_DumpDeviceInformation`. [S1]

Official setup instructions warn that similar bindings across Joystick and Mouse categories can produce unexpected behavior. The UI reports conflicts during binding capture. [S8]

## Community patterns

- Experienced HOSAS authors publish device-specific XML layouts, diagrams, and middleware profiles rather than assuming a universal layout. [S9]
- BuzZzKiller's community layouts use a keyboard modifier generated from a joystick button to work around Star Citizen's lack of native joystick-button modifiers in the cited guide. [S10]
- Subliminal's curated configuration docs describe vJoy/HIDHide/Joystick Gremlin device consolidation, device hiding, and the need to keep Windows/SC device enumeration stable. [S5][S6]
- Community joystick guides emphasize correct axis inversion, device order, and testing before saving a baseline profile. [S10]

## What this means for MasterControl

MasterControl's 15 keys should not blindly replace every keyboard binding. The panel is best for high-frequency, high-consequence, context-sensitive functions and visual state. Keep long-tail commands and text entry on keyboard.

Recommended groups:
- **Ship essentials:** flight-ready/power, landing gear, lights, VTOL where supported, quantum travel, targeting/lock, countermeasures, interaction/communication.
- **Combat:** weapon group selection, missile mode/lock/fire, decoys/flares, target cycling, shield/power controls where binding support is confirmed.
- **Navigation/operations:** map, route, scanning, mining/salvage mode, cargo/tractor functions only when applicable to ship/gameplay loop.
- **On foot:** weapon select/reload, inventory, mobiGlas/map, helmet/utility, interaction, medical/equipment actions.
- **Emergency:** clearly separated high-consequence actions with confirmation or guarded press behavior.

Do not hardcode default keys as eternal truths. Bind names and defaults change; source from current exported XML and user config.

## Binding governance recommendation

Create a binding registry with:
- Action identifier and display label.
- Input type (keyboard, mouse, joystick, game action RPC).
- Device/category.
- Modifier and press semantics.
- Conflict status.
- Source (user XML, verified default, user override).
- Game-version stamp.
- Verification date.

Provide a read-only conflict audit first. Never silently overwrite user mappings.

## Research caution

Public key maps are often tied to specific peripherals, firmware, patch versions, and personal preferences. A community layout is a reference, not a universal recommendation.
