param(
    [string]$ManifestPath = (Join-Path $PSScriptRoot "Artwork/ARTWORK-MANIFEST.json"),
    [string]$DataRoot = (Join-Path $env:APPDATA "MasterHub")
)

$ErrorActionPreference = "Stop"
if (-not (Test-Path -LiteralPath $ManifestPath)) { throw "Artwork migration manifest not found: $ManifestPath" }
$manifest = Get-Content -LiteralPath $ManifestPath -Raw | ConvertFrom-Json
if ($manifest.profiles.Count -ne 11) { throw "Artwork migration requires the 11-profile manifest." }
$profileRoot = Join-Path $DataRoot "profiles"
if (-not (Test-Path -LiteralPath $profileRoot)) { Write-Host "No installed profiles to migrate."; return }

$migratedProfiles = 0
$migratedKeys = 0
$stamp = Get-Date -Format "yyyyMMdd-HHmmss"

foreach ($profileSpec in $manifest.profiles) {
    $profilePath = Join-Path $profileRoot ($profileSpec.id + ".json")
    if (-not (Test-Path -LiteralPath $profilePath)) { continue }

    $temporary = $profilePath + ".migration.tmp"
    $backupDir = Join-Path $profileRoot "backup-before-artwork-migration"

    # Recover an interrupted previous write before attempting another migration.
    # A valid destination wins; an invalid destination is restored only from a
    # backup created by this migration mechanism. Never synthesize a profile.
    if (Test-Path -LiteralPath $temporary) {
        $destinationValid = $false
        try {
            $null = Get-Content -LiteralPath $profilePath -Raw | ConvertFrom-Json -ErrorAction Stop
            $destinationValid = $true
        } catch { }
        if ($destinationValid) {
            Remove-Item -LiteralPath $temporary -Force
            Write-Warning "Removed abandoned migration temp file; valid profile was retained: $profilePath"
        } else {
            $recoveryBackup = Get-ChildItem -LiteralPath $backupDir -Filter ($profileSpec.id + ".*.json") -File -ErrorAction SilentlyContinue |
                Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1
            if ($null -eq $recoveryBackup) {
                Write-Warning "Interrupted migration found no valid rollback backup; profile was left untouched: $profilePath"
                continue
            }
            Copy-Item -LiteralPath $recoveryBackup.FullName -Destination $profilePath -Force
            Remove-Item -LiteralPath $temporary -Force
            Write-Warning "Recovered profile from migration backup: $($recoveryBackup.FullName)"
        }
    }

    try {
        $profile = Get-Content -LiteralPath $profilePath -Raw | ConvertFrom-Json -ErrorAction Stop
    } catch {
        Write-Warning "Skipped unreadable user profile without modifying it: $profilePath"
        continue
    }

    $changed = $false
    $keyGroups = @()
    if ($profile.Keys -and $profile.Keys.Count -eq 15) { $keyGroups += ,@($profile.Keys) }
    if ($profile.Pages) {
        foreach ($page in $profile.Pages) {
            if ($page.Keys -and $page.Keys.Count -eq 15) { $keyGroups += ,@($page.Keys) }
        }
    }

    foreach ($keys in $keyGroups) {
        for ($i = 0; $i -lt 15; $i++) {
            $expectedOld = [string]$profileSpec.keys[$i].currentImage
            $actual = [string]$keys[$i].ImagePath
            $newToken = [string]$profileSpec.keys[$i].proposedAsset
            if (-not [string]::IsNullOrWhiteSpace($expectedOld) -and
                $actual -ceq $expectedOld -and
                $actual -cne $newToken) {
                $keys[$i].ImagePath = $newToken
                $changed = $true
                $migratedKeys++
            }
        }
    }

    if ($changed) {
        New-Item -ItemType Directory -Path $backupDir -Force | Out-Null
        $backupPath = Join-Path $backupDir ($profileSpec.id + "." + $stamp + ".json")
        Copy-Item -LiteralPath $profilePath -Destination $backupPath
        $json = $profile | ConvertTo-Json -Depth 100
        [IO.File]::WriteAllText($temporary, $json, [Text.UTF8Encoding]::new($false))
        # Validate the complete temporary JSON before replacing the original.
        $null = Get-Content -LiteralPath $temporary -Raw | ConvertFrom-Json -ErrorAction Stop
        [IO.File]::Replace($temporary, $profilePath, $null)
        $migratedProfiles++
        Write-Host "Migrated default artwork references in $($profileSpec.id); backup: $backupPath"
    }
}

Write-Host "Artwork migration complete: $migratedKeys default references updated across $migratedProfiles profiles. Custom image paths were preserved."
