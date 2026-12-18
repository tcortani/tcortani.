param([Parameter(Mandatory = $true)][string]$BundlePath)

$ErrorActionPreference = "Stop"
$installerScript = Join-Path $BundlePath "INSTALL-PROFILES.ps1"
if (-not (Test-Path $installerScript)) { throw "Profile installer not found: $installerScript" }

$originalAppData = $env:APPDATA
$testRoot = Join-Path $env:TEMP ("Master-Control-Profile-Test-" + [guid]::NewGuid().ToString("N"))
try {
    $env:APPDATA = $testRoot
    $dataRoot = Join-Path $testRoot "MasterHub"
    $profiles = Join-Path $dataRoot "profiles"
    New-Item -ItemType Directory -Path $profiles -Force | Out-Null

    $sentinelProfile = "customized-user-profile-content"
    [IO.File]::WriteAllText((Join-Path $profiles "windows-controls.json"), $sentinelProfile)
    $sentinelSettings = '{"ActiveProfileId":"user-custom-profile","AppSettings":{"AutoSwitchProfiles":false},"UserSetting":"preserve-me"}'
    [IO.File]::WriteAllText((Join-Path $dataRoot "settings.json"), $sentinelSettings)

    # First prove normal update preserves existing user configuration and adds missing defaults.
    & $installerScript
    if ([IO.File]::ReadAllText((Join-Path $profiles "windows-controls.json")) -ne $sentinelProfile) {
        throw "Profile update overwrote a user's existing profile."
    }
    if ([IO.File]::ReadAllText((Join-Path $dataRoot "settings.json")) -ne $sentinelSettings) {
        throw "Profile update changed existing settings."
    }
    $requiredProfiles = @("windows-controls.json", "star-citizen-cockpit.json", "personal-controls.json", "cargo-logistics.json", "ground-combat.json", "ground-rover.json", "industrial-mining.json", "medical-ground.json", "power-suit.json", "racing-vehicle.json", "speeder-bike.json")
    foreach ($name in $requiredProfiles) {
        if (-not (Test-Path (Join-Path $profiles $name))) { throw "Profile update did not add missing profile: $name" }
    }

    # Clean install archives all previous user data and initializes the desktop profile.
    & $installerScript -CleanInstall
    $backups = @(Get-ChildItem -Path $testRoot -Directory -Filter "MasterHub-backup-before-clean-install-*")
    if ($backups.Count -ne 1) { throw "Clean install did not create exactly one data backup." }
    if ([IO.File]::ReadAllText((Join-Path $backups[0].FullName "profiles/windows-controls.json")) -ne $sentinelProfile) {
        throw "Clean install backup did not preserve the original customized profile."
    }

    $settings = Get-Content (Join-Path $dataRoot "settings.json") -Raw | ConvertFrom-Json
    if ($settings.ActiveProfileId -ne "windows-controls") { throw "Clean install did not set Windows Controls as active." }
    if ($settings.AppSettings.AutoSwitchProfiles -ne $true) { throw "Clean install did not enable automatic profile switching." }

    $manifest = Get-Content (Join-Path $BundlePath "Artwork/ARTWORK-MANIFEST.json") -Raw | ConvertFrom-Json
    $installedRoot = Join-Path $dataRoot "assets"
    $installed = 0
    foreach ($profile in $manifest.profiles) {
        foreach ($key in $profile.keys) {
            $relative = ([string]$key.proposedAsset).Substring("masterhub-asset:".Length).Replace('/', [IO.Path]::DirectorySeparatorChar)
            $path = Join-Path $installedRoot $relative
            if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Installed artwork missing: $relative" }
            $bitmap = [System.Drawing.Bitmap]::new($path)
            try {
                if ($bitmap.Width -ne 72 -or $bitmap.Height -ne 72) { throw "Installed artwork is not 72x72: $relative" }
            } finally { $bitmap.Dispose() }
            $installed++
        }
    }
    if ($installed -ne 165) { throw "Installed $installed artwork references; expected 165." }
    Write-Host "PASS: update preserves user profiles/settings and adds all 11 profile defaults."
    Write-Host "PASS: clean install archives prior data and selects Windows Controls."
    Write-Host "PASS: all 165 manifest assets are present and 72x72 after installation."
}
finally {
    $env:APPDATA = $originalAppData
    if (Test-Path $testRoot) { Remove-Item -LiteralPath $testRoot -Recurse -Force }
}
