# Master Control 2.0 — Migration File Manifest

Compared baseline: `tcortani/tcortani.@1c8a28730b21f0834d7526cdd0c4269f2c8b3773` (`draft-2/integration-hardening`)  
Reference product branch: `v2/unified-product-foundation` at `311f958f7a007f342206aa6212bbedc6d2d35d5f`  
Comparison: 148 commits ahead; 62 changed paths; 0 commits behind.  
Purpose: migration inventory only. This is not an instruction to copy the branch wholesale.

## Migration rules

- Copy only after reviewing the file's diff and its dependencies.
- Product JSON, artwork, and documentation can be migrated as reviewed assets, subject to content/hash and licensing checks.
- Modified application files require selective porting; do not overwrite the baseline file wholesale.
- Tests should be migrated with the feature they protect and revised when they encode superseded requirements.
- CI and installer changes are migrated last, after the product payload and runtime paths are stable.
- The 148-commit delta is not a single feature patch. The exact 62-path file list below is the review boundary; do not blindly cherry-pick all commits.

## Product profiles, assets, and install/validation scripts (19 files)

| Path | Change | + | − |
|---|---:|---:|---:|
| `product/master-control/INSTALL-PROFILES.ps1` | added | 211 | 0 |
| `product/master-control/PATCH-CLEAN-INSTALLER.ps1` | added | 102 | 0 |
| `product/master-control/Profiles/README.md` | added | 33 | 0 |
| `product/master-control/Profiles/cargo-logistics.json` | added | 707 | 0 |
| `product/master-control/Profiles/ground-combat.json` | added | 716 | 0 |
| `product/master-control/Profiles/ground-rover.json` | added | 716 | 0 |
| `product/master-control/Profiles/industrial-mining.json` | added | 707 | 0 |
| `product/master-control/Profiles/medical-ground.json` | added | 704 | 0 |
| `product/master-control/Profiles/personal-controls.json` | added | 709 | 0 |
| `product/master-control/Profiles/power-suit.json` | added | 707 | 0 |
| `product/master-control/Profiles/racing-vehicle.json` | added | 710 | 0 |
| `product/master-control/Profiles/speeder-bike.json` | added | 710 | 0 |
| `product/master-control/Profiles/star-citizen-cockpit.json` | added | 701 | 0 |
| `product/master-control/Profiles/windows-controls.json` | added | 701 | 0 |
| `product/master-control/TEST-INSTALL-PROFILES.ps1` | added | 102 | 0 |
| `product/master-control/TEST-INSTALLER-SMOKE.ps1` | added | 70 | 0 |
| `product/master-control/TEST-PROFILES.ps1` | added | 435 | 0 |
| `product/master-control/assets/StarCitizen/Master-Control-Artwork-Source.zip` | added | 0 | 0 |
| `product/master-control/settings.default.json` | added | 7 | 0 |

## Product documentation (13 files)

| Path | Change | + | − |
|---|---:|---:|---:|
| `product/master-control/BUILD-AND-TEST.md` | added | 28 | 0 |
| `product/master-control/CUSTOMIZING-PROFILES.md` | added | 77 | 0 |
| `product/master-control/QUICKSTART.md` | added | 104 | 0 |
| `product/master-control/README.md` | added | 56 | 0 |
| `product/master-control/StarCitizen/PROFILE-LAYOUT.md` | added | 94 | 0 |
| `product/master-control/StarCitizen/README.md` | added | 27 | 0 |
| `product/master-control/StarCitizen/Star-Citizen-Cockpit.mhdeck` | added | 0 | 0 |
| `product/master-control/StarCitizen/VEHICLE-PROFILE-LAYOUT.md` | added | 203 | 0 |
| `product/master-control/docs/MASTER-CONTROL-2.0-ARCHITECTURE.md` | added | 159 | 0 |
| `product/master-control/docs/MASTER-CONTROL-2.0-CURRENT-STATE.md` | added | 130 | 0 |
| `product/master-control/docs/PROFILE-COORDINATOR-DESIGN.md` | added | 100 | 0 |
| `product/master-control/docs/PROFILE-TRANSITION-TRUTH-TABLE.md` | added | 87 | 0 |
| `product/master-control/docs/SERVICE-OWNERSHIP-MAP.md` | added | 76 | 0 |

## Runtime and application integration (20 files)

| Path | Change | + | − |
|---|---:|---:|---:|
| `src/MasterHub.Avalonia/AppServices.cs` | modified | 1 | 0 |
| `src/MasterHub.Avalonia/ViewModels/Canvas/CanvasViewModel.ControlInput.cs` | modified | 84 | 12 |
| `src/MasterHub.Avalonia/ViewModels/Canvas/CanvasViewModel.HardwareEvents.cs` | modified | 4 | 4 |
| `src/MasterHub.Avalonia/ViewModels/Canvas/CanvasViewModel.Initialization.cs` | modified | 5 | 1 |
| `src/MasterHub.Avalonia/ViewModels/Canvas/CanvasViewModel.KeyActions.cs` | modified | 26 | 2 |
| `src/MasterHub.Avalonia/ViewModels/Canvas/CanvasViewModel.Profile.cs` | modified | 3 | 0 |
| `src/MasterHub.Avalonia/ViewModels/Canvas/CanvasViewModel.StarCitizen.cs` | modified | 336 | 33 |
| `src/MasterHub.Avalonia/ViewModels/Canvas/CanvasViewModel.cs` | modified | 1 | 0 |
| `src/MasterHub.Avalonia/ViewModels/Pages/ProfilesPageViewModel.Smart.cs` | modified | 1 | 0 |
| `src/MasterHub.Avalonia/ViewModels/Pages/ProfilesPageViewModel.cs` | modified | 6 | 1 |
| `src/MasterHub.Avalonia/ViewModels/SliderItemViewModel.cs` | modified | 19 | 0 |
| `src/MasterHub.Avalonia/Views/Canvas/SlidersModuleView.axaml` | modified | 3 | 2 |
| `src/MasterHub.Core/Profiles/AppSettingsModel.cs` | modified | 4 | 0 |
| `src/MasterHub.Core/Profiles/ProfileModel.cs` | modified | 2 | 0 |
| `src/MasterHub.Core/Profiles/StarCitizenProfileCoordinator.cs` | added | 145 | 0 |
| `src/MasterHub.Core/Profiles/StarCitizenRoleSelectionCoordinator.cs` | added | 259 | 0 |
| `src/MasterHub.Core/Profiles/StarCitizenRoleSelectionSetting.cs` | added | 8 | 0 |
| `src/MasterHub.Core/Rendering/ButtonImageRenderer.CommandBridge.cs` | modified | 108 | 3 |
| `src/MasterHub.Core/StarCitizen/StarCitizenFaderPickupState.cs` | added | 72 | 0 |
| `src/MasterHub.Core/StarCitizen/StarCitizenKeyIconResolver.cs` | modified | 22 | 4 |

## Automated tests (6 files)

| Path | Change | + | − |
|---|---:|---:|---:|
| `tests/MasterHub.Core.Tests/ProfileServiceTests.cs` | modified | 26 | 0 |
| `tests/MasterHub.Core.Tests/StarCitizenFaderPickupStateTests.cs` | added | 92 | 0 |
| `tests/MasterHub.Core.Tests/StarCitizenKeyIconResolverTests.cs` | modified | 20 | 2 |
| `tests/MasterHub.Core.Tests/StarCitizenProfileCoordinatorTests.cs` | added | 85 | 0 |
| `tests/MasterHub.Core.Tests/StarCitizenRoleSelectionCoordinatorTests.cs` | added | 176 | 0 |
| `tests/MasterHub.Core.Tests/StarCitizenVehicleProfileResolverTests.cs` | added | 106 | 0 |

## CI, installer, and release pipeline (4 files)

| Path | Change | + | − |
|---|---:|---:|---:|
| `.github/workflows/ci.yml` | modified | 30 | 4 |
| `.github/workflows/master-control-build.yml` | added | 109 | 0 |
| `.github/workflows/release.yml` | modified | 66 | 17 |
| `installer/MasterHub.iss` | modified | 31 | 12 |

## Review gates by category

| Category | Required review before migration |
|---|---|
| Product profiles/assets | Validate all 11 JSON schemas, key assignments, icon references, palette/contrast, source archive contents, manifest hashes, and installed asset paths. |
| Runtime integration | Review each changed method against the approved dial/knob/slider hierarchy, state ownership, telemetry freshness, safe command routing, and current Creator Kit protocol. |
| Automated tests | Retain regression tests; add tests for contextual fader execution, Knob 3, selector cancellation, profile/role compatibility, and device disconnect/reconnect. |
| CI/installer | Fix the observed `System.Drawing.Primitives` Add-Type reference failure, then rerun clean install, upgrade preservation, rollback, uninstall retention, portable packaging, and artifact verification. |
| Documentation | Reconcile conflicting/stale statements; make this audit and the approved acceptance contract authoritative. |

## Explicitly not approved for blind migration

- Candidate slider labels are not executable bindings.
- The pilot `WEAPONS TOGGLE` candidate is a discrete action and must not be assigned to a slider.
- Existing ship limiter hotkeys require validation against the user's installed game keybind configuration.
- Vehicle slider targets remain unassigned until validated.
- Knob 3 remains unassigned until a role-specific continuous function and safe click behavior are proven.
- CI success does not establish physical Creator Kit or live-game acceptance.

