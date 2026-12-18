# MasterControl Hardware Opportunity Analysis

## Inventory under review

- 15 IPS smart keys.
- Five physical faders.
- Two rollers (currently unassigned).
- One Encoder IPS display/main dial with click.
- Three independent knobs with click.
- MasterControl software; Windows Controls profile outside Star Citizen.

## 15 keys

Use stable core positions for frequent actions and dynamic pages for context-specific actions. A candidate ship layout should reserve keys for flight-ready/power, landing gear, lights, quantum travel, targeting, countermeasures, communication, and frequently used ship operations. Remaining keys should be chosen from actual user bindings and gameplay roles, not a speculative universal map.

Use dynamic imagery for genuine state changes: gear state, lights, ship/on-foot context, action availability, and warnings. The telemetry field must exist and be verified before showing a live state.

## Five faders

The hardware has five faders while the game's power triangle uses three principal pools (weapons, shields, engines) in many control contexts; the exact current UI/controls need verification. Do not assume six physical or six independently writable power values based on an on-screen six-bar representation.

Candidate mapping:
1. Weapons power.
2. Shields power.
3. Engines/thrusters power.
4. Speed limiter or another verified continuous control.
5. Contextual function only if a stable analog binding exists; otherwise leave disengaged or use desktop audio.

Use pickup-on-engage and explicit OFF/disengage zones. Test whether Star Citizen accepts analog values through the selected input path. A key press simulation is not equivalent to an analog axis.

## Main dial

Retain preview-then-click-confirm for profile/role navigation. It reduces accidental context changes. When idle, restore a useful telemetry page; when telemetry is stale, clearly show its age/status.

## Three knobs

Potential uses:
- Knob 1: job/role selection.
- Knob 2: crew station selection.
- Knob 3: user-configurable precision or contextual function, only after an actual supported continuous/step action is selected.

Independent click should confirm selection or toggle a mode, with visible preview. Do not assign a speculative action just to occupy the knob.

## Two rollers

Leave unassigned until their hardware semantics and useful functions are verified. Candidate uses might be master volume, UI navigation, or a continuous value, but no assignment is recommended without testing.

## Important caveat

This is an opportunity analysis, not a final binding chart. Actual hardware resolution, SDK behavior, in-game bindings, and user preferences must be tested.


### Personal-key decision still needing reconciliation

The checked-in Personal Controls profile currently assigns the final two positions to Jump and Prone. The earlier agreed design direction was to use Equipment and Gadget 2 instead. Treat the checked-in mapping as not yet reconciled with that decision; do not assume the repository's current labels are the final approved personal layout. The exact in-game actions and user's exported bindings must be checked before changing them.
