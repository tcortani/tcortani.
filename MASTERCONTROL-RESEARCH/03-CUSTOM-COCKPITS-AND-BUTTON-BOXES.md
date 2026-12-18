# Custom Cockpits and Button Boxes

## Observed patterns

Community cockpit builds range from low-cost Android/tablet touch panels to dedicated button boxes, Stream Decks, rotary encoders, and custom printed panels. One community discussion describes a roughly $50 Android tablet with a low-cost touch-controller app; it is a single-user report, not evidence of broad consensus. [S11]

The strongest recurring design principle is to reserve physical controls for frequent, tactile, or safety-critical functions and use displays for context, status, and less frequent commands.

## Practical build lessons

- Group by operational task rather than by arbitrary control type.
- Put emergency and high-consequence actions in stable locations.
- Make active/inactive states visually distinct.
- Use a physical control for frequent adjustments; use a touchscreen for menus and long-tail actions.
- Keep labels legible at actual viewing distance.
- Design for profile loss, device disconnect, and game updates.
- Ensure the user can operate core controls if telemetry is unavailable.

## MasterControl application

The 15 IPS keys are ideal for frequently used actions with strong iconography and state feedback. The dial and three knobs can handle navigation/selection and value adjustment. The five faders are valuable only where analog ranges are meaningfully supported.

Do not copy a cockpit's appearance without understanding its input path, game bindings, and telemetry source.
