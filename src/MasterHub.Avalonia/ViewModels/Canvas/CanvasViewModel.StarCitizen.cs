using System;
using System.Diagnostics;
using System.ComponentModel;
using Avalonia.Threading;
using MasterHub.Core.Models;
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
            ApplyStarCitizenLiveKeyIcons(snapshot);
            RenderCommandBridge(snapshot, force: false);
        });
    }

    private void ApplyStarCitizenLiveKeyIcons(StarCitizenTelemetrySnapshot snapshot)
    {
        foreach (var key in Keys)
        {
            string? icon = key.StateMode == KeyStateMode.LiveFeedback &&
                key.ImagePath.StartsWith("lucide:", StringComparison.OrdinalIgnoreCase)
                    ? StarCitizenKeyIconResolver.Resolve(key.CustomSubtitle, snapshot)
                    : null;

            if (string.Equals(key.LiveImagePath, icon, StringComparison.Ordinal)) continue;
            key.LiveImagePath = icon;
            RenderKeyVisual(key, sendToHardware: true);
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
