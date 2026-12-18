# Building Master Control for Windows

The GitHub Actions workflow **Master Control Windows build** runs on updates to the 2.0 integration branch, on pull requests targeting the Draft 2 integration branch, and by manual dispatch.

The workflow builds the full .NET solution, runs the automated test suite, exercises the profile update/clean-install script against isolated test data, verifies the 30-image artwork archive, generates a 15-key layout preview for each of the eleven profiles plus a theme gallery, publishes self-contained Windows x64 executables, and compiles the Inno Setup installer. It uploads the installer and portable package as `Master-Control-Windows-x64`, and the profile preview set as `Master-Control-Profile-Previews`; both are retained for 90 days.

## Downloading a tested build

Open the [Master Control Windows build workflow](https://github.com/tcortani/tcortani./actions/workflows/master-control-build.yml), choose the newest successful run, and download the `Master-Control-Windows-x64` artifact. Extract the artifact ZIP. Run `Master-Control-Setup-2.0.0-dev.exe` for an installed setup, or extract `Master-Control-Portable-2.0.0-dev.zip` for the portable version.

Use only an artifact from a successful run. A failed or in-progress run is not an installable release.

## Local build

On Windows with the .NET 10 SDK and Inno Setup 6 installed:

```powershell
dotnet build MasterHub.slnx --nologo -c Release
./.github/scripts/run-tests.ps1
```

The full publish/package sequence is maintained in `.github/workflows/master-control-build.yml` so local and CI packaging use the same staging rules.

## What automated checks prove

CI confirms that the source compiles, automated tests pass, profile update/clean-install behavior passes in an isolated test directory, all 30 artwork images are present in the source archive, and the Windows installer compiles. It does **not** prove physical LCD rendering, module hot-plug, the physical dial behavior, your personal in-game keybinds, fader response, or telemetry availability on a particular Star Citizen patch. Those require the actual Creator Kit and target PC.

The application uses the maintained fork of the upstream project in this repository. The upstream MIT license and attribution notice are retained. No firmware updates, factory resets, or calibration writes are part of this project.
