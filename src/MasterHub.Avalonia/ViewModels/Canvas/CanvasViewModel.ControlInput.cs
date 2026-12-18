using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MasterHub.Avalonia.Services;
using MasterHub.Core.Actions;
using MasterHub.Core.Audio;
using MasterHub.Core.Integrations.Discord;
using MasterHub.Core.Integrations.HomeAssistant;
using MasterHub.Core.Integrations.Obs;
using MasterHub.Core.Integrations.Streamlabs;
using MasterHub.Core.Integrations.StreamDeck;
using MasterHub.Core.Integrations.Teams;
using MasterHub.Core.Integrations.Kick;
using MasterHub.Core.Integrations.JetKvm;
using MasterHub.Core.Integrations.Spotify;
using MasterHub.Core.Integrations.Vlc;
using MasterHub.Core.Integrations.Voicemod;
using MasterHub.Core.Integrations.Twitch;
using MasterHub.Core.Integrations.YouTube;
using MasterHub.Core.Media;
using MasterHub.Core.Models;
using MasterHub.Core.Monitoring;
using MasterHub.Core.Profiles;
using MasterHub.Core.Razer;
using MasterHub.Core.Rendering;
using MasterHub.Core.SystemControl;
using MasterHub.Core.StarCitizen;
using MasterHub.Core.Wooting;
using MasterHub.Core.Localization;

namespace MasterHub.Avalonia.ViewModels.Canvas;

public partial class CanvasViewModel
{
    // Five Star Citizen faders use ten relative detents. OFF disengages output;
    // re-engagement establishes a fresh pickup baseline before any game input is sent.
    private readonly StarCitizenFaderPickupState[] _starCitizenFaderPickup =
    {
        new(), new(), new(), new(), new()
    };
    private readonly bool[] _starCitizenFaderWasForeground = new bool[5];

    private void ResetStarCitizenFaderPickupStates()
    {
        foreach (var state in _starCitizenFaderPickup) state.Reset();
        for (int i = 0; i < _starCitizenFaderWasForeground.Length; i++)
            _starCitizenFaderWasForeground[i] = false;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    private static bool IsStarCitizenForeground()
    {
        try
        {
            IntPtr window = GetForegroundWindow();
            if (window == IntPtr.Zero) return false;
            GetWindowThreadProcessId(window, out uint processId);
            if (processId == 0) return false;
            using var process = Process.GetProcessById((int)processId);
            return string.Equals(process.ProcessName, "StarCitizen", StringComparison.OrdinalIgnoreCase);
        }
        catch { return false; }
    }

    private void HandleStarCitizenFader(SliderItemViewModel slider, int percent)
    {
        if (slider.Index < 0 || slider.Index >= _starCitizenFaderPickup.Length) return;
        string[] parts = slider.TargetProcessName.Split('|');
        if (parts.Length != 4 || !parts[0].Equals("SC", StringComparison.OrdinalIgnoreCase)) return;

        var pickup = _starCitizenFaderPickup[slider.Index];
        if (!IsStarCitizenForeground())
        {
            pickup.Reset();
            pickup.Observe(percent);
            _starCitizenFaderWasForeground[slider.Index] = false;
            return;
        }

        // The first sample after entering the game is pickup only. Movement while the game
        // was unfocused can never become a burst of queued game inputs on refocus.
        if (!_starCitizenFaderWasForeground[slider.Index])
        {
            pickup.Reset();
            pickup.Observe(percent);
            _starCitizenFaderWasForeground[slider.Index] = true;
            return;
        }

        int? stepDelta = pickup.Observe(percent);
        if (!stepDelta.HasValue || stepDelta.Value == 0) return;

        string hotkey = stepDelta.Value > 0 ? parts[2] : parts[3];
        int count = Math.Abs(stepDelta.Value);
        for (int i = 0; i < count; i++)
        {
            // Wheel-based Star Citizen controls (optic zoom and on-foot movement speed) are
            // real mouse-wheel events, not keyboard shortcuts. Only emit them while the game
            // is foreground, under the same gate as game scan-code hotkeys.
            if (hotkey.EndsWith("+WheelUp", StringComparison.OrdinalIgnoreCase))
                _systemControl.ScrollVerticalModified(1, hotkey[..^"+WheelUp".Length]);
            else if (hotkey.EndsWith("+WheelDown", StringComparison.OrdinalIgnoreCase))
                _systemControl.ScrollVerticalModified(-1, hotkey[..^"+WheelDown".Length]);
            else if (hotkey.Equals("WheelUp", StringComparison.OrdinalIgnoreCase))
                _systemControl.ScrollVertical(1);
            else if (hotkey.Equals("WheelDown", StringComparison.OrdinalIgnoreCase))
                _systemControl.ScrollVertical(-1);
            else
                // Scan-code mode is required by games that read keyboard input directly.
                _systemControl.SendHotkey(hotkey, HotkeySendMode.ForGames, 50);
        }
    }

    internal void OnSliderValueChanged(int sliderIndex, byte raw, int percent)
    {
        if (sliderIndex < 0 || sliderIndex >= Sliders.Count) return;

        var slider = Sliders[sliderIndex];
        int prevPercent = slider.Percent;
        slider.RawValue = raw;
        slider.Percent = percent;

        // Absolutnie NIE dotykaj audio Windows podczas startu programu i inicjalizacji urządzeń
        if (_suppressAudioOnStartup) return;

        // T-08: with a draft on the deck a fader must not move the real volume
        if (slider.TargetType != AudioTargetType.None && Math.Abs(percent - prevPercent) >= 1 && BlockedByDryRun(slider.TargetType.ToString())) return;

        // Jeśli suwak nie ma przypisanego celu audio, nie rób nic
        if (slider.TargetType == AudioTargetType.None) return;

        // Ogranicz drobne drgania (jitter)
        if (Math.Abs(percent - prevPercent) < 1) return;

        try
        {
            float vol = Math.Clamp(percent / 100.0f, 0.0f, 1.0f);
            switch (slider.TargetType)
            {
                case AudioTargetType.MasterPlayback:
                    if (_volumeOsd != null) _ = _volumeOsd.Request(vol);   // T-17 g: with the Windows volume popup
                    else _audioService.SetMasterPlaybackVolume(vol);
                    break;
                case AudioTargetType.ForegroundApp:
                    if (ForegroundProcessName() is { } frontApp) _audioService.SetProcessVolume(frontApp, vol);   // T-17 d
                    break;
                case AudioTargetType.EverythingElse:
                    SetEverythingElseVolume(vol);   // T-17 h
                    break;
                case AudioTargetType.MasterRecording:
                    _audioService.SetMasterRecordingVolume(vol);
                    break;
                case AudioTargetType.Process:
                    if (slider.TargetProcessName.StartsWith("SC|", StringComparison.OrdinalIgnoreCase))
                    {
                        HandleStarCitizenFader(slider, percent);
                    }
                    else if (!string.IsNullOrWhiteSpace(slider.TargetProcessName))
                    {
                        _audioService.SetProcessVolume(slider.TargetProcessName, vol);
                    }
                    break;
                case AudioTargetType.HomeAssistantLight:
                    if (!string.IsNullOrWhiteSpace(slider.TargetProcessName) && _homeAssistantService != null)
                    {
                        byte brightness = (byte)Math.Clamp((int)Math.Round((percent / 100.0) * 255.0), 0, 255);
                        _ = _homeAssistantService.SetLightBrightnessAsync(slider.TargetProcessName, brightness);
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[CanvasViewModel] Błąd regulacji głośności: {ex.Message}");
        }
    }

    private void ExecuteRollerAction(RollerActionType action, int direction)
    {
        if (action != RollerActionType.None && BlockedByDryRun(action.ToString())) return;
        if (TryExecuteSmallRollerAction(action, direction)) return;   // T-17: brightness, program volume, seek

        switch (action)
        {
            case RollerActionType.MasterVolume:
                int steps = Math.Abs(direction);
                for (int s = 0; s < steps; s++)
                {
                    if (direction > 0) _systemControl.VolumeUp();
                    else _systemControl.VolumeDown();
                }
                break;
            case RollerActionType.ScrollVertical:
                _systemControl.ScrollVertical(direction * 3);
                break;
            case RollerActionType.ScrollHorizontal:
                _systemControl.ScrollHorizontal(direction * 3);
                break;
            case RollerActionType.MediaTrack:
                if (direction > 0) _systemControl.NextTrack();
                else _systemControl.PreviousTrack();
                break;
            case RollerActionType.RazerDpiCycle:
                _razerService.CycleDpi(direction);
                break;
            case RollerActionType.RazerProfileCycle:
                _razerService.CycleProfile(direction);
                break;
            case RollerActionType.RazerPollingRateCycle:
                _razerService.CyclePollingRate(direction);
                break;
            case RollerActionType.WootingProfileCycle:
                if (direction > 0) _wootingService.CycleProfileNext();
                else _wootingService.CycleProfile(-1);
                break;
            case RollerActionType.HomeAssistantLightBrightness:
                if (_homeAssistantService != null)
                {
                    _ = _homeAssistantService.AdjustLightBrightnessAsync(null, direction * 15);
                }
                break;
            case RollerActionType.None:
            default:
                break;
        }
    }

    private void OnRollerRotated(int rollerIndex, int direction)
    {
        if (rollerIndex >= 0 && rollerIndex < Rollers.Count)
        {
            var roller = Rollers[rollerIndex];
            roller.Steps += direction;
            roller.LastDirection = direction > 0 ? "Góra ▲" : "Dół ▼";
            ExecuteRollerAction(roller.AssignedAction, direction);
        }
    }

    internal void OnKnobRotated(int knobIndex, int delta)
    {
        if (knobIndex >= 0 && knobIndex < Knobs.Count)
        {
            var knob = Knobs[knobIndex];
            knob.Steps += delta;
            knob.LastDirection = delta > 0 ? "CW ▶" : "CCW ◀";
            knob.IsActivityActive = true;

            // In Star Citizen, knob 1 previews jobs and knob 2 previews stations.
            // The main dial remains the vehicle selector; knob 3 is deliberately not
            // assigned any of the continuous functions reserved for the five faders.
            if (IsStarCitizenRoleSelectorContextActive)
            {
                if (knobIndex == 0 && PreviewStarCitizenJob(delta)) return;
                if (knobIndex == 1 && PreviewStarCitizenStation(delta)) return;
            }

            ExecuteRollerAction(EffectiveRotateAction(knob.RotateAction, knob.RotateModes, knob.ModeIndex), delta);
        }
    }

    internal void OnKnobPressed(int knobIndex, bool isPressed)
    {
        if (knobIndex >= 0 && knobIndex < Knobs.Count)
        {
            var knob = Knobs[knobIndex];
            knob.IsPressed = isPressed;

            if (IsStarCitizenRoleSelectorContextActive && knobIndex is 0 or 1)
            {
                if (isPressed)
                {
                    if (knobIndex == 0) ConfirmStarCitizenJob();
                    else ConfirmStarCitizenStation();
                }
                return;
            }

            if (isPressed && knob.RotateAction == RollerActionType.Modes)
            {
                knob.ModeIndex = NextMode(knob.RotateModes, knob.ModeIndex);   // T-17 i: a press moves to the next mode
                return;
            }
            if (isPressed && knob.PressAction != DeckActionType.None)
            {
                _virtualActionKey.AssignedAction = knob.PressAction;
                _virtualActionKey.ActionParameter = knob.PressActionParameter;
                ExecuteKeyAction(_virtualActionKey);
            }
        }
    }

    internal void OnDialRotated(int delta)
    {
        if (Dial != null)
        {
            Dial.Steps += delta;
            Dial.LastDirection = delta > 0 ? "CW ▶" : "CCW ◀";
            Dial.IsActivityActive = true;
            if (_starCitizenProfiles?.IsStarCitizenForeground == true)
            {
                if (_roleSelectorPreviewActive) CancelRoleSelectorPreview();
                CycleStarCitizenProfilePreview(delta);
                return;
            }
            if (string.Equals(Dial.DisplayWidget, "CommandBridge", StringComparison.OrdinalIgnoreCase))
            {
                CycleCommandBridgeMode(delta);
                return;
            }
            ExecuteRollerAction(EffectiveRotateAction(Dial.RotateAction, Dial.RotateModes, Dial.ModeIndex), delta);
        }
    }

    internal void OnDialPressed(bool isPressed)
    {
        if (Dial != null)
        {
            Dial.IsPressed = isPressed;
            if (isPressed && _starCitizenProfiles?.IsStarCitizenForeground == true)
            {
                if (_roleSelectorPreviewActive)
                {
                    CancelRoleSelectorPreview();
                    RenderCommandBridge(_starCitizenTelemetry?.Latest ?? StarCitizenTelemetrySnapshot.Unavailable(), force: true);
                    return;
                }
                if (TrySelectStarCitizenProfilePreview()) return;
                // With no profile preview pending, a press advances the Command Bridge page.
                CycleCommandBridgeMode(1);
                return;
            }
            if (isPressed && Dial.RotateAction == RollerActionType.Modes)
            {
                Dial.ModeIndex = NextMode(Dial.RotateModes, Dial.ModeIndex);
                return;
            }
            if (isPressed && Dial.PressAction != DeckActionType.None)
            {
                _virtualActionKey.AssignedAction = Dial.PressAction;
                _virtualActionKey.ActionParameter = Dial.PressActionParameter;
                ExecuteKeyAction(_virtualActionKey);
            }
        }
    }
}
