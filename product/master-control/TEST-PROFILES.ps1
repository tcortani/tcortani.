$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$artworkManifest = Get-Content (Join-Path $root "Artwork/ARTWORK-MANIFEST.json") -Raw | ConvertFrom-Json
if ($artworkManifest.profiles.Count -ne 11 -or $artworkManifest.summary.physicalKeyCount -ne 165 -or $artworkManifest.summary.legacyArtworkReuseApproved -ne 0) {
    throw "The new artwork manifest must define 11 profiles, 165 new keys, and zero legacy reuse."
}
$artworkManifestById = @{}
foreach ($artworkProfile in $artworkManifest.profiles) { $artworkManifestById[$artworkProfile.id] = $artworkProfile }
$engineRoot = (Resolve-Path (Join-Path $root "../..")).Path
$deckSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Core/Actions/DeckActionType.cs") -Raw
$audioSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Core/Audio/AudioSessionItem.cs") -Raw
$dialInputSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Avalonia/ViewModels/Canvas/CanvasViewModel.ControlInput.cs") -Raw
$bridgeSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Core/Rendering/ButtonImageRenderer.CommandBridge.cs") -Raw
$initSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Avalonia/ViewModels/Canvas/CanvasViewModel.Initialization.cs") -Raw
$profileLoadSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Avalonia/ViewModels/Canvas/CanvasViewModel.Profile.cs") -Raw
$coordinatorSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Core/Profiles/StarCitizenProfileCoordinator.cs") -Raw
$roleCoordinatorSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Core/Profiles/StarCitizenRoleSelectionCoordinator.cs") -Raw
$appSettingsSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Core/Profiles/AppSettingsModel.cs") -Raw
$starCitizenViewModelSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Avalonia/ViewModels/Canvas/CanvasViewModel.StarCitizen.cs") -Raw
$knobViewModelSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Avalonia/ViewModels/KnobItemViewModel.cs") -Raw
$knobInspectorSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Avalonia/Views/Inspector/KnobInspectorView.axaml") -Raw
$slidersViewSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Avalonia/Views/Canvas/SlidersModuleView.axaml") -Raw
$keyActionSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Avalonia/ViewModels/Canvas/CanvasViewModel.KeyActions.cs") -Raw
$smartProfileViewModelSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Avalonia/ViewModels/Pages/ProfilesPageViewModel.Smart.cs") -Raw
$installerProfileSource = Get-Content (Join-Path $root "INSTALL-PROFILES.ps1") -Raw
if ($installerProfileSource.Contains("MasterControlArtworkColorizer") -or
    $installerProfileSource.Contains("Master-Control-Artwork-Source.zip") -or
    -not $installerProfileSource.Contains("Assert-NewArtworkBundle") -or
    -not $installerProfileSource.Contains("MIGRATE-PROFILE-ARTWORK.ps1")) {
    throw "The profile installer must deploy authored manifest artwork without legacy recoloring and include safe artwork migration."
}
$sliderInspectorSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Avalonia/Views/Inspector/SliderInspectorView.axaml") -Raw
$sliderViewModelSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Avalonia/ViewModels/SliderItemViewModel.cs") -Raw
$faderSource = (Get-ChildItem (Join-Path $engineRoot "src") -Recurse -File -Filter "*.cs" | ForEach-Object { Get-Content $_.FullName -Raw }) -join "`n"
$pickupSource = Get-Content (Join-Path $engineRoot "src/MasterHub.Core/StarCitizen/StarCitizenFaderPickupState.cs") -Raw
if ($pickupSource -notmatch "DisengageThreshold = 5" -or $pickupSource -notmatch "EngageThreshold = 8" -or
    $pickupSource -notmatch "void Reset" -or $dialInputSource -notmatch "ResetStarCitizenFaderPickupStates") {
    throw "Star Citizen faders must have an OFF zone, hysteresis, and fresh pickup after profile changes."
}
$iconResourcePath = Join-Path $engineRoot "src/MasterHub.Core/Rendering/Icons/lucide.txt.gz"
if ($faderSource -notmatch "IsStarCitizenForeground" -or $faderSource -notmatch "HandleStarCitizenFader" -or $faderSource -notmatch "HotkeySendMode.ForGames" -or $faderSource -notmatch "GetWindowThreadProcessId" -or $dialInputSource -notmatch "WheelUp" -or $dialInputSource -notmatch "WheelDown" -or $dialInputSource -notmatch "ScrollVertical") {
    throw "Star Citizen fader handling must use foreground-window gating and game scan-code hotkeys."
}
if ($profileLoadSource -notmatch "targetSlider.SetTarget\(s.TargetType, s.TargetProcessName" -or $profileLoadSource -match "targetSlider.SelectedTarget = s.DisplayTarget") {
    throw "Loading a profile must preserve the typed fader target and Star Citizen hotkey payload."
}
if ($knobViewModelSource -notmatch "CONTEXTUAL ROLE SELECTOR" -or
    $knobViewModelSource -notmatch "BIND REQUIRED" -or
    $knobInspectorSource -notmatch "AllRotateActions" -or
    $knobInspectorSource -notmatch "AllPressActions" -or
    $knobInspectorSource -notmatch "PressActionParameter") {
    throw "Knob 3 must expose a configurable supported action and visibly report BIND REQUIRED until configured; knobs 1 and 2 retain contextual role selection."
}
if ($roleCoordinatorSource -notmatch "PreviewJob" -or $roleCoordinatorSource -notmatch "ConfirmJob" -or
    $roleCoordinatorSource -notmatch "PreviewStation" -or $roleCoordinatorSource -notmatch "ConfirmStation" -or
    $roleCoordinatorSource -notmatch "SelectVehicle" -or $appSettingsSource -notmatch "StarCitizenRoleSelections" -or
    $dialInputSource -notmatch "PreviewStarCitizenJob" -or $dialInputSource -notmatch "ConfirmStarCitizenStation" -or
    $profileLoadSource -notmatch "LoadStarCitizenRoleSelection" -or $profileLoadSource -notmatch "RenderCommandBridge" -or
    $bridgeSource -notmatch "RenderRoleSelectorDial" -or $bridgeSource -notmatch "ACTIVE JOB" -or
    $bridgeSource -notmatch "PENDING SELECTION" -or $bridgeSource -notmatch "MAIN DIAL" -or
    $starCitizenViewModelSource -notmatch "ApplyRoleFaderConfiguration" -or $sliderViewModelSource -notmatch "BIND REQUIRED" -or
    $starCitizenViewModelSource -notmatch "AudioTargetType.None" -or
    $starCitizenViewModelSource -notmatch "IsStarCitizenRoleSelectorContextActive" -or
    -not $starCitizenViewModelSource.Contains('RoleSelection.ActiveStation?.Name') -or
    $bridgeSource -notmatch "roleLabel" -or $bridgeSource -notmatch "stationLabel" -or
    $roleCoordinatorSource -notmatch "StarCitizenRoleFaderCatalog" -or $sliderViewModelSource -notmatch "FunctionDisplay" -or
    $slidersViewSource -notmatch "FunctionDisplay") {
    throw "Star Citizen vehicle/job/station selectors must preview, confirm, persist per vehicle, and clearly distinguish active from pending choices."
}
if ($coordinatorSource -notmatch "TryResolveInGameToggle" -or $coordinatorSource -notmatch "DesktopProfileId" -or $coordinatorSource -notmatch "profileId = ShipProfileId" -or $keyActionSource -notmatch "persist: !transientGameToggle" -or $smartProfileViewModelSource -notmatch "ObserveAutomaticProfileRequest") {
    throw "The Star Citizen profile coordinator must own foreground context and make only validated in-game dial toggles transient."
}
if ($sliderInspectorSource -notmatch "StarCitizenIncreaseHotkey" -or $sliderInspectorSource -notmatch "StarCitizenDecreaseHotkey" -or $sliderInspectorSource -notmatch "Binding Red" -or $sliderInspectorSource -notmatch "Binding Green" -or $sliderInspectorSource -notmatch "Binding Blue") {
    throw "The fader inspector must expose editable increase/decrease hotkeys and direct RGB channel controls."
}
if ($sliderViewModelSource -notmatch "SetStarCitizenHotkey" -or $sliderViewModelSource -notmatch "WriteColorChannel") {
    throw "Fader hotkey and RGB channel edits must update the saved view model."
}
if ($dialInputSource -notmatch 'DisplayWidget,\s*"CommandBridge"' -or $dialInputSource -notmatch 'CycleCommandBridgeMode\(delta\)') {
    throw "Dial rotation must cycle the Command Bridge modes through the hardware event handler."
}
if ($initSource -notmatch "_starCitizenTelemetry\.Updated \+= OnStarCitizenTelemetryUpdated" -or $initSource -notmatch "_starCitizenTelemetry\.Start\(\)") {
    throw "Command Bridge must subscribe to and start the live Star Citizen telemetry service."
}
$requiredModes = @("FLIGHT", "COMBAT", "NAVIGATION", "GROUND", "ENGINEERING", "TACTICAL")
foreach ($mode in $requiredModes) {
    if ($bridgeSource -notmatch [regex]::Escape($mode)) { throw "Command Bridge is missing its $mode view." }
}
if ($bridgeSource -notmatch "DrawSystemRing" -or $bridgeSource -notmatch "BridgeRed" -or $bridgeSource -notmatch "DrawSystemLegend") {
    throw "Command Bridge must render the perimeter shield/engine/weapons status ring with warning colors."
}
if ($bridgeSource -notmatch "SKPath" -or $bridgeSource -notmatch "AddCircle" -or $bridgeSource -notmatch "ClipPath") {
    throw "Command Bridge HUD must be clipped to the small circular rotary screen."
}
if (-not (Test-Path $iconResourcePath)) { throw "Bundled Lucide icon library is missing." }
$iconFile = [IO.File]::OpenRead($iconResourcePath)
$iconGzip = [IO.Compression.GzipStream]::new($iconFile, [IO.Compression.CompressionMode]::Decompress)
$iconReader = [IO.StreamReader]::new($iconGzip)
try { $iconText = $iconReader.ReadToEnd() } finally { $iconReader.Dispose(); $iconGzip.Dispose(); $iconFile.Dispose() }
function Get-RelativeLuminance([string]$hex) {
    $channels = @(
        ([Convert]::ToInt32($hex.Substring(1, 2), 16) / 255.0),
        ([Convert]::ToInt32($hex.Substring(3, 2), 16) / 255.0),
        ([Convert]::ToInt32($hex.Substring(5, 2), 16) / 255.0)
    )
    $linear = @($channels | ForEach-Object {
        if ($_ -le 0.04045) { $_ / 12.92 } else { [Math]::Pow(($_ + 0.055) / 1.055, 2.4) }
    })
    return (0.2126 * $linear[0]) + (0.7152 * $linear[1]) + (0.0722 * $linear[2])
}
function Get-ContrastRatio([string]$foreground, [string]$background) {
    $a = Get-RelativeLuminance $foreground
    $b = Get-RelativeLuminance $background
    if ($a -lt $b) { $swap = $a; $a = $b; $b = $swap }
    return ($a + 0.05) / ($b + 0.05)
}
$iconNames = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
foreach ($line in ($iconText -split "`n")) {
    $parts = $line.TrimEnd("`r") -split '\|', 3
    if ($parts.Count -ge 3 -and -not [string]::IsNullOrWhiteSpace($parts[0])) { [void]$iconNames.Add($parts[0]) }
}
$deckBody = [regex]::Match($deckSource, 'public enum DeckActionType\s*\{(?<body>[\s\S]*?)\n\}').Groups["body"].Value
$rollerBody = [regex]::Match($deckSource, 'public enum RollerActionType\s*\{(?<body>[\s\S]*?)\n\}').Groups["body"].Value
$audioBody = [regex]::Match($audioSource, 'enum AudioTargetType\s*\{(?<body>[\s\S]*?)\n\}').Groups["body"].Value
if (-not $deckBody -or -not $rollerBody -or -not $audioBody) { throw "Could not read engine action enums." }
$deckNames = @([regex]::Matches($deckBody, '(?m)^\s*([A-Za-z][A-Za-z0-9_]*)\s*(?:=\s*\d+)?\s*,?') | ForEach-Object { $_.Groups[1].Value })
$rollerNames = @([regex]::Matches($rollerBody, '(?m)^\s*([A-Za-z][A-Za-z0-9_]*)\s*(?:=\s*\d+)?\s*,?') | ForEach-Object { $_.Groups[1].Value })
$audioNames = @([regex]::Matches($audioBody, '(?m)^\s*([A-Za-z][A-Za-z0-9_]*)\s*(?:=\s*\d+)?\s*,?') | ForEach-Object { $_.Groups[1].Value })

# Enforce the physical Cooler Master MasterHUB layout for every shipped profile.
$profilesDirectory = Join-Path $root "Profiles"
$shippedProfileIds = @($artworkManifest.profiles | ForEach-Object { [string]$_.id })
$shippedProfileFiles = @($shippedProfileIds | ForEach-Object { Join-Path $profilesDirectory ($_.ToLowerInvariant() + ".json") })
foreach ($requiredProfile in $shippedProfileFiles) {
    if (-not (Test-Path -LiteralPath $requiredProfile -PathType Leaf)) { throw "Missing shipped profile: $requiredProfile" }
}
foreach ($customFile in (Get-ChildItem $profilesDirectory -File -Filter "*.json")) {
    if ($customFile.Name -in @($shippedProfileIds | ForEach-Object { $_ + ".json" })) { continue }
    $customProfile = Get-Content $customFile.FullName -Raw | ConvertFrom-Json
    if ([string]$customProfile.Id -in $shippedProfileIds) { throw "Custom profile $($customFile.Name) shadows a shipped profile identity." }
}
$allProfileFiles = @($shippedProfileFiles | ForEach-Object { Get-Item -LiteralPath $_ })
foreach ($profileFile in $allProfileFiles) {
    $profileData = Get-Content $profileFile.FullName -Raw | ConvertFrom-Json
    if (@($profileData.Keys).Count -ne 15) { throw "$($profileFile.Name) must contain exactly 15 physical keys." }
    if (@($profileData.Pages).Count -lt 1 -or @($profileData.Pages[0].Keys).Count -ne 15) { throw "$($profileFile.Name) page 1 must contain exactly 15 physical keys." }
    $expectedIndices = @(0..14)
    $topIndices = @($profileData.Keys | ForEach-Object { [int]$_.Index })
    $pageIndices = @($profileData.Pages[0].Keys | ForEach-Object { [int]$_.Index })
    if (($topIndices -join ",") -ne ($expectedIndices -join ",")) { throw "$($profileFile.Name) top-level key indices must be exactly 0 through 14 in physical order." }
    if (($pageIndices -join ",") -ne ($expectedIndices -join ",")) { throw "$($profileFile.Name) page 1 key indices must be exactly 0 through 14 in physical order." }
    $top = ConvertTo-Json -InputObject @($profileData.Keys) -Depth 20 -Compress
    $page = ConvertTo-Json -InputObject @($profileData.Pages[0].Keys) -Depth 20 -Compress
    if ($top -ne $page) { throw "$($profileFile.Name) top-level keys and page 1 keys must match exactly." }
}

# Validate readable labels, supported actions, and manifest artwork mappings for every profile.
foreach ($profileFile in $allProfileFiles) {
    $profileData = Get-Content $profileFile.FullName -Raw | ConvertFrom-Json
    $profileSpec = $artworkManifestById[$profileData.Id]
    if ($null -eq $profileSpec) { throw "$($profileFile.Name) is missing from the artwork manifest." }
    if ([string]$profileData.LedColorHex -ne [string]$profileSpec.accent -or
        [string]$profileData.Dial.ColorHex -ne [string]$profileSpec.accent) {
        throw "$($profileFile.Name) profile and dial accents must match manifest color $($profileSpec.accent)."
    }
    foreach ($key in $profileData.Keys) {
        $manifestKey = $profileSpec.keys[[int]$key.Index]
        if ([int]$manifestKey.physicalKey -ne ([int]$key.Index + 1)) {
            throw "$($profileFile.Name) key $($key.Index + 1) does not match the manifest physical position."
        }
        if ([string]$key.ImagePath -ne [string]$manifestKey.proposedAsset) {
            throw "$($profileFile.Name) key $($key.Index + 1) does not use its manifest artwork token."
        }
        if ([string]$key.Action -ne [string]$manifestKey.action -or
            [string]$key.ActionParameter -ne [string]$manifestKey.actionParameter) {
            throw "$($profileFile.Name) key $($key.Index + 1) action or action parameter differs from the manifest."
        }
        if ($key.Action -notin $deckNames) {
            throw "$($profileFile.Name) key $($key.Index) references unsupported action $($key.Action)."
        }
        if ($profileData.Id -notin @("star-citizen-cockpit", "personal-controls") -and
            [string]::IsNullOrWhiteSpace([string]$key.CustomSubtitle)) {
            throw "$($profileFile.Name) key $($key.Index) is missing its readable word label."
        }
    }
}

# Artwork-backed Ship and Personal keys render their labels inside the image.
# Do not add a second subtitle overlay: it duplicates the embedded artwork.
foreach ($profileId in @("star-citizen-cockpit", "personal-controls")) {
    $profileFile = Join-Path $root ("Profiles/" + $profileId + ".json")
    $profileData = Get-Content $profileFile -Raw | ConvertFrom-Json
    $artworkKeys = @($profileData.Keys | Where-Object { [string]$_.ImagePath -like "masterhub-asset:StarCitizen/*" })
    if ($artworkKeys.Count -ne 15) { throw "$profileId must retain all 15 packaged artwork references." }
    foreach ($key in $artworkKeys) {
        if (-not [string]::IsNullOrEmpty([string]$key.CustomTitle) -or
            -not [string]::IsNullOrEmpty([string]$key.CustomSubtitle)) {
            throw "$profileId key $($key.Index) must suppress both text overlays because its artwork already contains the title and label."
        }
    }
}

$profiles = @(
    @{ Path = Join-Path $root "Profiles/windows-controls.json"; Id = "windows-controls"; Name = "Windows Controls" },
    @{ Path = Join-Path $root "Profiles/star-citizen-cockpit.json"; Id = "star-citizen-cockpit"; Name = "Star Citizen - Ship Controls"; Other = "personal-controls" },
    @{ Path = Join-Path $root "Profiles/personal-controls.json"; Id = "personal-controls"; Name = "Star Citizen - Personal Controls"; Other = "star-citizen-cockpit" }
)
foreach ($item in $profiles) {
    if (-not (Test-Path $item.Path)) { throw "Missing profile: $($item.Path)" }
    $p = Get-Content $item.Path -Raw | ConvertFrom-Json
    if ($p.Id -ne $item.Id) { throw "Unexpected profile id in $($item.Path)" }
    if ($p.Name -ne $item.Name) { throw "Unexpected profile name in $($item.Path)" }
    if ($item.Id -eq "star-citizen-cockpit" -and -not $p.IsDefault) { throw "Ship Controls must be the Home/default profile." }
    if ($item.Id -ne "star-citizen-cockpit" -and $p.IsDefault) { throw "$($item.Name) must not be the Home/default profile." }
    if ($item.Id -eq "personal-controls") {
        if (@($p.SmartRules | Where-Object { $_.IsEnabled -and $_.ProfileId -eq "personal-controls" -and $_.ProcessName -eq "StarCitizen" }).Count -ne 1) { throw "Personal Controls must activate when StarCitizen is the foreground process." }
    } elseif (@($p.SmartRules | Where-Object { $_.IsEnabled }).Count -gt 0) {
        throw "$($item.Name) must not have an automatic foreground rule."
    }
    if (@($p.Keys).Count -ne 15) { throw "$($item.Name) must contain exactly 15 keys." }
    if (@($p.Pages).Count -lt 1 -or @($p.Pages[0].Keys).Count -ne 15) { throw "$($item.Name) page 1 must contain 15 keys." }
    $topLevelKeys = ConvertTo-Json -InputObject @($p.Keys) -Depth 20 -Compress
    $pageKeys = ConvertTo-Json -InputObject @($p.Pages[0].Keys) -Depth 20 -Compress
    if ($topLevelKeys -ne $pageKeys) { throw "$($item.Name) top-level keys and page 1 keys must match exactly." }
    foreach ($key in (@($p.Keys) + @($p.Pages[0].Keys))) {
        if ($item.Id -eq "windows-controls") {
            if ([int]$key.Index -eq 14 -and ($key.Action -ne "None" -or $key.CustomSubtitle -ne "RESERVED")) {
                throw "Windows Controls physical key 15 must remain unassigned and reserved."
            }
        }
        $expectedArtwork = $artworkManifestById[$item.Id].keys[[int]$key.Index].proposedAsset
        if ([string]$key.ImagePath -ne $expectedArtwork) {
            throw "$($item.Name) key $($key.Index + 1) must reference its manifest artwork $expectedArtwork."
        }
        foreach ($colorField in @("BackgroundColorHex", "TextColorHex", "SubtitleColorHex")) {
            if ([string]$key.$colorField -notmatch "^#[0-9A-Fa-f]{6}$") { throw "$($item.Name) key $($key.Index) has an invalid $colorField." }
        }
        foreach ($colorField in @("TextColorHex", "SubtitleColorHex")) {
            $contrast = Get-ContrastRatio ([string]$key.$colorField) ([string]$key.BackgroundColorHex)
            if ($contrast -lt 5.5) { throw "$($item.Name) key $($key.Index) $colorField contrast is below 5.5:1 ($([Math]::Round($contrast, 2)):1)." }
        }
    }
    if (@($p.Sliders).Count -ne 5) { throw "$($item.Name) must contain 5 faders." }
    foreach ($slider in $p.Sliders) {
        if ([string]$slider.ColorHex -notmatch "^#[0-9A-Fa-f]{6}$" -or $slider.ColorHex -eq "#000000") {
            $faderNumber = [int]$slider.Index + 1
            throw "$($item.Name) fader $faderNumber must have a visible non-black color."
        }
    }
    if (@($p.Sliders | Where-Object { [int]$_.Brightness -lt 1 }).Count -gt 0) { throw "$($item.Name) fader LEDs must be enabled with non-zero brightness." }
    if (@($p.Knobs | Where-Object { [int]$_.Brightness -lt 1 }).Count -gt 0) { throw "$($item.Name) knob RGB rings must be enabled with non-zero brightness." }
    if ([int]$p.Dial.Brightness -lt 1) { throw "$($item.Name) dial lighting must be enabled with non-zero brightness." }
    if (@($p.Rollers).Count -ne 2) { throw "$($item.Name) must contain 2 rollers." }
    if (@($p.Knobs).Count -ne 3) { throw "$($item.Name) must contain 3 knobs." }
    $invalidDeckActions = @($p.Keys | Where-Object { $_.Action -notin $deckNames })
    $invalidDeckActions += @($p.Knobs | Where-Object { $_.PressAction -notin $deckNames })
    if ($p.Dial.PressAction -notin $deckNames) { throw "$($item.Name) has an invalid dial press action." }
    if ($invalidDeckActions.Count -gt 0) { throw "$($item.Name) contains an unknown key/knob action." }
    if (@($p.Rollers | Where-Object { $_.Action -notin $rollerNames }).Count -gt 0) { throw "$($item.Name) contains an unknown roller action." }
    if (@($p.Knobs | Where-Object { $_.RotateAction -notin $rollerNames }).Count -gt 0) { throw "$($item.Name) contains an unknown knob rotation action." }
    if ($p.Dial.RotateAction -notin $rollerNames) { throw "$($item.Name) contains an unknown dial rotation action." }
    if (@($p.Sliders | Where-Object { $_.TargetType -notin $audioNames }).Count -gt 0) { throw "$($item.Name) contains an unknown fader target type." }
    if ($item.Id -ne "windows-controls") {
        if ($p.Dial.PressAction -ne "None" -or -not [string]::IsNullOrWhiteSpace($p.Dial.PressActionParameter)) {
            throw "$($item.Name) dial selection must be handled by the preview/press profile browser, not a fixed toggle action."
        }
        if ($p.Dial.RotateAction -ne "None") { throw "$($item.Name) must leave generic dial actions disabled; Command Bridge owns encoder rotation." }
        if ($p.Dial.DisplayWidget -ne "CommandBridge") { throw "$($item.Name) must enable the Command Bridge dial display." }
    } else {
        if ($p.Dial.PressAction -ne "None" -or $p.Dial.DisplayWidget -ne "Clock") { throw "Windows Controls must keep the dial neutral and show the clock." }
    }
    if ($item.Id -eq "personal-controls") {
        if (@($p.Keys | Where-Object { $_.Action -ne "Hotkey" -or [string]::IsNullOrWhiteSpace($_.ActionParameter) }).Count -gt 0) { throw "Personal Controls must have 15 assigned Star Citizen hotkeys." }
        if (@($p.Pages[0].Keys | Where-Object { $_.Action -ne "Hotkey" -or [string]::IsNullOrWhiteSpace($_.ActionParameter) }).Count -gt 0) { throw "Personal Controls page 1 must have 15 assigned Star Citizen hotkeys." }
    }
    if ($item.Id -eq "star-citizen-cockpit") {
        $expectedFaders = @(
            @{ Type = "Process"; Target = "SC|ENGINES|F6|LeftAlt+F6"; Label = "ENGINES" },
            @{ Type = "Process"; Target = "SC|SHIELDS|F7|LeftAlt+F7"; Label = "SHIELDS" },
            @{ Type = "Process"; Target = "SC|WEAPONS|F5|LeftAlt+F5"; Label = "WEAPONS" },
            @{ Type = "Process"; Target = "SC|SPEED LIMITER|LeftAlt+WheelUp|LeftAlt+WheelDown"; Label = "SPEED LIMITER" },
            @{ Type = "Process"; Target = "SC|ACCELERATION LIMITER|RightAlt+WheelUp|RightAlt+WheelDown"; Label = "ACCELERATION LIMITER" }
        )
        for ($i = 0; $i -lt 5; $i++) {
            $expected = $expectedFaders[$i]
            if ($p.Sliders[$i].Index -ne $i -or $p.Sliders[$i].TargetType -ne $expected.Type -or
                $p.Sliders[$i].TargetProcessName -ne $expected.Target -or $p.Sliders[$i].DisplayTarget -ne $expected.Label) {
                throw "$($item.Name) fader $($i + 1) does not match its approved continuous-control assignment."
            }
        }
    } elseif ($item.Id -eq "personal-controls") {
        $expectedPersonalFaders = @(
            @{ Type = "Process"; Target = "SC|OPTIC ZOOM|WheelUp|WheelDown"; Label = "OPTIC ZOOM" },
            @{ Type = "Process"; Target = "SC|WEAPON ZEROING|PageUp|PageDown"; Label = "ZEROING DISTANCE" },
            @{ Type = "None"; Target = ""; Label = "UNASSIGNED" },
            @{ Type = "Process"; Target = "SC|MOVEMENT SPEED|WheelUp|WheelDown"; Label = "MOVEMENT SPEED" },
            @{ Type = "None"; Target = ""; Label = "LOOK SENSITIVITY (UNBOUND)" }
        )
        for ($i = 0; $i -lt 5; $i++) {
            if ($p.Sliders[$i].Index -ne $i -or $p.Sliders[$i].TargetType -ne $expectedPersonalFaders[$i].Type -or
                $p.Sliders[$i].TargetProcessName -ne $expectedPersonalFaders[$i].Target -or $p.Sliders[$i].DisplayTarget -ne $expectedPersonalFaders[$i].Label) {
                throw "$($item.Name) fader $($i + 1) does not match its approved personal-control assignment."
            }
        }
    } elseif ($item.Id -eq "windows-controls") {
        $expectedWindowsFaders = @(
            @{ Type = "MasterPlayback"; Target = ""; Label = "MASTER OUTPUT" },
            @{ Type = "MasterRecording"; Target = ""; Label = "MIC INPUT" },
            @{ Type = "ForegroundApp"; Target = ""; Label = "FOREGROUND APP" },
            @{ Type = "EverythingElse"; Target = ""; Label = "OTHER APP AUDIO" },
            @{ Type = "Process"; Target = "Spotify"; Label = "SPOTIFY MUSIC" }
        )
        for ($i = 0; $i -lt 5; $i++) {
            $expected = $expectedWindowsFaders[$i]
            if ($p.Sliders[$i].Index -ne $i -or $p.Sliders[$i].TargetType -ne $expected.Type -or
                $p.Sliders[$i].TargetProcessName -ne $expected.Target -or $p.Sliders[$i].DisplayTarget -ne $expected.Label) {
                throw "Windows Controls fader $($i + 1) does not match its approved desktop assignment."
            }
        }
    } else {
        if (@($p.Sliders | Where-Object { $_.TargetType -ne "None" }).Count -gt 0) { throw "$($item.Name) faders must remain unassigned until Star Citizen analog bindings are validated." }
    }
    if (@($p.Rollers | Where-Object { $_.Action -ne "None" }).Count -gt 0) { throw "$($item.Name) rollers must remain unused." }
    if (@($p.Knobs | Where-Object { $_.RotateAction -ne "None" -or $_.PressAction -ne "None" }).Count -gt 0) { throw "$($item.Name) knobs must remain unassigned until game input support exists." }
    $indices = @($p.Keys | ForEach-Object { [int]$_.Index } | Sort-Object)
    if (($indices -join ",") -ne "0,1,2,3,4,5,6,7,8,9,10,11,12,13,14") {
        throw "$($item.Name) key indices are not a complete 0-14 set."
    }
    if (@($p.Pages).Count -ne 1) { throw "$($item.Name) must keep the single 15-key control page; HUD modes are separate." }
    $expectedKeys = if ($item.Id -eq "windows-controls") {
        @(
            @{ Label = "STAR CITIZEN"; Action = "OpenApplication"; Parameter = "rsi-launcher"; Icon = "gamepad-2" },
            @{ Label = "MASTER CONTROL"; Action = "FocusApplication"; Parameter = "MasterHub.Avalonia"; Icon = "app-window" },
            @{ Label = "RSI"; Action = "OpenWebsite"; Parameter = "https://robertsspaceindustries.com/"; Icon = "globe" },
            @{ Label = "BROWSER"; Action = "Browser"; Parameter = ""; Icon = "compass" },
            @{ Label = "FILES"; Action = "Hotkey"; Parameter = "Win+E"; Icon = "folder" },
            @{ Label = "TASK MGR"; Action = "TaskManager"; Parameter = ""; Icon = "activity" },
            @{ Label = "SCREENSHOT"; Action = "Screenshot"; Parameter = ""; Icon = "scan" },
            @{ Label = "CLIPBOARD"; Action = "SystemClipboardHistory"; Parameter = ""; Icon = "clipboard" },
            @{ Label = "DESKTOP"; Action = "SystemShowDesktop"; Parameter = ""; Icon = "monitor" },
            @{ Label = "WINDOWS"; Action = "Hotkey"; Parameter = "Win+I"; Icon = "settings" },
            @{ Label = "SEARCH"; Action = "Hotkey"; Parameter = "Win+S"; Icon = "search" },
            @{ Label = "GMAIL"; Action = "OpenWebsite"; Parameter = "https://mail.google.com"; Icon = "mail" },
            @{ Label = "GITHUB"; Action = "OpenWebsite"; Parameter = "https://github.com"; Icon = "git-branch" },
            @{ Label = "CHATGPT"; Action = "OpenWebsite"; Parameter = "https://chatgpt.com"; Icon = "message-circle" },
            @{ Label = "RESERVED"; Action = "None"; Parameter = ""; Icon = $null }
        )
    } elseif ($item.Id -eq "star-citizen-cockpit") {
        @(
            @{ Label = "MOBIGLAS"; Hotkey = "F1"; Icon = "scan-eye" },
            @{ Label = "STARMAP"; Hotkey = "F2"; Icon = "map-pinned" },
            @{ Label = "COMMS"; Hotkey = "F11"; Icon = "radio-tower" },
            @{ Label = "CAMERA"; Hotkey = "F4"; Icon = "camera" },
            @{ Label = "LANDING"; Hotkey = "N"; Icon = "plane-landing" },
            @{ Label = "VTOL"; Hotkey = "K"; Icon = "plane" },
            @{ Label = "LIGHTS"; Hotkey = "L"; Icon = "spotlight" },
            @{ Label = "DECOUPLE"; Hotkey = "C"; Icon = "orbit" },
            @{ Label = "NAV MODE"; Hotkey = "B"; Icon = "navigation"; HoldMs = 500 },
            @{ Label = "CHAFF"; Hotkey = "J"; Icon = "shield" },
            @{ Label = "DECOY"; Hotkey = "H"; Icon = "target" },
            @{ Label = "GIMBAL"; Hotkey = "G"; Icon = "crosshair" },
            @{ Label = "POWER"; Hotkey = "U"; Icon = "power" },
            @{ Label = "ENGINES"; Hotkey = "I"; Icon = "gauge" },
            @{ Label = "SHIELDS"; Hotkey = "O"; Icon = "shield-check" }
        )
    } else {
        @(
            @{ Label = "INTERACT"; Hotkey = "F"; Icon = "hand"; HoldMs = 500 },
            @{ Label = "INVENTORY"; Hotkey = "I"; Icon = "backpack" },
            @{ Label = "MOBIGLAS"; Hotkey = "F1"; Icon = "scan-eye" },
            @{ Label = "STARMAP"; Hotkey = "F2"; Icon = "map" },
            @{ Label = "COMMS"; Hotkey = "F11"; Icon = "radio" },
            @{ Label = "CHAT"; Hotkey = "F12"; Icon = "messages-square" },
            @{ Label = "SIDEARM"; Hotkey = "3"; Icon = "crosshair" },
            @{ Label = "PRIMARY"; Hotkey = "1"; Icon = "swords" },
            @{ Label = "SECONDARY"; Hotkey = "2"; Icon = "target" },
            @{ Label = "GADGET"; Hotkey = "4"; Icon = "package" },
            @{ Label = "GRENADE"; Hotkey = "G"; Icon = "bomb" },
            @{ Label = "RELOAD"; Hotkey = "R"; Icon = "refresh-cw" },
            @{ Label = "FLASHLIGHT"; Hotkey = "T"; Icon = "flashlight" },
            @{ Label = "JUMP"; Hotkey = "Space"; Icon = "move-up" },
            @{ Label = "PRONE"; Hotkey = "Ctrl"; Icon = "person-standing" }
        )
    }
    $expectedPageName = if ($item.Id -eq "windows-controls") { "Windows" } elseif ($item.Id -eq "star-citizen-cockpit") { "Flight" } else { "On Foot" }
    if ($p.Pages[0].Name -ne $expectedPageName) {
        throw "$($item.Name) has an unexpected control page name."
    }
    for ($i = 0; $i -lt 15; $i++) {
        $key = $p.Keys[$i]
        $expected = $expectedKeys[$i]
        $expectedAction = if ($expected.ContainsKey("Action")) { $expected.Action } else { "Hotkey" }
        $expectedParameter = if ($expected.ContainsKey("Parameter")) { $expected.Parameter } else { $expected.Hotkey }
        $expectedImage = [string]$artworkManifestById[$item.Id].keys[$i].proposedAsset
        $expectedSubtitle = if ($item.Id -in @("star-citizen-cockpit", "personal-controls")) { "" } else { $expected.Label }
        if ($key.CustomSubtitle -ne $expectedSubtitle -or $key.Action -ne $expectedAction -or $key.ActionParameter -ne $expectedParameter -or $key.ImagePath -ne $expectedImage) {
            throw "$($item.Name) key $($i + 1) does not match its approved embedded/separate label, action, parameter, and artwork."
        }
        if ($item.Id -ne "windows-controls" -and ($key.HotkeySendMode -ne "ForGames" -or $key.PressMode -ne "OnPress" -or $key.StateMode -ne "Static")) {
            throw "$($item.Name) key $($i + 1) must remain a static game-only press action."
        }
        if ($item.Id -eq "windows-controls" -and ($key.HotkeySendMode -ne "Normal" -or $key.PressMode -ne "OnPress" -or $key.StateMode -ne "Static")) {
            throw "Windows Controls key $($i + 1) must remain a normal desktop press action."
        }
        $expectedHold = if ($expected.ContainsKey("HoldMs")) { [int]$expected.HoldMs } else { 50 }
        if ([int]$key.HotkeyHoldMs -ne $expectedHold) {
            throw "$($item.Name) key $($i + 1) has an unexpected hotkey hold duration."
        }
    }
    if ($p.LedColorHex -eq $null -or $p.LedColorHex -notmatch "^#[0-9A-Fa-f]{6}$") {
        throw "$($item.Name) must have a valid profile LED color."
    }
    $expectedAccent = switch ($item.Id) {
        "star-citizen-cockpit" { "#00A8FF" }
        "windows-controls" { "#FFFFFF" }
        "personal-controls" { "#FFAA00" }
    }
    if ($p.LedColorHex -ne $expectedAccent -or $p.Dial.ColorHex -ne $expectedAccent) {
        throw "$($item.Name) profile and dial accents must match the approved neon palette."
    }
    $expectedTextAccent = if ($item.Id -eq "windows-controls") { "#FFFFFF" } elseif ($item.Id -eq "personal-controls") { "#FFAA00" } else { "#00A8FF" }
    foreach ($key in $p.Keys) {
        if ($key.BackgroundColorHex -ne "#050609" -or $key.TextColorHex -ne $expectedTextAccent -or $key.SubtitleColorHex -ne $expectedTextAccent) {
            throw "$($item.Name) key $($key.Index) does not use the approved near-black/neon treatment."
        }
    }
    Write-Host "PASS: $($item.Name) — 15 validated keys, correct default/smart-rule behavior, hardware modules and dial validated."
}


$vehicleProfileIds = @(
    "ground-rover", "speeder-bike", "racing-vehicle", "industrial-mining",
    "cargo-logistics", "ground-combat", "medical-ground", "power-suit"
)
if ($coordinatorSource -notmatch "TryResolveVehicleProfile" -or $coordinatorSource -notmatch "SelectableProfileIds" -or
    $dialInputSource -notmatch "CycleStarCitizenProfilePreview" -or $dialInputSource -notmatch "TrySelectStarCitizenProfilePreview" -or
    $bridgeSource -notmatch "RenderProfileSelectorDial") {
    throw "Star Citizen profiles must support vehicle-aware smart selection and the rotary preview/press selector."
}
foreach ($id in $vehicleProfileIds) {
    $path = Join-Path $root ("Profiles/" + $id + ".json")
    if (-not (Test-Path $path)) { throw "Missing vehicle profile: $id" }
    $p = Get-Content $path -Raw | ConvertFrom-Json
    if ($p.Id -ne $id -or $p.IsDefault) { throw "Vehicle profile $id has an invalid ID or Home/default flag." }
    $vehicleAccents = @{
        "ground-rover" = "#7CFF00"; "speeder-bike" = "#FF00D4"; "racing-vehicle" = "#FF4D00"
        "industrial-mining" = "#E6FF00"; "cargo-logistics" = "#B000FF"; "ground-combat" = "#FF1744"
        "medical-ground" = "#00FF9D"; "power-suit" = "#695CFF"
    }
    $vehicleTextAccents = @{
        "ground-rover" = "#7CFF00"; "speeder-bike" = "#FF00D4"; "racing-vehicle" = "#FF4D00"
        "industrial-mining" = "#E6FF00"; "cargo-logistics" = "#C65CFF"; "ground-combat" = "#FF315A"
        "medical-ground" = "#00FF9D"; "power-suit" = "#8B83FF"
    }
    $expectedVehicleAccent = $vehicleAccents[$id]
    $expectedVehicleText = $vehicleTextAccents[$id]
    if ($p.LedColorHex -ne $expectedVehicleAccent -or $p.Dial.ColorHex -ne $expectedVehicleAccent) {
        throw "Vehicle profile $id does not use its approved neon identity."
    }
    foreach ($key in $p.Keys) {
        if ($key.BackgroundColorHex -ne "#050609" -or $key.TextColorHex -ne $expectedVehicleText -or $key.SubtitleColorHex -ne $expectedVehicleText) {
            throw "Vehicle profile $id key $($key.Index) does not use its approved near-black/neon treatment."
        }
    }
    if (@($p.Keys).Count -ne 15 -or @($p.Pages).Count -ne 1 -or @($p.Pages[0].Keys).Count -ne 15) {
        throw "Vehicle profile $id must contain one complete 15-key page."
    }
    $top = ConvertTo-Json -InputObject @($p.Keys) -Depth 20 -Compress
    $page = ConvertTo-Json -InputObject @($p.Pages[0].Keys) -Depth 20 -Compress
    if ($top -ne $page) { throw "Vehicle profile $id top-level keys and page keys differ." }
    if (@($p.StarCitizenVehicleMatch).Count -eq 0) { throw "Vehicle profile $id has no telemetry vehicle aliases." }
    if (@($p.SmartRules | Where-Object { $_.IsEnabled }).Count -gt 0) { throw "Vehicle profile $id must use telemetry aliases, not conflicting process-only rules." }
    if ($p.Dial.PressAction -ne "None" -or $p.Dial.RotateAction -ne "None" -or $p.Dial.DisplayWidget -ne "CommandBridge") {
        throw "Vehicle profile $id must use the shared preview/press encoder and Command Bridge display."
    }
    if ($p.Dial.ColorHex -ne $p.LedColorHex) { throw "Vehicle profile $id dial and profile accent colors must match." }
    if ($id -eq "industrial-mining") {
        $expectedMining = @(
            @{ Label = "MINING MODE"; Hotkey = "M"; Hold = 50 },
            @{ Label = "GIMBAL"; Hotkey = "G"; Hold = 50 },
            @{ Label = "MODULE 1"; Hotkey = "LeftAlt+1"; Hold = 50 },
            @{ Label = "MODULE 2"; Hotkey = "LeftAlt+2"; Hold = 50 },
            @{ Label = "EXIT SEAT"; Hotkey = "Y"; Hold = 500 }
        )
        for ($i = 0; $i -lt 5; $i++) {
            $key = $p.Keys[10 + $i]
            $expected = $expectedMining[$i]
            if ($key.CustomSubtitle -ne $expected.Label -or $key.ActionParameter -ne $expected.Hotkey -or [int]$key.HotkeyHoldMs -ne $expected.Hold) {
                throw "Industrial & Mining key $($key.Index + 1) must use its validated mining control."
            }
        }
    }
    if (@($p.Sliders | Where-Object { $_.TargetType -ne "None" }).Count -gt 0) {
        throw "Vehicle profile $id faders must remain unassigned until vehicle-specific analog behavior is validated."
    }
    if (@($p.Keys | Where-Object { $_.Action -ne "Hotkey" -or [string]::IsNullOrWhiteSpace($_.ActionParameter) -or $_.HotkeySendMode -ne "ForGames" }).Count -gt 0) {
        throw "Vehicle profile $id must contain 15 assigned game-only hotkeys."
    }
    foreach ($key in $p.Keys) {
        if ($key.CustomSubtitle -in @("EXIT SEAT", "EXIT SUIT", "INTERACT") -and [int]$key.HotkeyHoldMs -lt 500) {
            throw "Vehicle profile $id key $($key.Index + 1) requires a 500 ms hold for $($key.CustomSubtitle)."
        }
        $manifestKey = $artworkManifestById[$id].keys[[int]$key.Index]
        if ($key.ImagePath -ne $manifestKey.proposedAsset -or $key.Action -ne $manifestKey.action -or
            [string]$key.ActionParameter -ne [string]$manifestKey.actionParameter) {
            throw "Vehicle profile $id key $($key.Index + 1) does not match its manifest artwork/action mapping."
        }
        foreach ($field in @("BackgroundColorHex", "TextColorHex", "SubtitleColorHex")) {
            if ([string]$key.$field -notmatch "^#[0-9A-Fa-f]{6}$") { throw "Vehicle profile $id key $($key.Index) has invalid $field." }
        }
        foreach ($field in @("TextColorHex", "SubtitleColorHex")) {
            if ((Get-ContrastRatio ([string]$key.$field) ([string]$key.BackgroundColorHex)) -lt 5.5) {
                throw "Vehicle profile $id key $($key.Index) has insufficient $field contrast."
            }
        }
    }
    Write-Host "PASS: $($p.Name) — 15 key mappings, icon assets, telemetry aliases, and selector configuration."
}

# Verify the actual typed slider model and modifier-aware Star Citizen fader inputs.
$shipProfile = Get-Content (Join-Path $root "Profiles/star-citizen-cockpit.json") -Raw | ConvertFrom-Json
$expectedShipFaders = @(
    @{ Label = "ENGINES"; Payload = "SC|ENGINES|F6|LeftAlt+F6" },
    @{ Label = "SHIELDS"; Payload = "SC|SHIELDS|F7|LeftAlt+F7" },
    @{ Label = "WEAPONS"; Payload = "SC|WEAPONS|F5|LeftAlt+F5" },
    @{ Label = "SPEED LIMITER"; Payload = "SC|SPEED LIMITER|LeftAlt+WheelUp|LeftAlt+WheelDown" },
    @{ Label = "ACCELERATION LIMITER"; Payload = "SC|ACCELERATION LIMITER|RightAlt+WheelUp|RightAlt+WheelDown" }
)
for ($i = 0; $i -lt 5; $i++) {
    $fader = $shipProfile.Sliders[$i]
    $expected = $expectedShipFaders[$i]
    if ($fader.TargetType -ne "Process" -or $fader.DisplayTarget -ne $expected.Label -or $fader.TargetProcessName -ne $expected.Payload) {
        throw "Ship Controls fader $($i + 1) must map to $($expected.Label) with the current keyboard/mouse binding."
    }
}
$personalProfile = Get-Content (Join-Path $root "Profiles/personal-controls.json") -Raw | ConvertFrom-Json
$expectedPersonalFaders = @(
    @{ Target = "Process"; Payload = "SC|OPTIC ZOOM|WheelUp|WheelDown"; Label = "OPTIC ZOOM" },
    @{ Target = "Process"; Payload = "SC|WEAPON ZEROING|PageUp|PageDown"; Label = "ZEROING DISTANCE" },
    @{ Target = "None"; Payload = ""; Label = "UNASSIGNED" },
    @{ Target = "Process"; Payload = "SC|MOVEMENT SPEED|WheelUp|WheelDown"; Label = "MOVEMENT SPEED" },
    @{ Target = "None"; Payload = ""; Label = "LOOK SENSITIVITY (UNBOUND)" }
)
for ($i = 0; $i -lt 5; $i++) {
    $fader = $personalProfile.Sliders[$i]
    $expected = $expectedPersonalFaders[$i]
    if ($fader.TargetType -ne $expected.Target -or $fader.TargetProcessName -ne $expected.Payload -or $fader.DisplayTarget -ne $expected.Label) {
        throw "Personal Controls fader $($i + 1) does not match its approved role and safe binding state."
    }
}
if ($faderSource -notmatch "ScrollVerticalModified" -or
    $faderSource -notmatch "LeftAlt" -or $faderSource -notmatch "RightAlt" -or
    $faderSource -notmatch "WheelUp" -or $faderSource -notmatch "WheelDown") {
    throw "Star Citizen faders must support modifier-qualified mouse wheel events for both limiter controls."
}
Write-Host "PASS: Ship Controls five faders use Engines, Shields, Weapons, Speed Limiter, and Acceleration Limiter; Personal Controls keeps its approved optic-zoom, zeroing, blank, movement-speed, and visibly unbound sensitivity layout."
