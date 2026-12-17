# Building MasterControl for Windows

The GitHub Actions workflow **Windows build and installer** runs on every push to `main` and can also be started manually from the Actions tab.

It checks out the maintained hardware-engine fork, builds the .NET solution, runs the upstream test suite, validates both bundled profile JSON files and their encoder toggle, publishes self-contained Windows x64 desktop and CLI executables, and packages an Inno Setup installer that includes both Star Citizen profiles, plus a portable ZIP and optional profile-only bundle.

## Downloading a tested build

Open the [workflow page](https://github.com/tcortani/MasterHub/actions/workflows/windows-build.yml), choose the newest successful run, and download the `MasterControl-Windows-x64` artifact. Extract the downloaded ZIP before running `MasterControl-Setup-*.exe`. The artifact contains the installer, portable ZIP, and profile-only ZIP. Artifacts are retained for 90 days; use a successful run and avoid expired or failed runs.

The workflow currently publishes Actions artifacts rather than a separately versioned GitHub Release. This avoids presenting an untagged or unverified build as a stable release. A release asset should only be published after an explicit version/tag and release process are established.

## Local build

For a local build, use `BUILD-RELEASE-WINDOWS.ps1` from the repository root on Windows with the .NET 10 SDK and Inno Setup 6 installed. The simpler `BUILD-WINDOWS.cmd` performs a build-only check.

## What automated checks prove

CI confirms that the source compiles, automated tests pass, profile JSON validation succeeds, and the Windows packages are produced. It does **not** prove physical LCD rendering, module hot-plug, your personal in-game keybinds, the feel/response of the faders, or telemetry availability on a particular Star Citizen patch. Those require the actual Creator Kit and game on the target PC.

The application uses the maintained fork of the upstream project in `engine/`, with upstream MIT license and attribution retained. No firmware updates, factory resets, or calibration writes are part of this project.
