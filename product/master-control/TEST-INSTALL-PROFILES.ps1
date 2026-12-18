param([Parameter(Mandatory = $true)][string]$BundlePath)

$ErrorActionPreference = "Stop"
$installerScript = Join-Path $BundlePath "INSTALL-PROFILES.ps1"
$manifestPath = Join-Path $BundlePath "Artwork/ARTWORK-MANIFEST.json"
if (-not (Test-Path $installerScript)) { throw "Profile installer not found in bundle: $installerScript" }
if (-not (Test-Path $manifestPath)) { throw "Artwork manifest not found in bundle: $manifestPath" }

$originalAppData = $env:APPDATA
$testRoot = Join-Path $env:TEMP ("Master-Control-Profile-Test-" + [guid]::NewGuid().ToString("N"))
try {
    $env:APPDATA = $testRoot
    $dataRoot = Join-Path $testRoot "MasterHub"
    $profiles = Join-Path $dataRoot "profiles"
    New-Item -ItemType Directory -Path $profiles -Force | Out-Null

    $manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
    $windowsSpec = $manifest.profiles | Where-Object id -eq "windows-controls" | Select-Object -First 1
    $legacyProfile = Get-Content -LiteralPath (Join-Path $BundlePath "Profiles/windows-controls.json") -Raw | ConvertFrom-Json
    for ($i = 0; $i -lt 15; $i++) {
        $oldPath = [string]$windowsSpec.keys[$i].currentImage
        if (-not [string]::IsNullOrWhiteSpace($oldPath)) {
            $legacyProfile.Keys[$i].ImagePath = $oldPath
            $legacyProfile.Pages[0].Keys[$i].ImagePath = $oldPath
        }
    }
    $customImage = "C:\\UserMedia\\my-custom-key.png"
    $legacyProfile.Keys[1].ImagePath = $customImage
    $legacyProfile.Pages[0].Keys[1].ImagePath = $customImage
    $legacyProfile | Add-Member -NotePropertyName UserCustomization -NotePropertyValue "preserve-me" -Force
    [IO.File]::WriteAllText((Join-Path $profiles "windows-controls.json"), ($legacyProfile | ConvertTo-Json -Depth 100))
    $sentinelSettings = '{"ActiveProfileId":"user-custom-profile","AppSettings":{"AutoSwitchProfiles":false},"UserSetting":"preserve-me"}'
    [IO.File]::WriteAllText((Join-Path $dataRoot "settings.json"), $sentinelSettings)

    # Update must preserve user settings/custom images while migrating unchanged shipped artwork references.
    & $installerScript
    $updatedProfile = Get-Content (Join-Path $profiles "windows-controls.json") -Raw | ConvertFrom-Json
    if ($updatedProfile.Keys[0].ImagePath -ne $windowsSpec.keys[0].proposedAsset) {
        throw "Default legacy artwork reference was not migrated to the new asset token."
    }
    if ($updatedProfile.Keys[1].ImagePath -ne $customImage) {
        throw "Artwork migration overwrote a user's custom image path."
    }
    if ($updatedProfile.UserCustomization -ne "preserve-me") {
        throw "Artwork migration removed an unrelated user customization."
    }
    if ($updatedProfile.Keys[0].Action -ne $legacyProfile.Keys[0].Action -or
        $updatedProfile.Keys[0].ActionParameter -ne $legacyProfile.Keys[0].ActionParameter) {
        throw "Artwork migration changed a key action or assignment."
    }
    if ([IO.File]::ReadAllText((Join-Path $dataRoot "settings.json")) -ne $sentinelSettings) {
        throw "Profile update changed existing settings."
    }
    $migrationBackups = @(Get-ChildItem (Join-Path $profiles "backup-before-artwork-migration") -Filter "windows-controls.*.json" -File)
    if ($migrationBackups.Count -ne 1) { throw "Migration did not create exactly one profile rollback backup." }

    $requiredProfiles = @("windows-controls.json", "star-citizen-cockpit.json", "personal-controls.json", "cargo-logistics.json", "ground-combat.json", "ground-rover.json", "industrial-mining.json", "medical-ground.json", "power-suit.json", "racing-vehicle.json", "speeder-bike.json")
    foreach ($name in $requiredProfiles) {
        if (-not (Test-Path (Join-Path $profiles $name))) { throw "Profile update did not add missing profile: $name" }
    }

    # Clean install archives all previous user data and initializes the desktop profile.
    & $installerScript -CleanInstall
    $backups = @(Get-ChildItem -Path $testRoot -Directory -Filter "MasterHub-backup-before-clean-install-*")
    if ($backups.Count -ne 1) { throw "Clean install did not create exactly one data backup." }
    $archivedProfile = Get-Content (Join-Path $backups[0].FullName "profiles/windows-controls.json") -Raw | ConvertFrom-Json
    if ($archivedProfile.UserCustomization -ne "preserve-me") { throw "Clean-install archive did not preserve the user's customized profile." }

    $settings = Get-Content (Join-Path $dataRoot "settings.json") -Raw | ConvertFrom-Json
    if ($settings.ActiveProfileId -ne "windows-controls") { throw "Clean install did not set Windows Controls as active." }
    if ($settings.AppSettings.AutoSwitchProfiles -ne $true) { throw "Clean install did not enable automatic profile switching." }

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
    Write-Host "PASS: update migrates only unchanged legacy image references and preserves custom images/actions/settings."
    Write-Host "PASS: each migrated profile has a rollback backup."
    Write-Host "PASS: clean install archives prior data and selects Windows Controls."
    Write-Host "PASS: all 165 manifest assets are present and 72x72 after installation."
}
finally {
    $env:APPDATA = $originalAppData
    if (Test-Path $testRoot) { Remove-Item -LiteralPath $testRoot -Recurse -Force }
}
