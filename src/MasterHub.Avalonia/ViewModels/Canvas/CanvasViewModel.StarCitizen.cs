using System;
using System.Diagnostics;
using System.ComponentModel;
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

    private void OnCommandBridgeDialPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.PropertyName) && e.PropertyName != nameof(DialItemViewModel.DisplayWidget)) return;
        Dispatcher.UIThread.Post(() => RenderCommandBridge(_starCitizenTelemetry?.Latest ?? StarCitizenTelemetrySnapshot.Unavailable(), force: true));
    }

    private void OnStarCitizenTelemetryUpdated(StarCitizenTelemetrySnapshot snapshot)
    {
        Dispatcher.UIThread.Post(() =>
        {
            UpdateShipStateIcons(snapshot);
            RenderCommandBridge(snapshot, force: false);
        });
    }

    // Only use explicit, live telemetry booleans. Unknown/offline values restore the profile artwork.
    // This is a transient render override: it never changes the saved key assignment or the button layout.
    private void UpdateShipStateIcons(StarCitizenTelemetrySnapshot snapshot)
    {
        bool shipProfile = string.Equals(_profileService.GetActiveProfile().Id, "star-citizen-cockpit", StringComparison.OrdinalIgnoreCase);
        string? gearIcon = shipProfile && snapshot.Status == StarCitizenTelemetryStatus.Live
            ? snapshot.GearDeployed switch { true => "lucide:plane-landing", false => "lucide:plane-takeoff", _ => null }
            : null;
        string? vtolIcon = shipProfile && snapshot.Status == StarCitizenTelemetryStatus.Live
            ? snapshot.VtolDeployed switch { true => "lucide:plane-takeoff", false => "lucide:plane", _ => null }
            : null;

        SetTelemetryIcon(4, gearIcon);
        SetTelemetryIcon(5, vtolIcon);
    }

    private void SetTelemetryIcon(int keyIndex, string? imagePath)
    {
        if (keyIndex < 0 || keyIndex >= Keys.Count) return;
        var key = Keys[keyIndex];
        if (string.Equals(key.TelemetryImagePath, imagePath, StringComparison.Ordinal)) return;
        key.TelemetryImagePath = imagePath;
        RenderKeyVisual(key, sendToHardware: true);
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
