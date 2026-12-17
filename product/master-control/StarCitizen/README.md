# Star Citizen MasterHUB profiles

Master Control includes a separate **Windows Controls** desktop profile, which is active outside Star Citizen. Ship Controls remains the Star Citizen Home/default profile. When `StarCitizen.exe` becomes the foreground process, **Star Citizen - Personal Controls** activates automatically. Press the rotary dial to switch between Personal Controls and **Star Citizen - Ship Controls**. Both Star Citizen profiles have 15 labeled LCD keys with bundled Lucide vector icons.

## Ship Controls

MOBIGLAS F1 · STARMAP F2 · COMMS F11 · CAMERA F4 · LANDING N · VTOL K · LIGHTS L · DECOUPLE C · NAV MODE B · CHAFF J · DECOY H · GIMBAL G · POWER U · ENGINES I · SHIELDS O.

## Personal Controls

INTERACT F (500 ms hold) · INVENTORY I · MOBIGLAS F1 · STARMAP F2 · COMMS F11 · CHAT F12 · SIDEARM 3 · PRIMARY 1 · SECONDARY 2 · GADGET 4 · GRENADE G · RELOAD R · FLASHLIGHT T · JUMP Space · PRONE Ctrl.

These are the profile's configured bindings. Verify them in the current in-game Keybindings menu if custom binds or patches have changed the defaults.

## Faders, knobs, and rollers

Ship Controls assigns the five faders to 10-detent keyboard controls: Engines F6 / Alt+F6; Shields F7 / Alt+F7; Weapons F5 / Alt+F5; Speed limiter Alt+F8 / Alt+F9; Acceleration limiter Alt+F10 / Alt+F11. The increase key is listed first. Faders send one hotkey per detent crossed and only while Star Citizen is the foreground application; they are not analog axes.

Personal Controls and Windows Controls leave all five faders unassigned. All three knobs and both rollers remain unassigned in all profiles.

## Rotary dial / Command Bridge HUD

The dial screen is a small circular display, and the HUD renderer clips the interface to a round active area. Rotate to cycle **Flight → Combat → Navigation → Ground → Engineering → Tactical**. Press the dial to switch profiles.

The circular HUD shows a segmented shield/engine/weapons status ring and mode-specific telemetry. The maintained engine fork reads the local Star Citizen gRPC telemetry endpoint at `127.0.0.1:2942`. It is read-only and does not read game memory or modify game files. When telemetry is unavailable, the display reports that state rather than fabricating values. The API is unofficial and patch-sensitive.

Keep tested keyboard/controller controls available until all bindings have been checked in-game and the physical MasterHUB has been tested.
