param(
    [switch]$CleanInstall
)

$ErrorActionPreference = "Stop"
$source = Join-Path $PSScriptRoot "Profiles"
$dataRoot = Join-Path $env:APPDATA "MasterHub"
$destination = Join-Path $dataRoot "profiles"
$assetSource = Join-Path $PSScriptRoot "assets/StarCitizen"
$artworkArchive = Join-Path $assetSource "Master-Control-Artwork-Source.zip"
$files = @(Get-ChildItem -Path $source -Filter "*.json" -File | Sort-Object Name | Select-Object -ExpandProperty Name)
$requiredProfiles = @("windows-controls.json", "star-citizen-cockpit.json", "personal-controls.json")
$missingRequired = @($requiredProfiles | Where-Object { $_ -notin $files })
if ($missingRequired.Count -gt 0) { throw "Missing required profile file(s): $($missingRequired -join ', ')" }

if (-not (Test-Path $source)) { throw "Profiles folder not found beside this script: $source" }
if (-not (Test-Path $artworkArchive)) { throw "Bundled Star Citizen artwork archive not found: $artworkArchive" }
$missing = @($files | Where-Object { -not (Test-Path (Join-Path $source $_)) })
if ($missing.Count -gt 0) { throw "Missing profile file(s): $($missing -join ', ')" }

$running = Get-Process -Name "MasterHub.Avalonia" -ErrorAction SilentlyContinue
if ($running) { throw "Close Master Control before installing profiles, then run this script again." }
$extractRoot = Join-Path $env:TEMP ("Master-Control-Artwork-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $extractRoot -Force | Out-Null
try {
    Expand-Archive -LiteralPath $artworkArchive -DestinationPath $extractRoot -Force
    $artworkRoot = Join-Path $extractRoot "Master-Control-Artwork"
    if (-not (Test-Path $artworkRoot)) { throw "Artwork archive does not contain Master-Control-Artwork/." }
    $assetCount = @(Get-ChildItem -Path $artworkRoot -Filter "*.png" -File -Recurse).Count
    if ($assetCount -ne 30) { throw "Expected 30 Star Citizen artwork images in archive; found $assetCount." }
} catch {
    if (Test-Path $extractRoot) { Remove-Item -LiteralPath $extractRoot -Recurse -Force }
    throw
}

if ($CleanInstall -and (Test-Path $dataRoot)) {
    $backup = Join-Path $env:APPDATA ("MasterHub-backup-before-clean-install-" + (Get-Date -Format "yyyyMMdd-HHmmss"))
    Move-Item -LiteralPath $dataRoot -Destination $backup
    Write-Host "Previous MasterHub data archived (not imported): $backup"
}

New-Item -ItemType Directory -Path $destination -Force | Out-Null
foreach ($file in $files) {
    $target = Join-Path $destination $file
    if ($CleanInstall -or -not (Test-Path $target)) {
        Copy-Item (Join-Path $source $file) $target -Force
        Write-Host "Installed profile: $file"
    } else {
        Write-Host "Preserved existing profile: $file"
    }
}

$assetDestination = Join-Path $dataRoot "assets/StarCitizen"
New-Item -ItemType Directory -Path $assetDestination -Force | Out-Null
try {
    Copy-Item (Join-Path $artworkRoot "*") -Destination $assetDestination -Recurse -Force
} finally {
    if (Test-Path $extractRoot) { Remove-Item -LiteralPath $extractRoot -Recurse -Force }
}
Write-Host "Installed 30 Star Citizen key artwork images from the verified source archive."

$settingsPath = Join-Path $dataRoot "settings.json"
if ($CleanInstall -or -not (Test-Path $settingsPath)) {
    $firstRunSettings = @{
        ActiveProfileId = "windows-controls"
        AppSettings = @{
            LanguageCode = "en"
            AutoSwitchProfiles = $true
        }
    }
    $json = $firstRunSettings | ConvertTo-Json -Depth 5
    [System.IO.File]::WriteAllText($settingsPath, $json, [System.Text.UTF8Encoding]::new($false))
    Write-Host "Initialized Windows Controls as the active desktop profile; Ship Controls remains the Star Citizen Home/default profile."
} else {
    Write-Host "Preserved existing Master Control settings."
}

Write-Host ""
if ($CleanInstall) {
    Write-Host "Clean Master Control setup complete. Windows Controls is the active desktop profile; Ship Controls remains the Star Citizen Home/default profile."
} else {
    Write-Host "Profile/artwork update complete. Existing settings and existing profile customizations were preserved; missing profiles were added."
}
