param(
    [Parameter(Mandatory = $true)]
    [string]$BundlePath
)

$ErrorActionPreference = "Stop"
$installerScript = Join-Path $BundlePath "INSTALL-PROFILES.ps1"
if (-not (Test-Path $installerScript)) { throw "Profile installer not found in bundle: $installerScript" }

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

    & $installerScript

    if ([IO.File]::ReadAllText((Join-Path $profiles "windows-controls.json")) -ne $sentinelProfile) {
        throw "Profile update overwrote a user's existing profile."
    }
    if ([IO.File]::ReadAllText((Join-Path $dataRoot "settings.json")) -ne $sentinelSettings) {
        throw "Profile update changed existing settings."
    }
    foreach ($name in @("star-citizen-cockpit.json", "personal-controls.json", "ground-rover.json", "speeder-bike.json", "racing-vehicle.json", "industrial-mining.json", "cargo-logistics.json", "ground-combat.json", "medical-ground.json", "power-suit.json")) {
        if (-not (Test-Path (Join-Path $profiles $name))) { throw "Profile update did not add missing profile: $name" }
    }

    & $installerScript -CleanInstall

    $backups = @(Get-ChildItem -Path $testRoot -Directory -Filter "MasterHub-backup-before-clean-install-*")
    if ($backups.Count -ne 1) { throw "Clean install did not create exactly one data backup." }
    if ([IO.File]::ReadAllText((Join-Path $backups[0].FullName "profiles/windows-controls.json")) -ne $sentinelProfile) {
        throw "Clean install backup did not preserve the original customized profile."
    }

    $settings = Get-Content (Join-Path $dataRoot "settings.json") -Raw | ConvertFrom-Json
    if ($settings.ActiveProfileId -ne "windows-controls") { throw "Clean install did not set Windows Controls as active." }
    if ($settings.AppSettings.AutoSwitchProfiles -ne $true) { throw "Clean install did not enable automatic profile switching." }

    $assets = @(Get-ChildItem -Path (Join-Path $dataRoot "assets/StarCitizen") -Filter "*.png" -File -Recurse)
    if ($assets.Count -ne 30) { throw "Clean install copied $($assets.Count) artwork files; expected 30." }
    $manifestPath = Join-Path $dataRoot "assets/StarCitizen/SHA256SUMS.txt"
    if (-not (Test-Path $manifestPath)) { throw "Installed artwork checksum manifest is missing." }
    $manifestLines = @(Get-Content -LiteralPath $manifestPath)
    if ($manifestLines.Count -ne 30) { throw "Installed artwork checksum manifest must contain 30 entries." }
    foreach ($line in $manifestLines) {
        if ($line -notmatch '^(?<hash>[0-9a-fA-F]{64})\s+(?<path>.+)
    function Assert-NeonArtwork([string]$folder, [string]$pattern, [string]$profile) {
        $images = @(Get-ChildItem -Path (Join-Path $dataRoot "assets/StarCitizen/$folder") -Filter "*.png" -File)
        if ($images.Count -ne 15) { throw "$profile must have 15 artwork images." }
        foreach ($image in $images) {
            $bitmap = [System.Drawing.Bitmap]::new($image.FullName)
            try {
                $background = $bitmap.GetPixel(0, 0)
                if ($background.R -ne 5 -or $background.G -ne 6 -or $background.B -ne 9) {
                    throw "$profile artwork $($image.Name) does not preserve the near-black background."
                }
                $matches = 0
                for ($y = 0; $y -lt $bitmap.Height; $y += 4) {
                    for ($x = 0; $x -lt $bitmap.Width; $x += 4) {
                        $pixel = $bitmap.GetPixel($x, $y)
                        if ($profile -eq "Ship Controls") {
                            if ($pixel.B -gt 100 -and $pixel.G -gt 45 -and $pixel.R -lt 10) { $matches++ }
                        } else {
                            if ($pixel.R -gt 100 -and $pixel.G -gt 55 -and $pixel.B -lt 10) { $matches++ }
                        }
                    }
                }
                if ($matches -lt 10) { throw "$profile artwork $($image.Name) is missing its neon profile color." }
            } finally {
                $bitmap.Dispose()
            }
        }
    }
    Assert-NeonArtwork "Ship_Controls" "blue" "Ship Controls"
    Assert-NeonArtwork "Personal_Controls" "amber" "Personal Controls"

    Write-Host "PASS: updates preserve settings and existing profile customizations."
    Write-Host "PASS: clean install archives previous data and creates the Windows Controls baseline."
}
finally {
    $env:APPDATA = $originalAppData
    if (Test-Path $testRoot) { Remove-Item -LiteralPath $testRoot -Recurse -Force }
}
) { throw "Invalid installed artwork checksum entry: $line" }
        $imagePath = Join-Path (Join-Path $dataRoot "assets/StarCitizen") $Matches.path.Replace('/', [IO.Path]::DirectorySeparatorChar)
        if (-not (Test-Path $imagePath)) { throw "Checksum manifest references missing artwork: $($Matches.path)." }
        $actualHash = (Get-FileHash -LiteralPath $imagePath -Algorithm SHA256).Hash.ToLowerInvariant()
        if ($actualHash -ne $Matches.hash.ToLowerInvariant()) { throw "Installed artwork checksum mismatch: $($Matches.path)." }
    }

    Add-Type -AssemblyName System.Drawing
    function Assert-NeonArtwork([string]$folder, [string]$pattern, [string]$profile) {
        $images = @(Get-ChildItem -Path (Join-Path $dataRoot "assets/StarCitizen/$folder") -Filter "*.png" -File)
        if ($images.Count -ne 15) { throw "$profile must have 15 artwork images." }
        foreach ($image in $images) {
            $bitmap = [System.Drawing.Bitmap]::new($image.FullName)
            try {
                $background = $bitmap.GetPixel(0, 0)
                if ($background.R -ne 5 -or $background.G -ne 6 -or $background.B -ne 9) {
                    throw "$profile artwork $($image.Name) does not preserve the near-black background."
                }
                $matches = 0
                for ($y = 0; $y -lt $bitmap.Height; $y += 4) {
                    for ($x = 0; $x -lt $bitmap.Width; $x += 4) {
                        $pixel = $bitmap.GetPixel($x, $y)
                        if ($profile -eq "Ship Controls") {
                            if ($pixel.B -gt 100 -and $pixel.G -gt 45 -and $pixel.R -lt 10) { $matches++ }
                        } else {
                            if ($pixel.R -gt 100 -and $pixel.G -gt 55 -and $pixel.B -lt 10) { $matches++ }
                        }
                    }
                }
                if ($matches -lt 10) { throw "$profile artwork $($image.Name) is missing its neon profile color." }
            } finally {
                $bitmap.Dispose()
            }
        }
    }
    Assert-NeonArtwork "Ship_Controls" "blue" "Ship Controls"
    Assert-NeonArtwork "Personal_Controls" "amber" "Personal Controls"

    Write-Host "PASS: updates preserve settings and existing profile customizations."
    Write-Host "PASS: clean install archives previous data and creates the Windows Controls baseline."
}
finally {
    $env:APPDATA = $originalAppData
    if (Test-Path $testRoot) { Remove-Item -LiteralPath $testRoot -Recurse -Force }
}
