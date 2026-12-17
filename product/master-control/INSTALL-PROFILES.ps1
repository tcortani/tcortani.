param(
    [switch]$CleanInstall
)

$ErrorActionPreference = "Stop"
$source = Join-Path $PSScriptRoot "Profiles"
$dataRoot = Join-Path $env:APPDATA "MasterHub"
$destination = Join-Path $dataRoot "profiles"
$assetSource = Join-Path $PSScriptRoot "assets/StarCitizen"
$artworkArchive = Join-Path $assetSource "Master-Control-Artwork-Source.zip"

# The two supplied 15-key PNG sets are monochrome-tinted at install time so their
# illuminated strokes match the profile palette while near-black backgrounds stay black.
if (-not ("MasterControlArtworkColorizer" -as [type])) {
    Add-Type -AssemblyName System.Drawing
    $colorizerSource = @'
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.IO;

public static class MasterControlArtworkColorizer
{
    public static void Recolor(string path, byte red, byte green, byte blue)
    {
        string temporary = path + ".colorized.png";
        using (Bitmap source = new Bitmap(path))
        using (Bitmap target = new Bitmap(source.Width, source.Height, PixelFormat.Format24bppRgb))
        using (Graphics graphics = Graphics.FromImage(target))
        {
            graphics.DrawImage(source, new Rectangle(0, 0, source.Width, source.Height));
            Rectangle bounds = new Rectangle(0, 0, target.Width, target.Height);
            BitmapData data = target.LockBits(bounds, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            try
            {
                int stride = Math.Abs(data.Stride);
                byte[] pixels = new byte[stride * target.Height];
                Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
                for (int y = 0; y < target.Height; y++)
                {
                    int row = y * stride;
                    for (int x = 0; x < target.Width; x++)
                    {
                        int offset = row + x * 3;
                        int originalBlue = pixels[offset];
                        int originalGreen = pixels[offset + 1];
                        int originalRed = pixels[offset + 2];
                        int peak = Math.Max(originalRed, Math.Max(originalGreen, originalBlue));
                        if (peak < 25)
                        {
                            pixels[offset] = 9;
                            pixels[offset + 1] = 6;
                            pixels[offset + 2] = 5;
                            continue;
                        }

                        double normalized = (peak - 25) / 230.0;
                        double intensity = 0.08 + 0.92 * Math.Pow(normalized, 0.72);
                        pixels[offset] = (byte)Math.Max(0, Math.Min(255, Math.Round(blue * intensity)));
                        pixels[offset + 1] = (byte)Math.Max(0, Math.Min(255, Math.Round(green * intensity)));
                        pixels[offset + 2] = (byte)Math.Max(0, Math.Min(255, Math.Round(red * intensity)));
                    }
                }
                Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
            }
            finally
            {
                target.UnlockBits(data);
            }
            target.Save(temporary, ImageFormat.Png);
        }
        File.Copy(temporary, path, true);
        File.Delete(temporary);
    }
}
'@
    Add-Type -TypeDefinition $colorizerSource
}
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
    $assetImages = @(Get-ChildItem -Path $artworkRoot -Filter "*.png" -File -Recurse)
    if ($assetImages.Count -ne 30) { throw "Expected 30 Star Citizen artwork images in archive; found $($assetImages.Count)." }
    $checksumManifest = Join-Path $artworkRoot "SHA256SUMS.txt"
    if (-not (Test-Path $checksumManifest)) { throw "Artwork archive is missing SHA256SUMS.txt." }
    $expectedHashes = @{}
    foreach ($line in Get-Content -LiteralPath $checksumManifest) {
        if ($line -notmatch '^(?<hash>[0-9a-fA-F]{64})\s+(?<path>.+)

    $shipArtwork = Join-Path $artworkRoot "Ship_Controls"
    $personalArtwork = Join-Path $artworkRoot "Personal_Controls"
    $shipImages = @(Get-ChildItem -Path $shipArtwork -Filter "*.png" -File)
    $personalImages = @(Get-ChildItem -Path $personalArtwork -Filter "*.png" -File)
    if ($shipImages.Count -ne 15 -or $personalImages.Count -ne 15) {
        throw "Expected 15 Ship Controls and 15 Personal Controls artwork images."
    }
    foreach ($image in $shipImages) {
        [MasterControlArtworkColorizer]::Recolor($image.FullName, 0, 168, 255)
    }
    foreach ($image in $personalImages) {
        [MasterControlArtworkColorizer]::Recolor($image.FullName, 255, 170, 0)
    }

    # The installed files are intentionally recolored; refresh their manifest after
    # validating the original archive so the installed copy remains self-verifying.
    $installedHashes = foreach ($image in (Get-ChildItem -Path $artworkRoot -Filter "*.png" -File -Recurse | Sort-Object FullName)) {
        $relativePath = ($image.FullName.Substring($artworkRoot.Length) -replace '^[\\/]+', '') -replace '\\', '/'
        $hash = (Get-FileHash -LiteralPath $image.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
        "$hash  $relativePath"
    }
    [System.IO.File]::WriteAllLines($checksumManifest, [string[]]$installedHashes, [System.Text.UTF8Encoding]::new($false))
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
) {
            throw "Artwork checksum manifest contains an invalid line: $line"
        }
        $expectedHashes[$Matches.path.Replace('\', '/')] = $Matches.hash.ToLowerInvariant()
    }
    if ($expectedHashes.Count -ne 30) { throw "Artwork checksum manifest must contain exactly 30 entries." }
    foreach ($image in $assetImages) {
        $relativePath = ($image.FullName.Substring($artworkRoot.Length) -replace '^[\\/]+', '') -replace '\\', '/'
        if (-not $expectedHashes.ContainsKey($relativePath)) { throw "Artwork checksum missing for $relativePath." }
        $actualHash = (Get-FileHash -LiteralPath $image.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
        if ($actualHash -ne $expectedHashes[$relativePath]) { throw "Artwork checksum mismatch: $relativePath." }
    }

    $shipArtwork = Join-Path $artworkRoot "Ship_Controls"
    $personalArtwork = Join-Path $artworkRoot "Personal_Controls"
    $shipImages = @(Get-ChildItem -Path $shipArtwork -Filter "*.png" -File)
    $personalImages = @(Get-ChildItem -Path $personalArtwork -Filter "*.png" -File)
    if ($shipImages.Count -ne 15 -or $personalImages.Count -ne 15) {
        throw "Expected 15 Ship Controls and 15 Personal Controls artwork images."
    }
    foreach ($image in $shipImages) {
        [MasterControlArtworkColorizer]::Recolor($image.FullName, 0, 168, 255)
    }
    foreach ($image in $personalImages) {
        [MasterControlArtworkColorizer]::Recolor($image.FullName, 255, 170, 0)
    }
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
