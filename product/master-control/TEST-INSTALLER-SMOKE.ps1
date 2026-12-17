$ErrorActionPreference = "Stop"
$installer = Join-Path $PSScriptRoot "../../installer-out/Master-Control-Setup-2.0.0-dev.exe"
if (-not (Test-Path $installer)) { throw "Compiled installer not found: $installer" }

$dataRoot = Join-Path $env:APPDATA "MasterHub"
$originalData = Join-Path $env:RUNNER_TEMP "MasterHub-original-user-data"
$installDir = Join-Path $env:RUNNER_TEMP "Master-Control-Installer-Smoke"
$backupPattern = "MasterHub-backup-before-clean-install-*"
$profileDir = Join-Path $dataRoot "profiles"
$hadOriginalData = Test-Path $dataRoot
$existingArchives = @(Get-ChildItem -Path $env:APPDATA -Directory -Filter $backupPattern -ErrorAction SilentlyContinue | Select-Object -ExpandProperty FullName)

try {
    if ($hadOriginalData) { Move-Item -LiteralPath $dataRoot -Destination $originalData }
    New-Item -ItemType Directory -Path $profileDir -Force | Out-Null
    [IO.File]::WriteAllText((Join-Path $profileDir "windows-controls.json"), "stale-profile-sentinel")
    [IO.File]::WriteAllText((Join-Path $dataRoot "settings.json"), '{"ActiveProfileId":"stale-profile","AppSettings":{"AutoSwitchProfiles":false}}')

    $firstInstall = Start-Process -FilePath $installer -ArgumentList @("/VERYSILENT", "/SUPPRESSMSGBOXES", "/NORESTART", "/SP-", "/DIR=$installDir") -Wait -PassThru
    if ($firstInstall.ExitCode -ne 0) { throw "First install failed with exit code $($firstInstall.ExitCode)." }

    $newArchives = @(Get-ChildItem -Path $env:APPDATA -Directory -Filter $backupPattern | Where-Object { $_.FullName -notin $existingArchives })
    if ($newArchives.Count -ne 1) { throw "First install did not create exactly one new archive of the previous data directory." }
    if ([IO.File]::ReadAllText((Join-Path $newArchives[0].FullName "profiles/windows-controls.json")) -ne "stale-profile-sentinel") {
        throw "First-install archive did not preserve the old profile."
    }

    foreach ($name in @("windows-controls.json", "star-citizen-cockpit.json", "personal-controls.json", "ground-rover.json", "speeder-bike.json", "racing-vehicle.json", "industrial-mining.json", "cargo-logistics.json", "ground-combat.json", "medical-ground.json", "power-suit.json")) {
        if (-not (Test-Path (Join-Path $profileDir $name))) { throw "Clean install did not seed $name." }
    }
    $settings = Get-Content (Join-Path $dataRoot "settings.json") -Raw | ConvertFrom-Json
    if ($settings.ActiveProfileId -ne "windows-controls") { throw "Clean install did not seed Windows Controls as active." }
    if ($settings.AppSettings.AutoSwitchProfiles -ne $true) { throw "Clean install did not enable automatic profile switching." }
    if ($settings.AppSettings.HomeProfileId -ne "star-citizen-cockpit") { throw "Installer did not seed Ship Controls as Home/default." }
    if ($settings.AppSettings.DesktopFallbackProfileId -ne "windows-controls") { throw "Installer did not seed Windows Controls as desktop fallback." }
    $artworkCount = @(Get-ChildItem (Join-Path $dataRoot "assets/StarCitizen") -Filter "*.png" -File -Recurse).Count
    if ($artworkCount -ne 30) { throw "Installer installed $artworkCount artwork images; expected 30." }

    $customProfile = "customized-user-profile-sentinel"
    [IO.File]::WriteAllText((Join-Path $profileDir "windows-controls.json"), $customProfile)
    $settings | Add-Member -NotePropertyName UserMarker -NotePropertyValue "preserve-on-update" -Force
    $settings | ConvertTo-Json -Depth 10 | Set-Content (Join-Path $dataRoot "settings.json") -Encoding utf8

    $updateInstall = Start-Process -FilePath $installer -ArgumentList @("/VERYSILENT", "/SUPPRESSMSGBOXES", "/NORESTART", "/SP-", "/DIR=$installDir") -Wait -PassThru
    if ($updateInstall.ExitCode -ne 0) { throw "Update install failed with exit code $($updateInstall.ExitCode)." }
    if ([IO.File]::ReadAllText((Join-Path $profileDir "windows-controls.json")) -ne $customProfile) {
        throw "Update overwrote a customized user profile."
    }
    $updatedSettings = Get-Content (Join-Path $dataRoot "settings.json") -Raw | ConvertFrom-Json
    if ($updatedSettings.UserMarker -ne "preserve-on-update") { throw "Update overwrote user settings." }

    $installedApp = Join-Path $installDir "MasterHub.Avalonia.exe"
    if (-not (Test-Path $installedApp)) { throw "Master Control application executable was not installed." }
    $uninstaller = Join-Path $installDir "unins000.exe"
    if (-not (Test-Path $uninstaller)) { throw "Uninstaller was not installed." }
    $uninstall = Start-Process -FilePath $uninstaller -ArgumentList @("/VERYSILENT", "/SUPPRESSMSGBOXES", "/NORESTART") -Wait -PassThru
    if ($uninstall.ExitCode -ne 0) { throw "Uninstall failed with exit code $($uninstall.ExitCode)." }
    if (-not (Test-Path (Join-Path $dataRoot "settings.json"))) { throw "Uninstall removed user settings." }
    foreach ($name in @("windows-controls.json", "star-citizen-cockpit.json", "personal-controls.json", "ground-rover.json", "speeder-bike.json", "racing-vehicle.json", "industrial-mining.json", "cargo-logistics.json", "ground-combat.json", "medical-ground.json", "power-suit.json")) { if (-not (Test-Path (Join-Path $profileDir $name))) { throw "Uninstall removed user profile $name." } }
    $remainingArtwork = @(Get-ChildItem (Join-Path $dataRoot "assets/StarCitizen") -Filter "*.png" -File -Recurse).Count
    if ($remainingArtwork -ne 30) { throw "Uninstall removed user artwork or changed its contents; $remainingArtwork PNG files remain." }

    Write-Host "PASS: first install archives orphaned prior data and seeds clean Master Control defaults."
    Write-Host "PASS: update preserves customized profiles and settings."
    Write-Host "PASS: uninstall removes program files but preserves user data."
}
finally {
    if (Test-Path $dataRoot) { Remove-Item -LiteralPath $dataRoot -Recurse -Force }
    Get-ChildItem -Path $env:APPDATA -Directory -Filter $backupPattern -ErrorAction SilentlyContinue | Where-Object { $_.FullName -notin $existingArchives } | Remove-Item -Recurse -Force
    if (Test-Path $installDir) { Remove-Item -LiteralPath $installDir -Recurse -Force }
    if ($hadOriginalData -and (Test-Path $originalData)) { Move-Item -LiteralPath $originalData -Destination $dataRoot }
}
