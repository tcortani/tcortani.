# Building and testing Master Control

The **Master Control Windows build** workflow runs on pushes to and pull requests targeting `master-control-2.0/clean-foundation`. It can also be run manually.

The workflow:
1. Downloads the exact commit into a Windows-safe source directory (the canonical repository name ends in a period).
2. Builds the full .NET solution in Release.
3. Runs the existing automated test suites.
4. Validates all eleven profile JSON files, key layouts, icons, palettes, selector hierarchy, approved dynamic-icon states, and prohibited telemetry display.
5. Tests profile installation and clean-install preservation in isolated test data.
6. Publishes self-contained Windows x64 application binaries.
7. Stages all eleven profiles and verifies the 30-image artwork archive.
8. Compiles the Inno Setup installer.
9. Smoke-tests clean installation, in-place update, and uninstall behavior.
10. Uploads the installer and portable package as the `Master-Control-Windows-x64` artifact, retained for 90 days.

Open the [Master Control Windows build workflow](https://github.com/tcortani/tcortani./actions/workflows/master-control-build.yml), choose the newest successful run, and download the `Master-Control-Windows-x64` artifact.

## Local build

On Windows with the .NET 10 SDK:

```powershell
dotnet build MasterHub.slnx --nologo -c Release
./.github/scripts/run-tests.ps1
./product/master-control/TEST-PROFILES.ps1
./product/master-control/TEST-INSTALL-PROFILES.ps1 -BundlePath ./product/master-control
```

The product workflow additionally publishes and packages the application and runs the installer smoke test.

## What CI does not prove

A passing workflow validates source compilation, automated tests, profile data, installer behavior, and package contents. It does not prove physical Creator Kit input/output, live telemetry on the user's installed Star Citizen patch, the user's personal keybinds, or the feel/response of physical sliders and knobs. Those require acceptance testing on the target PC. A successful build is not a substitute for hardware acceptance.
