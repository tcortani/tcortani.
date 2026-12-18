param([switch]$CleanInstall)

$ErrorActionPreference = "Stop"
$profileSource = Join-Path $PSScriptRoot "Profiles"
$assetSource = Join-Path $PSScriptRoot "assets"
$manifestPath = Join-Path $PSScriptRoot "Artwork/ARTWORK-MANIFEST.json"
$dataRoot = Join-Path $env:APPDATA "MasterHub"
$profileDestination = Join-Path $dataRoot "profiles"
$assetDestination = Join-Path $dataRoot "assets"

function Assert-NewArtworkBundle {
    if (-not (Test-Path $manifestPath)) { throw "Artwork manifest is missing: $manifestPath" }
    $manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
    if ($manifest.profiles.Count -ne 11) { throw "Artwork manifest must define exactly 11 profiles." }
    if ($manifest.summary.physicalKeyCount -ne 165 -or $manifest.summary.newArtworkRequired -ne 165) {
        throw "Artwork manifest must require exactly 165 new physical-key assets."
    }
    if ($manifest.summary.legacyArtworkReuseApproved -ne 0) { throw "Legacy artwork reuse is not permitted." }

    $seen = @{}
    $completed = 0
    foreach ($spec in $manifest.profiles) {
        $profilePath = Join-Path $profileSource ($spec.id + ".json")
        if (-not (Test-Path $profilePath)) { throw "Missing profile definition: $profilePath" }
        $profile = Get-Content -LiteralPath $profilePath -Raw | ConvertFrom-Json
        if ($profile.Id -ne $spec.id -or $profile.Keys.Count -ne 15) { throw "Invalid profile definition: $($spec.id)" }
        if ($spec.keys.Count -ne 15) { throw "Manifest profile $($spec.id) must define 15 keys." }

        for ($i = 0; $i -lt 15; $i++) {
            $keySpec = $spec.keys[$i]
            $key = $profile.Keys[$i]
            if ($keySpec.physicalKey -ne ($i + 1) -or $key.Index -ne $i) { throw "$($spec.id): physical key index mismatch at slot $($i + 1)." }
            if ($key.Action -ne $keySpec.action -or [string]$key.ActionParameter -ne [string]$keySpec.actionParameter) {
                throw "$($spec.id) key $($i + 1): action mapping differs from the manifest."
            }
            $token = [string]$keySpec.proposedAsset
            if (-not $token.StartsWith("masterhub-asset:StarCitizen/", [StringComparison]::Ordinal)) { throw "Invalid asset token: $token" }
            if ($key.ImagePath -ne $token) { throw "$($spec.id) key $($i + 1) is not mapped to its new asset token." }
            if ($seen.ContainsKey($token)) { throw "Duplicate artwork mapping: $token" }
            $seen[$token] = $true

            $relative = $token.Substring("masterhub-asset:".Length).Replace('/', [IO.Path]::DirectorySeparatorChar)
            $path = Join-Path $assetSource $relative
            if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Missing production artwork: $path" }
            $bitmap = [System.Drawing.Bitmap]::new($path)
            try {
                if ($bitmap.Width -ne 72 -or $bitmap.Height -ne 72) { throw "Artwork must be 72x72: $path" }
                if ($bitmap.RawFormat.Guid -ne [System.Drawing.Imaging.ImageFormat]::Png.Guid) { throw "Artwork must be PNG: $path" }
            } finally { $bitmap.Dispose() }
            $completed++
        }
    }
    if ($completed -ne 165 -or $seen.Count -ne 165) { throw "Validated $completed artwork assets; exactly 165 are required." }
    $allPngs = @(Get-ChildItem -Path $assetSource -Filter "*.png" -File -Recurse)
    if ($allPngs.Count -ne 165) { throw "Asset source contains $($allPngs.Count) PNG files; exactly 165 are required." }
    if (@(Get-ChildItem -Path $assetSource -Filter "*.zip" -File -Recurse).Count -gt 0) { throw "Legacy artwork archives are not allowed in the current asset bundle." }
    Write-Host "PASS: 11 profiles, 165 unique new 72x72 PNG assets; no legacy reuse or extra artwork."
}

if (-not (Test-Path $profileSource)) { throw "Profiles folder not found: $profileSource" }
Assert-NewArtworkBundle

$requiredProfiles = @("windows-controls.json", "star-citizen-cockpit.json", "personal-controls.json", "cargo-logistics.json", "ground-combat.json", "ground-rover.json", "industrial-mining.json", "medical-ground.json", "power-suit.json", "racing-vehicle.json", "speeder-bike.json")
$profileFiles = @(Get-ChildItem -Path $profileSource -Filter "*.json" -File | Select-Object -ExpandProperty Name)
foreach ($name in $requiredProfiles) {
    if ($name -notin $profileFiles) { throw "Required profile is missing: $name" }
}
if ($profileFiles.Count -ne 11) { throw "Expected exactly 11 shipped profiles; found $($profileFiles.Count)." }

if (Get-Process -Name "MasterHub.Avalonia" -ErrorAction SilentlyContinue) {
    throw "Close Master Control before installing profiles, then run this script again."
}

if ($CleanInstall -and (Test-Path $dataRoot)) {
    $backup = Join-Path $env:APPDATA ("MasterHub-backup-before-clean-install-" + (Get-Date -Format "yyyyMMdd-HHmmss"))
    Move-Item -LiteralPath $dataRoot -Destination $backup
    Write-Host "Previous Master Control data archived: $backup"
}

New-Item -ItemType Directory -Path $profileDestination, $assetDestination -Force | Out-Null
foreach ($name in $requiredProfiles) {
    $target = Join-Path $profileDestination $name
    if ($CleanInstall -or -not (Test-Path $target)) {
        Copy-Item -LiteralPath (Join-Path $profileSource $name) -Destination $target -Force
    } else {
        Write-Host "Preserved customized profile: $name"
    }
}

# Assets are versioned product resources. Copy the complete current tree, including all 165 PNGs.
# Never tint or mutate authored artwork during installation.
$starCitizenSource = Join-Path $assetSource "StarCitizen"
$profileAssetFolders = @(Get-ChildItem -Path $starCitizenSource -Directory)
if ($profileAssetFolders.Count -ne 11) { throw "Expected 11 new profile artwork folders; found $($profileAssetFolders.Count)." }
foreach ($folder in $profileAssetFolders) {
    Copy-Item -LiteralPath $folder.FullName -Destination $assetDestination -Recurse -Force
}

$migrationScript = Join-Path $PSScriptRoot "MIGRATE-PROFILE-ARTWORK.ps1"
if (Test-Path -LiteralPath $migrationScript) {
    & $migrationScript -ManifestPath $manifestPath -DataRoot $dataRoot
    if ($LASTEXITCODE -and $LASTEXITCODE -ne 0) { throw "Profile artwork migration failed with exit code $LASTEXITCODE." }
}

$settingsPath = Join-Path $dataRoot "settings.json"
if ($CleanInstall -or -not (Test-Path $settingsPath)) {
    $settings = @{
        ActiveProfileId = "windows-controls"
        AppSettings = @{ LanguageCode = "en"; AutoSwitchProfiles = $true }
    }
    [IO.File]::WriteAllText($settingsPath, ($settings | ConvertTo-Json -Depth 5), [Text.UTF8Encoding]::new($false))
    Write-Host "Initialized Windows Controls as the desktop profile."
} else {
    Write-Host "Preserved existing Master Control settings."
}

Write-Host "Installed current 11-profile configuration and 165 validated artwork assets."
