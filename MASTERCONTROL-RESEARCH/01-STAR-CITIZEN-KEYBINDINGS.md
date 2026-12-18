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

## Additional binding research and corrections

### What belongs on a physical panel

The current community key map is useful as a checklist, but its page identifies itself as last modified Dec. 23, 2023. Do not treat it as an authoritative 2026 default map. RSI's own instructions explain per-device profiles and conflict detection; the user's exported XML is the right source of truth for their installed build and chosen bindings. [S1][S8][S25]

The community map and recent player discussions repeatedly identify the following functions as easy to overlook:
- Target lock/unlock, target pin 1–3, cycle attackers/hostiles/friendlies.
- Missile operator mode, missile type, armed missile count, countermeasures.
- Scanning mode/ping and scan-angle adjustment.
- Cruise control, speed limiter, space brake, boost, decoupled mode.
- Landing request, gear, VTOL, flight-ready, exit seat.
- Mining laser power, consumable slots, laser/gimbal selection.
- Salvage mode, beam mode/modifier, beam spacing, and gimbal.
- MFD navigation and frequently used MFD actions.
Community players specifically call out targeting, missiles, countermeasures, mining/salvage mode changes, speed limiter, landing, VTOL, and flight-ready as valuable at-hand controls. [S26][S27]

### MasterControl current ship-key gap analysis

The current Ship Controls profile reserves all 15 keys for MobiGlas, Starmap, Comms, Camera, Landing, VTOL, Lights, Decoupled, NAV mode, Chaff, Decoy, Gimbal, Power, Engines, and Shields. That is a coherent general cockpit baseline, but it omits direct keys for target lock/pins, missile operator mode, scan/ping, boost, space brake, cruise control, and flight-ready. These should be considered for contextual pages, not all forced onto the base 15-key page.

Suggested hierarchy:
1. Keep landing gear, VTOL, lights, countermeasures, mode/flight readiness, and navigation stable.
2. Put target lock/pins, missile mode/type, and combat-specific targeting on the Combat page.
3. Put ping/scanning, quantum travel, route/MFD navigation, and comms on Navigation.
4. Put mining/salvage tool-mode/beam controls on Industrial pages.
5. Leave long-tail settings and text-entry functions on keyboard/MFD interaction.

### Personal controls

The on-foot profile should prioritize Interact, Inventory, mobiGlas, weapon selection, reload, gadget/utility, grenade, medpen, flashlight, and visor wipe. Jump, crouch/prone, and movement remain on the user's preferred keyboard/controller where that is faster and less error-prone. Current community maps list sidearm/primary/secondary/gadget/melee, reload, grenade, medpen, suit light, visor wipe, mobiGlas, Starmap, and comms. [S25]

### Modifiers and binding portability

BuzZzKiller documents that Star Citizen does not natively support joystick-button modifiers in the profiles discussed; their published HOSAS/HOTAS layouts use JoyToKey to map a joystick button to a keyboard modifier, doubling the available combinations. This is a community workaround, not a required MasterControl dependency. MasterControl's own 15 keys already provide physical context selection, so do not add a modifier layer unless it materially improves a specific layout. [S28]

### Binding validation rule

Any key label in a MasterControl profile must be validated against the current game Keybindings screen or the user's exported XML. Default labels in community guides are starting points only. Never silently alter the user's XML. Build a conflict report and show the user the exact conflicting actions before proposing a fix.


## Binding visualization tool: HotasHelper

A RSI Community Hub author released HotasHelper.com to upload Star Citizen binding exports and see the bindings laid out on the actual supported device, with button-press highlighting for testing. The author reports support for more than 20 devices and a free/no-ad model. This is a valuable reference for a MasterControl XML binding inspector: show each device's button map, highlight a control when pressed, and flag missing/conflicting bindings. Because the tool asks users to upload XML, MasterControl should prefer local/offline parsing and never upload a user's keybind file without explicit consent. [S53]

## Additional MFD and DIY videos

- BuzZzKiller's Jan. 14, 2024 video walks through installing and testing custom bindings, joystick numbering, JoyToKey and throttle inversion. It is a practical tutorial, but its Alpha 3.22+ context is older than the current game; reuse the workflow concepts, not its exact mappings. [S55]
- K1ngChAo5's Apr. 3, 2025 MFD binding walkthrough covers binding MFDs for common ships/ground vehicles. Validate current control names and UI because ship MFDs evolve. [S42]
