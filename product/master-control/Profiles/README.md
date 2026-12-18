# Star Citizen profiles

All eleven profile JSONs (Windows Controls plus ten Star Citizen profiles) are bundled in the Windows installer and portable package. A separate profile ZIP is not required.

For a manual profile update from the product source bundle:

1. Close Master Control.
2. Run `INSTALL-PROFILES.ps1` to add missing profiles while preserving existing profile customizations and settings.
3. Use `INSTALL-PROFILES.ps1 -CleanInstall` only when you deliberately want a fresh setup; it archives the existing `%APPDATA%\MasterHub` folder to a timestamped backup, installs all eleven defaults, and initializes Windows Controls as active. It does not import old settings or profiles.

Open Master Control. **Ship Controls** is the Star Citizen Home/default profile; **Windows Controls** is the active desktop runtime profile. When `StarCitizen.exe` is foreground, **Personal Controls** activates automatically. The main dial selects vehicle/profile context; Knob 1 previews/confirms a job and Knob 2 previews/confirms a crew station.

**Before use:** verify every configured key against the current in-game Keybindings screen. The profile files contain intended mappings, not automatic detection of your personal keybinds.

Ship Controls and Personal Controls are exclusively for Star Citizen. Windows Controls is the desktop profile. The Command Bridge dial shows live telemetry when the game's local API is available and rotates through Flight, Combat, Navigation, Ground, Engineering, and Tactical. Telemetry is optional and patch-sensitive; unavailable telemetry should be shown as unavailable, not treated as a control failure.

The Ship Controls profile uses three 10-detent relative faders: Weapons toggle (retained because the current 15-key layout has no dedicated Weapons button), Speed Limiter, and Acceleration Limiter. Engines and Shields remain on their dedicated buttons, so their redundant fader toggles are removed; two faders remain unassigned. The bottom 5% is OFF; re-engagement begins at 8% and establishes a fresh pickup baseline, so the fader never sends a jump to zero or replays movement made outside the game. These are relative detent controls, not analog axes, and they do not read the game's current setting. Specialist roles disable pilot fader commands and display role-specific continuous-control candidates on the five slider cards; candidates remain BIND REQUIRED until validated against the installed game configuration. Other vehicle/role faders remain unassigned until their exact current-game bindings and safe behavior are verified. Knob 1 and Knob 2 are active preview-and-confirm selectors for job and crew station. Knob 3 remains unassigned until a distinct, safe, verified operational function is available.

## Adding other game, home, or family profiles

Use the Master Control **Profiles** page to create a new blank profile or start from a ready-made template. Link a profile to a game/application if you want it to switch automatically when that program is in the foreground. Otherwise activate it manually.

For button art, select a key in the deck editor and use its **Image** tab. For dial art, select the Dial module and use **Upload image** in the Dial inspector. Export as `.mhdeck` to include supported pictures when backing up or sharing.

During installation, the source archive's 30 PNG checksums are verified first. The 15 Ship Controls PNGs are then tinted electric blue (#00A8FF) and the 15 Personal Controls PNGs neon amber (#FFAA00), while the dark artwork background remains near-black; the installed checksum manifest is regenerated and tested. Vehicle-profile Lucide icons use their profile's neon accent. See [VEHICLE-PROFILE-LAYOUT.md](../StarCitizen/VEHICLE-PROFILE-LAYOUT.md) for every vehicle profile's key mapping, artwork icon, and telemetry alias. See the full [customization guide](../CUSTOMIZING-PROFILES.md). Profiles in one Windows account are not private from other people using that same account. Separate Windows user accounts provide separate profile folders and account permissions.


## In-game selector hierarchy

The main dial selects the vehicle/profile. Knob 1 previews and confirms the job; knob 2 previews and confirms a station within that job. The same control must be pressed to confirm its own preview. A preview cancels after five seconds or when the main dial is pressed. The third knob remains unassigned until a distinct, verified operational function is available.

Job and station choices are stored per detected vehicle class when live telemetry supplies one; otherwise they fall back to the vehicle-profile key. Specialist crew roles are manual selections and are visibly marked for station verification because the current telemetry feed does not identify the operator's seat. The dial shows active and pending choices separately, then returns to the live dashboard with the confirmed role and station shown in its context line. Salvage remote-turret station selection switches the dashboard to the combat page.

Role-specific fader labels are attached to the five fixed slider positions. Candidate functions for other roles remain unbound and display **BIND REQUIRED** until checked against the user's installed Star Citizen action map. Unsupported roles stay unassigned rather than receiving guessed commands.
