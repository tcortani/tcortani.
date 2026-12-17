using System;
using System.Diagnostics;
using System.Linq;
using System.ComponentModel;
using System.Threading;
using Avalonia.Threading;
using MasterHub.Core.Rendering;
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

    private void OnCommandBridgeDialPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.PropertyName) && e.PropertyName != nameof(DialItemViewModel.DisplayWidget)) return;
        Dispatcher.UIThread.Post(() =>
        {
            if (!string.Equals(Dial?.DisplayWidget, "CommandBridge", StringComparison.OrdinalIgnoreCase))
                _profileSelectorPreviewIndex = -1;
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
            if (!string.Equals(key.CustomSubtitle?.Trim(), keyLabel, StringComparison.OrdinalIgnoreCase))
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
        if (target == null || string.Equals(_profileService.GetActiveProfile().Id, target.Id, StringComparison.OrdinalIgnoreCase))
            return;

        _profileService.SetActiveProfile(target.Id, persist: false);
        _starCitizenProfiles.RecordManualProfileSelection(target.Id);
        ApplyProfile(target, saveCurrent: false);
    }

    private void CycleStarCitizenProfilePreview(int delta)
    {
        if (delta == 0) return;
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

    private void RenderStarCitizenProfilePreview(ProfileModel profile, int index, int total)
    {
        if (!IsDialConnected) return;
        try
        {
            var jpeg = ButtonImageRenderer.RenderProfileSelectorDial(profile.Name, profile.Id, index, total);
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
        if (_profileSelectorPreviewIndex >= 0 || !IsDialConnected || !string.Equals(Dial?.DisplayWidget, "CommandBridge", StringComparison.OrdinalIgnoreCase))
            return;

        var now = DateTimeOffset.UtcNow;
        if (!force && now - _lastCommandBridgeRender < TimeSpan.FromMilliseconds(250))
            return;

        _lastCommandBridgeRender = now;
        try
        {
            var jpeg = ButtonImageRenderer.RenderCommandBridgeDial(snapshot, _commandBridgeModes[_commandBridgeModeIndex]);
            _ = _deviceService.SetDialImageAsync(jpeg);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[CommandBridge] Dial render failed: {ex.Message}");
        }
    }
}
