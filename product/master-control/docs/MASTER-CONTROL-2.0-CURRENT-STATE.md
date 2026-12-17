# Master Control 2.0 — Current-State Repository Inventory

Status: Initial source-level inventory  
Inspected: 2026-12-17  
Scope: default branches of `tcortani/MasterHub` and `tcortani/tcortani.`

## Executive finding

The repositories are not two equal halves of one application.

- `tcortani/MasterHub` is currently a thin product wrapper: 23 tracked tree entries on `main`, mostly profile JSON, release scripts, docs, artwork archive references, and a Git submodule named `engine`.
- `tcortani/tcortani.` contains the full .NET application and hardware engine: 679 tracked files, 535 C# files, 97 Avalonia `.axaml` files, five project files, and two test projects (112 C# test files in the tree scan).
- The engine repository already has the solution, desktop app, CLI, core library, installer, docs, and CI. The MasterHub wrapper builds/publishes projects from its submodule.

This makes the full-solution repository the lower-risk canonical base for consolidation. Moving the entire engine into the thin wrapper would add churn without a demonstrated benefit.

## Repository facts

| Repository/ref | Observed state |
|---|---|
| `tcortani/MasterHub:main` | 23 tracked tree entries; default branch SHA `1176410e1a9d9fb3521bc487c538a04e10388168` |
| `tcortani/MasterHub` Draft 2 PR #2 | Open draft; head `15e60cc2c316be58cef05da2f8cfa69863321b1a`; pins engine revision `1c8a28730b21f0834d7526cdd0c4269f2c8b3773` |
| `tcortani/tcortani.:master` | 679 tracked files; current master SHA `bb97d069520fad96122dc60c29016f9de613ef0a` |
| `tcortani/tcortani.` Draft 2 PR #2 | Open draft; head `1c8a28730b21f0834d7526cdd0c4269f2c8b3773` |

The Draft 2 engine branch is a candidate migration source because it contains the current integration-hardening work. It is not silently treated as merged or as production master.

## Existing solution

The engine repository contains:

- `MasterHub.slnx`
- `MasterHub.Avalonia` — desktop UI, views, view models, app composition.
- `MasterHub.Core` — hardware drivers, HID transport, device manager, profile services, actions, rendering, integrations, telemetry, security, and system control.
- `MasterHub.Cli` — local CLI/API companion.
- `MasterHub.Core.Tests`
- `MasterHub.Avalonia.Tests`
- `installer/MasterHub.iss`
- CI and release workflows.
- Existing architecture, hardware protocol, privacy, security, roadmap, and contributor documentation.

The existing solution is therefore already a single .NET solution, but its responsibilities are concentrated heavily in Core and the desktop composition root. 2.0 should improve ownership boundaries incrementally rather than create many empty projects on day one.

## Observed responsibility hotspots

### Composition root

`src/MasterHub.Avalonia/AppServices.cs` registers the device manager, profile service, Star Citizen telemetry service, Windows services, integrations, rendering, actions, and many other services. It is the natural starting point for mapping dependency ownership and startup/shutdown lifetimes.

### Core library

`src/MasterHub.Core` currently combines:
- Domain/profile models and profile policy.
- Profile persistence, migration, backup, and credential protection.
- USB HID transport and Creator Kit device lifecycle.
- Action execution and command dispatch.
- Rendering and image/icon pipelines.
- Third-party integrations.
- Windows-specific monitoring and system controls.
- Star Citizen telemetry transport and parsing.

These are logical boundaries for future interfaces and tests, not an instruction to split everything into separate assemblies immediately.

### Profile lifecycle

`ProfileService` currently owns profile/settings file paths, JSON serialization, backup service construction, migrations, profile discovery, active-profile selection, and default-profile fallback. Its constructor also performs initialization. This is a high-value seam for a focused extraction of persistence from profile activation policy.

The actual accepted Master Control startup/Home/default profile policy must be reconciled before changing this code. The current source and earlier discussion contain conflicting assumptions; do not infer the answer from a test name or installer default.

### Device lifecycle and UI bridge

`MasterHubDeviceService` wraps `IMasterHubManager` and marshals device events onto Avalonia's dispatcher. This is a useful existing adapter boundary. The 2.0 work should verify whether lifecycle ownership is in the Core manager or desktop host and ensure handles/workers are disposed only after they stop.

### Star Citizen telemetry

`StarCitizenTelemetryService` lives in Core and currently exposes a typed snapshot and a read-only loopback gRPC stream. The Draft 2 engine branch adds the stronger parser/partial-section accumulator and freshness protections described in the 2.0 architecture proposal. Keep telemetry isolated from UI and command execution.

## Risks to validate before refactoring

1. **Repository baseline drift:** the wrapper main branch and engine master are not equivalent to the two Draft 2 PR heads. Record exact commits and submodule pointers before copying or merging any source.
2. **Profile policy ambiguity:** default profile, startup restoration, smart-profile fallback, manual activation, and game-exit behavior need one approved truth table.
3. **Core concentration:** `MasterHub.Core` currently has a broad dependency surface. Splitting it too aggressively could create churn and circular references.
4. **Desktop composition breadth:** AppServices currently knows about many subsystems. Extract orchestration only after mapping existing lifetimes and disposal behavior.
5. **Performance claims:** existing architecture documentation includes numeric memory/latency claims. Treat these as unverified until reproduced with a defined build, workload, and measurement method.
6. **Build configuration:** the current desktop project sets GC/PGO overrides. Benchmark the current baseline and default runtime settings before deciding whether those overrides help or hurt.
7. **Product scope:** the engine repository contains broader MasterHub functionality than the focused Master Control product. Consolidation must preserve the product's intended scope and must not accidentally expose or ship unrelated functionality.

## Recommended canonical migration source

Use `tcortani/tcortani.` as the candidate canonical repository because it already contains the complete application and hardware engine. Migrate the product-specific files from `tcortani/MasterHub` into it:

- Approved profile JSON and validation.
- Star Citizen artwork and asset mapping.
- Product-specific process/profile transition policy.
- Installer customization and first-install/update/uninstall safeguards.
- Release packaging and CI smoke tests.
- Product-facing documentation and quick start.

Preserve the standalone engine repository history, license, NOTICE, and upstream attribution. Preserve the wrapper repository and Draft 2 PRs until the unified product passes its migration gates.

## Next inventory tasks

- Compare the Draft 2 engine PR head against engine master and identify which changes are essential to the 2.0 baseline.
- Enumerate all profile startup/activation call sites and write the state-transition truth table.
- Trace DI lifetimes and disposal for device, telemetry, profile, and integration services.
- Identify which product-specific scripts/assets/workflows are absent from the canonical engine repository.
- Capture clean Windows build/test output and reproducible performance baselines before changing runtime code.
