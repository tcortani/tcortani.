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

## Additional documented builds

| Build | Hardware/software | What it demonstrates | Limitations / lesson |
|---|---|---|---|
| Arduino/Drake startup panel (May 2024) | 3D-printed Drake-themed panel, Pro Micro, Arduino Joystick Library, downloadable STL/sketch | A low-cost microcontroller can present as a USB joystick and expose custom switches to Star Citizen. | Mostly HID bindings; game-state feedback is a separate problem. [S23] |
| DIY Pro Micro button box (May 2023) | Pro Micro, Arduino IDE/sketch | Simple HID button box that can be replicated without advanced electronics skills. | Button-only; no live game state. [S24] |
| Wooden budget box (Aug 2025) | Wood enclosure, arcade-style USB encoders, laser-cut face | Low-cost tactile panel; one builder found a cooler-power control binding did not work as expected. | Validate every control before engraving/committing the layout. [S22] |
| Printed Virpil cockpit panel (Feb 2025) | Virpil HOSAS, 3D-printed guards, Inkscape artwork, aluminium-composite face, Leo Bodnar BBI-32/BU0836A interfaces | Good use of guarded landing-gear/jettison controls and modular print/design tools. | Builder used two interface boards and avoided Arduino due to coding concerns. [S21] |
| Modular simpit showcase | MDF/sheet styrene, three displays, Thrustmaster MFD Cougar controls, USB joystick switches, Virpil HOSAS, MFG pedals | Displays can run custom scenes and external applications; modular panels and magnetic mounts help reconfigure controls. | Expensive and space-intensive; a design reference, not a budget target. [S31] |
| UndeadParrot simpit | Plywood, 3D-printed power panel, laser-engraved markings, trackball, old PC PSU for 12V LEDs, convertible HOSAS/HOTAS | Reuse of old materials and PSU; modular layout; printable plans shared publicly. | Requires fabrication time and space. [S32] |
| Tablet LCARs panel | Two Lenovo M10 tablets, 3D-printed stands, MATRIC | Tablets can be made into a cohesive touch cockpit and expose joystick/axis functions through software. | Touch has less tactile certainty than physical buttons; premium limits/pricing apply. [S33] |

### Design lessons

1. Guard dangerous actions physically or require an explicit second confirmation.
2. A label/engraving must match the actual binding; test the mapping before permanent faceplate production.
3. Use a replaceable/printed overlay where the control map is still evolving.
4. Reuse old PSUs for low-voltage LED lighting only with appropriate regulation, fusing, and safe wiring.
5. Keep a tactile path for high-frequency controls; do not make every action a touchscreen target.
6. Modular, magnetic or rail-mounted controls reduce rework when the game changes.


## Additional cockpit video demonstration

UndeadParrot's May 5, 2022 video documents a 3D-printed and laser-engraved button-box panel: CAD design, print, finishing, engraving, LEDs, switch assembly and cockpit connection. It is an end-to-end example of a custom physical panel rather than just a finished cockpit photo. [S54]
