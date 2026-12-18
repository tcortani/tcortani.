# Master Control — New-Version Audit

**Branch:** `design/profile-visual-system`  
**Pull request:** #6 (draft; open; unmerged)  
**Audit status:** In progress  
**Release status:** Not install-ready

This document records source-verified findings. A requirement is not marked complete merely because a manifest entry, comment, or source-level assertion exists.

## Product baseline verified

- The artwork manifest declares 11 profiles, 165 physical key positions, and 165 newly required assets.
- The manifest explicitly records `legacyArtworkReuseApproved: 0`.
- Cross-checking all 11 current profile JSON files against all 165 manifest entries found **0/165** profile image references mapped to the new proposed asset paths. The current 165 slots consist of 30 old custom image references, 134 Lucide placeholders, and one reserved key with no image.
- The 30 `legacyImageFromOriginalBuild: true` entries are provenance markers identifying old image references. They are not reuse approvals.
- All 11 inspected profile definitions contain 15 keys, 5 sliders, 3 knobs, and a dial configuration.
- The product uses five physical faders (Fader 5), while the approved behavior is six discrete power levels across each fader's travel: levels 0–5 with five transitions. Six levels must not be mistaken for six physical sliders.
- Windows Controls currently has five desktop slider assignments. The Ship Controls profile has five pilot-related assignments. Other Star Citizen profile files currently store five unassigned slider targets; role-selection code applies profile/role configuration dynamically.

## Confirmed legacy artwork/package carryovers

| Classification | File | Finding | Required correction |
|---|---|---|---|
| REPLACE | `.github/workflows/master-control-build.yml` | Expands `Master-Control-Artwork-Source.zip`; requires exactly 30 PNGs at extraction and staging. | Replace with manifest-driven 165-asset validation and staging. |
| REPLACE | `product/master-control/INSTALL-PROFILES.ps1` | Requires the old archive, exactly 30 images and 30 checksums, and only Ship Controls / Personal Controls folders; recolors those old sets at install time. | Replace with the current 165-asset package and per-profile authored artwork. |
| REPLACE | `product/master-control/TEST-INSTALL-PROFILES.ps1` | Requires 30 images/checksums and validates neon recoloring only for Ship Controls and Personal Controls. | Validate all 165 manifest mappings and image properties. |
| REPLACE | `product/master-control/TEST-INSTALLER-SMOKE.ps1` | Expects exactly 30 installed PNGs and checks that 30 remain after uninstall. | Validate the full new asset set and correct uninstall preservation semantics. |
| REWORK | `product/master-control/MAKE-ARTWORK-CONTACT-SHEET.py` | Contact-sheet tool exists for the old source artwork structure. | Make previews derive from the new manifest and all 11 profile directories. |
| REWORK | `product/master-control/Artwork/ARTWORK-MANIFEST.json` | Correctly requires 165 new assets, but the profile JSONs and packaging still point to the old asset source / old package convention. | Make manifest paths, profile image references, asset directory, and package layout agree. |

## Additional confirmed test-suite carryovers

- `product/master-control/TEST-PROFILES.ps1` explicitly requires all eight vehicle profiles to use Lucide image references. That assertion conflicts with the new 165-asset artwork requirement and would reject the intended production artwork.
- The same test script explicitly requires all eight vehicle profiles to keep every slider unassigned. That conflicts with the requirement for profile-/vehicle-specific Star Citizen slider assignments. The existing role fader catalog and saved profile definitions must be reconciled before this assertion is replaced.
- The test script separately hard-codes five Ship Controls fader mappings and five Personal Controls mappings. Those are physical Fader 5 configurations, not six physical inputs.

## Approved fader intent and binding confidence

- Ship Controls: five faders are intended for Engines, Shields, Weapons, Speed Limiter, and Acceleration Limiter. The first three have known/default game bindings; the last two require custom in-game bindings. The current profile and test encode all five, so the last two must be verified against the user's actual Star Citizen keybinds before claiming they work.
- Personal Controls: the function proposal is Optic Zoom, Weapon Zeroing, Strafe Movement Intensity, On-Foot Movement Speed, and Look Sensitivity. The prior discussion did not establish verified bindings for all of these. The current profile binds faders 1, 2, and 4 to wheel/PageUp/PageDown events while 3 and 5 are unassigned. Those current bindings must be treated as unverified until tested in Star Citizen; do not present the labels as proof of working controls.
- Vehicle-specific role fader labels are advisory. The catalog explicitly says unverified game bindings must remain `TargetType.None` and display `BIND REQUIRED`. Keep that safety behavior until each action has a confirmed binding.
- Windows Controls currently assigns Master Output, Mic Input, Foreground App, Other App Audio, and Spotify Music. The user delegated Windows slider choices for practical desktop use; review these as a usability decision, not as a Star Citizen binding issue.

## Control behavior inspected

### Already present in source; still requires tests and device verification

- Main dial rotation previews selectable Star Citizen profiles while the game is foregrounded.
- Main dial press confirms the pending profile selection and restores the Command Bridge display.
- Knob 1 previews jobs; its press confirms.
- Knob 2 previews stations; its press confirms.
- Role selections are stored per vehicle profile; the coordinator notes that crew station cannot safely be inferred from the current telemetry feed.
- Role selector previews time out and return to Command Bridge.
- Five Star Citizen faders have an OFF threshold, engage hysteresis, and a fresh pickup baseline after re-engagement/profile transitions. The prior implementation used ten detents (0–10); it has now been corrected to six discrete levels (0–5) with five transitions. Unit tests were updated to cover the six-level full-travel behavior, OFF zone, pickup, and hysteresis.
- Telemetry service reads the local Star Citizen gRPC endpoint; the UI subscribes and dispatches updates, clears telemetry icon overrides when live telemetry is lost, and restores configured artwork.

These are source observations, not proof of physical hardware operation.

### Confirmed gap / unresolved requirement

- Knob 3 is explicitly left to generic configured behavior and has no Star Citizen contextual precision assignment in the inspected input handler. Its current profile configuration is `RotateAction: None` and `PressAction: None`. The current prompt requires a contextual precision-control role. The exact parameter/function mapping must be reconciled with the user's approved control design before assigning it; do not guess.
- The current device/profile model has five physical faders. The six-level requirement applies to each fader's discrete output levels (0–5), not to the number of physical controls.
- The role-specific fader catalog and dynamic configuration must be checked against every profile/job/station combination before changing saved slider mappings.

## Visual and telemetry notes

- The key icon resolver still uses Lucide glyphs for transient telemetry state indicators (for example gear, VTOL, nav, engine, and shield state). These are not automatically equivalent to generic placeholder key artwork. Preserve or replace them based on their actual runtime role, not by indiscriminately deleting the icon library.
- The telemetry accumulator independently tracks vehicle, weapons, actor, and game sections and expires stale sections after three seconds. Unit tests and live integration still need to verify partial updates, stale transitions, reconnects, and UI recovery.
- Profile-specific themes and full application visual consistency have not yet been validated across all screens.

## Changes made during this audit

- Updated PR #6 title and description to reflect the new-generation scope and explicitly document confirmed legacy package assumptions.
- Added `product/master-control/VALIDATE-ARTWORK.py`, a fail-closed validator requiring 11 profiles, 165 unique manifest mappings, profile/action mapping consistency, zero approved legacy reuse, and 165 present 72×72 PNG assets.
- Added the validator to `.github/workflows/master-control-build.yml` as a release gate. The gate is expected to fail until the profile definitions and all 165 new assets are actually integrated; it prevents a partial or legacy-only package from passing as complete.

## Work remaining

1. Replace all 30-image assumptions in build, installer, clean-install, and smoke-test paths.
2. Establish the final physical asset directory and filename convention; generate and integrate 165 new PNGs.
3. Update all profile image references without changing key actions or assignments.
4. Validate every key image, profile accent, and UI rendering path.
5. Resolve the six-bars-versus-five-faders distinction without inventing hardware.
6. Define and implement the approved Knob 3 contextual precision mapping.
7. Audit all role-specific fader mappings, including disengage/re-engage behavior.
8. Test telemetry parsing, freshness, reconnection, and display restoration.
9. Run full .NET build, test suite, Windows packaging, clean-install, upgrade, and uninstall smoke tests.
10. Perform independent release review.

## Evidence and limitations

- Source files were inspected through the GitHub connector on `design/profile-visual-system`.
- No physical Creator Kit, Star Citizen session, or local Windows installation was available for this audit.
- No claim of physical hardware verification is made.
- No merge or installation was performed.
- Artwork completion remains **0/165 verified new production assets** until actual new image files are present, mapped, packaged, and validated.
