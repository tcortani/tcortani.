using System;
using System.Diagnostics;
using System.ComponentModel;
using System.Threading;
using Avalonia.Threading;
using MasterHub.Core.Rendering;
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

    private void OnCommandBridgeDialPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.PropertyName) && e.PropertyName != nameof(DialItemViewModel.DisplayWidget)) return;
        Dispatcher.UIThread.Post(() => RenderCommandBridge(_starCitizenTelemetry?.Latest ?? StarCitizenTelemetrySnapshot.Unavailable(), force: true));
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

        SetTelemetryIcon("LANDING", snapshot.GearDeployed switch
        {
            true => "lucide:plane-landing",
            false => "lucide:plane-takeoff",
            _ => null
        });
        SetTelemetryIcon("VTOL", snapshot.VtolDeployed switch
        {
            true => "lucide:plane-takeoff",
            false => "lucide:plane",
            _ => null
        });
        SetTelemetryIcon("NAV MODE", snapshot.MasterMode switch
        {
            "NAV" => "lucide:navigation",
            "SCM" => "lucide:crosshair",
            _ => null
        });
        SetTelemetryIcon("ENGINES", snapshot.EnginesOnline switch
        {
            true => "lucide:gauge",
            false => "lucide:power",
            _ => null
        });
        SetTelemetryIcon("SHIELDS", snapshot.ShieldsOnline switch
        {
            true => "lucide:shield-check",
            false => "lucide:shield-off",
            _ => null
        });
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

    private void CycleCommandBridgeMode(int direction)
    {
        if (direction == 0) return;
        _commandBridgeModeIndex = (_commandBridgeModeIndex + Math.Sign(direction) + _commandBridgeModes.Length) % _commandBridgeModes.Length;
        RenderCommandBridge(_starCitizenTelemetry?.Latest ?? StarCitizenTelemetrySnapshot.Unavailable(), force: true);
    }

    private void RenderCommandBridge(StarCitizenTelemetrySnapshot snapshot, bool force)
    {
        if (!IsDialConnected || !string.Equals(Dial?.DisplayWidget, "CommandBridge", StringComparison.OrdinalIgnoreCase))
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
