# Master Control — Second-Pass Remediation Audit

**Branch:** `design/profile-visual-system`  
**Pull request:** #6 (draft, open, unmerged)  
**Audit status:** In progress  
**Release status:** BLOCKED — production artwork files are not present.

## Source of truth and verified scope

- 11 current profile definitions; 15 physical keys each; 5 physical faders; 3 knobs; one main dial.
- 165 fresh artwork assets required; legacy artwork reuse approval remains zero.
- Profile actions, action parameters, labels, and key positions were retained. The artwork work changed only image references.
- Six power levels means values 0–5 with five transitions on each of the five physical faders.

## Second-pass corrections committed

| Area | Files changed | Result |
|---|---|---|
| Profile artwork mapping | `product/master-control/Profiles/*.json` (all 11) | All 165 key positions now point to their manifest-defined `masterhub-asset:` tokens. Existing key actions and parameters were not edited. |
| Build staging | `.github/workflows/master-control-build.yml` | Removed extraction/staging of the original 30-image ZIP. Stages profile asset directories, rejects wrong asset count and ZIP archives, and generates 11 profile contact sheets from actual assets. |
| Installer | `product/master-control/INSTALL-PROFILES.ps1` | Removed the old ZIP/checksum/recolor path. Validates all 165 manifest references, 11 profile definitions, file presence, PNG format, 72×72 dimensions, no extra PNGs, and no ZIP archives. Copies authored artwork without recoloring. |
| Clean-install/update tests | `product/master-control/TEST-INSTALL-PROFILES.ps1` | Replaced 30-image/recolor assertions with 165-asset checks and added migration/custom-image/settings preservation coverage. |
| Installer smoke test | `product/master-control/TEST-INSTALLER-SMOKE.ps1` | Requires 165 assets and verifies all remain after uninstall alongside user profiles/settings. |
| Contact sheets | `product/master-control/MAKE-ARTWORK-CONTACT-SHEET.py` | Now reads the manifest and creates 11 profile previews from the 165 individual files. Contact sheets are not used as production assets. |
| Upgrade migration | `product/master-control/MIGRATE-PROFILE-ARTWORK.ps1` | Migrates only image paths that exactly match the old shipped default recorded in the manifest; creates rollback copies; preserves custom image paths, labels, actions, settings, and other profile properties. |
| Installer integration | `installer/MasterHub.iss` | Packages the migration script/manifest and runs migration after installation; existing user profiles are backed up before setup. |
| Legacy archive | `product/master-control/assets/StarCitizen/Master-Control-Artwork-Source.zip` | Deleted from the development branch; it is not staged or shipped. |
| Artwork gate | `product/master-control/VALIDATE-ARTWORK.py` | Hardened against path traversal, extra PNGs, missing files, duplicate mappings, and legacy ZIPs. |
| Fader | `StarCitizenFaderPickupState.cs` and its unit tests | Six-level (0–5) detents with five transitions, OFF/pickup/hysteresis behavior; updated unit tests. |

## Artwork state — independently checked

- Manifest mappings: **165/165**.
- Profile mappings: **15/15 for each of the 11 profiles**.
- Actual production PNG files in the repository asset tree: **0/165**.
- Therefore the artwork validator, installer, and release staging are intentionally fail-closed and cannot pass yet.
- The former 30-image ZIP was removed. It is not being counted as artwork.
- No generated contact sheet or placeholder is counted as a production key asset.

## Control and telemetry status

| Requirement | Status | Evidence / limitation |
|---|---|---|
| Main dial preview/confirm | IMPLEMENTED | Source has preview/confirm coordinator behavior; requires event-sequence tests and physical device validation. |
| Knob 1 job selection | IMPLEMENTED | Source has preview/confirm behavior; physical device validation remains. |
| Knob 2 crew-station selection | IMPLEMENTED | Source has preview/confirm behavior; station cannot be inferred from telemetry and remains a user selection. |
| Knob 3 contextual precision role | NOT STARTED | No approved exact parameter mapping was found; do not invent one. |
| Five physical faders / six levels | IMPLEMENTED | Six-level state machine and tests changed; CI test run and hardware/game validation pending. |
| Vehicle/role-specific fader bindings | BLOCKED | Unverified game bindings remain unassigned and must display BIND REQUIRED. |
| Telemetry freshness/partial updates | IMPLEMENTED | Accumulator tracks separate sections and expiry; automated and live reconnection/focus testing still required. |
| Full application visual consistency | NOT STARTED | A source-level screen-by-screen visual audit remains. |

## CI and release evidence

- Latest observed PR workflow run: **#296**, run ID `50318317688`, in progress at last inspection.
- Build, tests, artwork gate, installation tests, packaging, and installer smoke test have not yet produced final results for this latest commit.
- Do not interpret an in-progress run as a pass.
- No physical MasterHUB device or live Star Citizen session was available for this repository audit.
- No release package is being claimed as install-ready.

## Remaining blockers / next work

1. Produce the 165 individually designed 72×72 PNG assets in the exact manifest paths. This is the release-critical blocker.
2. Run the 165-asset validator against real generated artwork; fix any invalid mappings or images.
3. Complete Knob 3's contextual precision assignment only after the exact approved function and binding are established.
4. Verify role-specific fader bindings in Star Citizen; retain BIND REQUIRED for anything not verified.
5. Complete automated tests for dial/knob event sequences, telemetry expiry/reconnect/focus transitions, and package parity.
6. Inspect and correct any CI failures from run #296 and subsequent runs.
7. Perform screen-by-screen visual review and physical controller/game testing.
8. Complete independent release audit and publish only after every release gate passes.

## Safeguards

- PR #6 remains draft and unmerged.
- No physical key actions or assignments were intentionally changed.
- No user computer was modified.
- Legacy material is retained only in manifest provenance/history where applicable; the obsolete source ZIP was removed.
- No hardware test, artwork completion, or release readiness is claimed without evidence.
