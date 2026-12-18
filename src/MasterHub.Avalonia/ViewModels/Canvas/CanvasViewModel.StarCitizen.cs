using System;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using Avalonia.Threading;
using MasterHub.Core.Rendering;
using MasterHub.Core.Audio;
using MasterHub.Core.Profiles;
using MasterHub.Core.StarCitizen;

namespace MasterHub.Avalonia.ViewModels.Canvas;

public partial class CanvasViewModel
{
    private readonly IStarCitizenTelemetryService? _starCitizenTelemetry;
    private readonly string[] _commandBridgeModes = { "FLIGHT", "COMBAT", "NAVIGATION", "GROUND", "ENGINEERING", "TACTICAL" };
    private int _commandBridgeModeIndex;
    private DateTimeOffset _lastCommandBridgeRender = DateTimeOffset.MinValue;
    private StarCitizenTelemetrySnapshot? _pendingTelemetrySnapshot;
    private int _telemetryDispatchPending;
    private int _profileSelectorPreviewIndex = -1;
    private string _lastDetectedVehicleIdentity = "";
    private StarCitizenRoleSelectionCoordinator? _starCitizenRoleSelection;
    private DispatcherTimer? _roleSelectorPreviewTimer;
    private bool _cancelRoleSelectionOnTimeout;
    private bool _roleSelectorPreviewActive;

    private bool IsStarCitizenRoleSelectorContextActive =>
        _starCitizenProfiles?.IsStarCitizenForeground == true &&
        StarCitizenProfileCoordinator.IsStarCitizenProfile(_profileService.GetActiveProfile().Id) &&
        _profileSelectorPreviewIndex < 0;

    private StarCitizenRoleSelectionCoordinator RoleSelection
    {
        get
        {
            if (_starCitizenRoleSelection == null)
            {
                var settings = _profileService.GetAppSettings();
                settings.StarCitizenRoleSelections ??= new Dictionary<string, StarCitizenRoleSelectionSetting>(StringComparer.OrdinalIgnoreCase);
                _starCitizenRoleSelection = new StarCitizenRoleSelectionCoordinator(settings.StarCitizenRoleSelections);
            }
            return _starCitizenRoleSelection;
        }
    }

    private void OnCommandBridgeDialPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.PropertyName) && e.PropertyName != nameof(DialItemViewModel.DisplayWidget)) return;
        Dispatcher.UIThread.Post(() =>
        {
            if (!string.Equals(Dial?.DisplayWidget, "CommandBridge", StringComparison.OrdinalIgnoreCase))
            {
                _profileSelectorPreviewIndex = -1;
                CancelRoleSelectorPreview();
            }
            RenderCommandBridge(_starCitizenTelemetry?.Latest ?? StarCitizenTelemetrySnapshot.Unavailable(), force: true);
        });
    }

    private void OnStarCitizenTelemetryUpdated(StarCitizenTelemetrySnapshot snapshot)
    {
        Interlocked.Exchange(ref _pendingTelemetrySnapshot, snapshot);
        ScheduleTelemetryDispatch();
    }

    private void ScheduleTelemetryDispatch()
    {
        if (Interlocked.Exchange(ref _telemetryDispatchPending, 1) != 0)
            return;

        Dispatcher.UIThread.Post(() =>
        {
            var latest = Interlocked.Exchange(ref _pendingTelemetrySnapshot, null);
            Interlocked.Exchange(ref _telemetryDispatchPending, 0);

            if (latest != null)
            {
                UpdateShipStateIcons(latest);
                HandleVehicleProfileDetection(latest);
                RenderCommandBridge(latest, force: false);
            }

            // Close the race where a new snapshot arrived while the dispatcher callback was running.
            if (Volatile.Read(ref _pendingTelemetrySnapshot) != null)
                ScheduleTelemetryDispatch();
        });
    }

    // These are transient render overrides, never profile edits. Only explicit values from a live
    // telemetry snapshot are allowed to change an icon; unknown/offline data restores profile art.
    private void UpdateShipStateIcons(StarCitizenTelemetrySnapshot snapshot)
    {
        bool liveShipProfile =
            string.Equals(_profileService.GetActiveProfile().Id, "star-citizen-cockpit", StringComparison.OrdinalIgnoreCase) &&
            snapshot.Status == StarCitizenTelemetryStatus.Live;

        // Clear stale overrides when leaving Ship Controls or losing the live telemetry stream.
        // While live, update only changed keys so repeated telemetry frames do not flash the icons.
        if (!liveShipProfile)
        {
            foreach (var key in Keys)
            {
                if (key.TelemetryImagePath == null) continue;
                key.TelemetryImagePath = null;
                RenderKeyVisual(key, sendToHardware: true);
            }
            return;
        }

        foreach (string label in new[] { "LANDING", "VTOL", "NAV MODE", "ENGINES", "SHIELDS" })
            SetTelemetryIcon(label, StarCitizenKeyIconResolver.Resolve(label, snapshot));
    }

    private void SetTelemetryIcon(string keyLabel, string? imagePath)
    {
        foreach (var key in Keys)
        {
            if (!StarCitizenKeyIconResolver.MatchesControlLabel(keyLabel, key.CustomSubtitle, key.ActionParameter))
                continue;
            if (string.Equals(key.TelemetryImagePath, imagePath, StringComparison.Ordinal)) return;
            key.TelemetryImagePath = imagePath;
            RenderKeyVisual(key, sendToHardware: true);
            return;
        }
    }

    private void HandleVehicleProfileDetection(StarCitizenTelemetrySnapshot snapshot)
    {
        if (_starCitizenProfiles?.IsStarCitizenForeground != true)
        {
            _profileSelectorPreviewIndex = -1;
            _lastDetectedVehicleIdentity = "";
            return;
        }
        if (snapshot.Status != StarCitizenTelemetryStatus.Live)
        {
            _lastDetectedVehicleIdentity = "";
            return;
        }

        string identity = $"{snapshot.ShipName}|{snapshot.ShipClass}";
        if (string.IsNullOrWhiteSpace(snapshot.ShipName) && string.IsNullOrWhiteSpace(snapshot.ShipClass))
            return;
        if (string.Equals(identity, _lastDetectedVehicleIdentity, StringComparison.OrdinalIgnoreCase))
            return;

        _lastDetectedVehicleIdentity = identity;
        if (_profileSelectorPreviewIndex >= 0) return;

        if (!_starCitizenProfiles!.TryResolveVehicleProfile(snapshot, _profileService.GetAllProfiles(), out string profileId))
            return;

        var target = _profileService.GetAllProfiles()
            .FirstOrDefault(p => string.Equals(p.Id, profileId, StringComparison.OrdinalIgnoreCase));
        if (target == null) return;
        if (string.Equals(_profileService.GetActiveProfile().Id, target.Id, StringComparison.OrdinalIgnoreCase))
        {
            // A different ship/vehicle can share the same broad profile category. Restore
            // that exact vehicle's saved job/station instead of carrying the previous one over.
            LoadStarCitizenRoleSelection(target.Id);
            RenderCommandBridge(snapshot, force: true);
            return;
        }

        _profileService.SetActiveProfile(target.Id, persist: false);
        _starCitizenProfiles.RecordManualProfileSelection(target.Id);
        ApplyProfile(target, saveCurrent: false);
    }

    private void CycleStarCitizenProfilePreview(int delta)
    {
        if (delta == 0) return;
        if (_roleSelectorPreviewActive) CancelRoleSelectorPreview();
        var order = StarCitizenProfileCoordinator.SelectableProfileIds;
        var available = _profileService.GetAllProfiles()
            .Where(p => order.Contains(p.Id, StringComparer.OrdinalIgnoreCase))
            .OrderBy(p => Array.FindIndex(order.ToArray(),
                id => string.Equals(id, p.Id, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        if (available.Count == 0) return;

        if (_profileSelectorPreviewIndex < 0)
        {
            string activeId = _profileService.GetActiveProfile()?.Id ?? string.Empty;
            _profileSelectorPreviewIndex = available.FindIndex(p =>
                string.Equals(p.Id, activeId, StringComparison.OrdinalIgnoreCase));
            if (_profileSelectorPreviewIndex < 0) _profileSelectorPreviewIndex = 0;
        }

        int offset = delta % available.Count;
        _profileSelectorPreviewIndex = (_profileSelectorPreviewIndex + offset + available.Count) % available.Count;
        RenderStarCitizenProfilePreview(available[_profileSelectorPreviewIndex], _profileSelectorPreviewIndex, available.Count);
    }

    private void LoadStarCitizenRoleSelection(string profileId)
    {
        CancelRoleSelectorPreview();
        var snapshot = _starCitizenTelemetry?.Latest;
        string vehicleIdentity = snapshot?.Status == StarCitizenTelemetryStatus.Live
            ? (!string.IsNullOrWhiteSpace(snapshot.ShipClass) ? snapshot.ShipClass : snapshot.ShipName ?? "")
            : "";
        RoleSelection.SelectVehicle(profileId, vehicleIdentity);
        UpdateCommandBridgeModeForRole();
        ApplyRoleFaderConfiguration();
    }

    private bool PreviewStarCitizenJob(int delta)
    {
        if (_profileSelectorPreviewIndex >= 0) return false;
        var job = RoleSelection.PreviewJob(delta);
        if (job == null) return false;
        var activeJob = RoleSelection.ActiveJob?.Name ?? "—";
        var activeStation = RoleSelection.ActiveStation?.Name ?? "—";
        RenderRoleSelectorPreview("JOB", activeJob, activeStation, job.Name,
            RoleSelection.PendingJobIndex, RoleSelection.AvailableJobs.Count, job.RequiresManualVerification);
        return true;
    }

    private bool PreviewStarCitizenStation(int delta)
    {
        if (_profileSelectorPreviewIndex >= 0) return false;
        var station = RoleSelection.PreviewStation(delta);
        if (station == null) return false;
        var job = RoleSelection.ActiveJob;
        if (job == null) return false;
        RenderRoleSelectorPreview("STATION", job.Name, RoleSelection.ActiveStation?.Name ?? "—",
            station.Name, RoleSelection.PendingStationIndex, job.Stations.Count, job.RequiresManualVerification);
        return true;
    }

    private void ConfirmStarCitizenJob()
    {
        if (!RoleSelection.ConfirmJob()) return;
        _profileService.SaveAppSettings(_profileService.GetAppSettings());
        UpdateCommandBridgeModeForRole();
        ApplyRoleFaderConfiguration();
        var job = RoleSelection.ActiveJob;
        var station = RoleSelection.ActiveStation;
        if (job == null || station == null) return;
        RenderRoleSelectorConfirmation("JOB", job.Name, station.Name, job.RequiresManualVerification);
    }

    private void ConfirmStarCitizenStation()
    {
        if (!RoleSelection.ConfirmStation()) return;
        _profileService.SaveAppSettings(_profileService.GetAppSettings());
        UpdateCommandBridgeModeForRole();
        ApplyRoleFaderConfiguration();
        var job = RoleSelection.ActiveJob;
        var station = RoleSelection.ActiveStation;
        if (job == null || station == null) return;
        RenderRoleSelectorConfirmation("STATION", job.Name, station.Name, job.RequiresManualVerification);
    }

    private void RenderRoleSelectorPreview(string selector, string activeJob, string activeStation,
        string pendingValue, int index, int total, bool manualVerification)
    {
        _roleSelectorPreviewActive = true;
        var profile = _profileService.GetActiveProfile();
        if (IsDialConnected)
        {
            try
            {
                var jpeg = ButtonImageRenderer.RenderRoleSelectorDial(selector, activeJob, activeStation,
                    pendingValue, index, total, profile.LedColorHex, manualVerification, confirmed: false);
                _ = _deviceService.SetDialImageAsync(jpeg);
            }
            catch (Exception ex) { Debug.WriteLine($"[RoleSelector] Preview render failed: {ex.Message}"); }
        }
        ScheduleRoleSelectorTimeout(TimeSpan.FromSeconds(5), cancelPending: true);
    }

    private void RenderRoleSelectorConfirmation(string selector, string activeJob, string activeStation, bool manualVerification)
    {
        _roleSelectorPreviewActive = true;
        var profile = _profileService.GetActiveProfile();
        if (IsDialConnected)
        {
            try
            {
                var value = selector == "JOB" ? activeJob : activeStation;
                var jpeg = ButtonImageRenderer.RenderRoleSelectorDial(selector, activeJob, activeStation,
                    value, 0, 1, profile.LedColorHex, manualVerification, confirmed: true);
                _ = _deviceService.SetDialImageAsync(jpeg);
            }
            catch (Exception ex) { Debug.WriteLine($"[RoleSelector] Confirmation render failed: {ex.Message}"); }
        }
        ScheduleRoleSelectorTimeout(TimeSpan.FromMilliseconds(850), cancelPending: false);
    }

    private void ScheduleRoleSelectorTimeout(TimeSpan delay, bool cancelPending)
    {
        if (_roleSelectorPreviewTimer == null)
        {
            _roleSelectorPreviewTimer = new DispatcherTimer();
            _roleSelectorPreviewTimer.Tick += OnRoleSelectorPreviewTimeout;
        }
        _roleSelectorPreviewTimer.Stop();
        _cancelRoleSelectionOnTimeout = cancelPending;
        _roleSelectorPreviewTimer.Interval = delay;
        _roleSelectorPreviewTimer.Start();
    }

    private void OnRoleSelectorPreviewTimeout(object? sender, EventArgs e)
    {
        _roleSelectorPreviewTimer?.Stop();
        if (_cancelRoleSelectionOnTimeout) RoleSelection.CancelPreview();
        _roleSelectorPreviewActive = false;
        RenderCommandBridge(_starCitizenTelemetry?.Latest ?? StarCitizenTelemetrySnapshot.Unavailable(), force: true);
    }

    private void CancelRoleSelectorPreview()
    {
        _roleSelectorPreviewTimer?.Stop();
        if (_starCitizenRoleSelection != null) _starCitizenRoleSelection.CancelPreview();
        _roleSelectorPreviewActive = false;
    }

    private void ApplyRoleFaderConfiguration()
    {
        var profile = _profileService.GetActiveProfile();
        var job = RoleSelection.ActiveJob;
        var station = RoleSelection.ActiveStation;
        var labels = StarCitizenRoleFaderCatalog.GetFunctionLabels(job?.Id, station?.Id);
        bool disablePilotTargets = string.Equals(profile.Id, StarCitizenProfileCoordinator.ShipProfileId, StringComparison.OrdinalIgnoreCase)
            && !string.Equals(job?.Id, "pilot", StringComparison.OrdinalIgnoreCase);

        bool wasApplyingProfile = _isApplyingProfile;
        _isApplyingProfile = true;
        try
        {
            for (int i = 0; i < Sliders.Count; i++)
            {
                var slider = Sliders[i];
                if (disablePilotTargets)
                {
                    slider.SetTarget(AudioTargetType.None, "", "UNASSIGNED");
                }
                else if (i < profile.Sliders.Count)
                {
                    var configured = profile.Sliders[i];
                    slider.SetTarget(configured.TargetType, configured.TargetProcessName, configured.DisplayTarget);
                }

                string candidate = i < labels.Count ? labels[i] : "";
                slider.RoleFunctionLabel = candidate;
            }
        }
        finally
        {
            _isApplyingProfile = wasApplyingProfile;
        }
        ResetStarCitizenFaderPickupStates();
    }

    private void UpdateCommandBridgeModeForRole()
    {
        string jobId = RoleSelection.ActiveJob?.Id ?? "";
        string stationId = RoleSelection.ActiveStation?.Id ?? "";
        string mode = jobId switch
        {
            "engineering" => "ENGINEERING",
            "turret-gunner" or "bombardier" => "COMBAT",
            "copilot-systems" => "NAVIGATION",
            "electronic-warfare" or "salvage-operator" => "TACTICAL",
            "mining-operator" or "cargo-operator" or "medical-operator" or "driver" or "power-suit-operator" or "on-foot" => "GROUND",
            _ => "FLIGHT"
        };
        if (jobId == "salvage-operator" && stationId == "salvage-remote-turret")
            mode = "COMBAT";
        int index = Array.FindIndex(_commandBridgeModes, x => string.Equals(x, mode, StringComparison.OrdinalIgnoreCase));
        if (index >= 0) _commandBridgeModeIndex = index;
    }

    private void RenderStarCitizenProfilePreview(ProfileModel profile, int index, int total)
    {
        if (!IsDialConnected) return;
        try
        {
            var jpeg = ButtonImageRenderer.RenderProfileSelectorDial(profile.Name, profile.Id, index, total, profile.LedColorHex);
            _ = _deviceService.SetDialImageAsync(jpeg);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[ProfileSelector] Dial render failed: {ex.Message}");
        }
    }

    private bool TrySelectStarCitizenProfilePreview()
    {
        if (_profileSelectorPreviewIndex < 0) return false;
        var order = StarCitizenProfileCoordinator.SelectableProfileIds;
        var available = _profileService.GetAllProfiles()
            .Where(p => order.Contains(p.Id, StringComparer.OrdinalIgnoreCase))
            .OrderBy(p => Array.FindIndex(order.ToArray(),
                id => string.Equals(id, p.Id, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        if (_profileSelectorPreviewIndex >= available.Count)
        {
            _profileSelectorPreviewIndex = -1;
            return false;
        }

        var selected = available[_profileSelectorPreviewIndex];
        _profileSelectorPreviewIndex = -1;
        _profileService.SetActiveProfile(selected.Id, persist: false);
        _starCitizenProfiles?.RecordManualProfileSelection(selected.Id);
        var latest = _starCitizenTelemetry?.Latest ?? StarCitizenTelemetrySnapshot.Unavailable();
        _lastDetectedVehicleIdentity = $"{latest.ShipName}|{latest.ShipClass}";
        ApplyProfile(selected, saveCurrent: false);
        RenderCommandBridge(latest, force: true);
        return true;
    }

    private void CycleCommandBridgeMode(int direction)
    {
        if (direction == 0) return;
        _commandBridgeModeIndex = (_commandBridgeModeIndex + Math.Sign(direction) + _commandBridgeModes.Length) % _commandBridgeModes.Length;
        RenderCommandBridge(_starCitizenTelemetry?.Latest ?? StarCitizenTelemetrySnapshot.Unavailable(), force: true);
    }

    private void RenderCommandBridge(StarCitizenTelemetrySnapshot snapshot, bool force)
    {
        if (_profileSelectorPreviewIndex >= 0 || _roleSelectorPreviewActive || !IsDialConnected || !string.Equals(Dial?.DisplayWidget, "CommandBridge", StringComparison.OrdinalIgnoreCase))
            return;

        var now = DateTimeOffset.UtcNow;
        if (!force && now - _lastCommandBridgeRender < TimeSpan.FromMilliseconds(250))
            return;

        _lastCommandBridgeRender = now;
        try
        {
            var jpeg = ButtonImageRenderer.RenderCommandBridgeDial(
                snapshot,
                _commandBridgeModes[_commandBridgeModeIndex],
                RoleSelection.ActiveJob?.Name,
                RoleSelection.ActiveStation?.Name,
                _profileService.GetActiveProfile().LedColorHex);
            _ = _deviceService.SetDialImageAsync(jpeg);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[CommandBridge] Dial render failed: {ex.Message}");
        }
    }
}
