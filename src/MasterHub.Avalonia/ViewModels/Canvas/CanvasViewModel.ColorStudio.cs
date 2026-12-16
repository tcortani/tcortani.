using System;
using System.Globalization;
using Avalonia.Media;

namespace MasterHub.Avalonia.ViewModels.Canvas;

public partial class CanvasViewModel
{
    /// <summary>The profile currently displayed by the canvas, used by profile-aware editors.</summary>
    public string? LoadedProfileId => _loadedProfileId;

    /// <summary>Reads a colour for a module target in the current canvas view.</summary>
    public string GetColorStudioTargetColor(string targetId)
    {
        if (string.IsNullOrWhiteSpace(targetId)) return "#000000";
        if (targetId == "base") return BaseStation.ColorHex;
        if (targetId == "dial") return Dial?.ColorHex ?? "#000000";

        var parts = targetId.Split(':');
        if (parts.Length != 2 || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int index))
            return "#000000";

        return parts[0] switch
        {
            "key" when index >= 0 && index < Keys.Count => Keys[index].BackgroundColorHex,
            "slider" when index >= 0 && index < Sliders.Count => Sliders[index].ColorHex,
            "roller" when index >= 0 && index < Rollers.Count => Rollers[index].ColorHex,
            "knob" when index >= 0 && index < Knobs.Count => Knobs[index].ColorHex,
            _ => "#000000"
        };
    }

    /// <summary>Changes only the selected module's colour; assignments, labels, icons and actions are untouched.</summary>
    public bool SetColorStudioTargetColor(string targetId, string colorHex)
    {
        if (string.IsNullOrWhiteSpace(targetId) || !Color.TryParse(colorHex, out var color))
            return false;

        string normalized = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        if (targetId == "base")
        {
            BaseStation.ColorHex = normalized;
            ScheduleAutoSave();
            return true;
        }
        if (targetId == "dial" && Dial != null)
        {
            Dial.ColorHex = normalized;
            ScheduleAutoSave();
            return true;
        }

        var parts = targetId.Split(':');
        if (parts.Length != 2 || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int index))
            return false;

        switch (parts[0])
        {
            case "key" when index >= 0 && index < Keys.Count:
                Keys[index].BackgroundColorHex = normalized;
                RenderKeyVisual(Keys[index], sendToHardware: true);
                ScheduleAutoSave();
                return true;
            case "slider" when index >= 0 && index < Sliders.Count:
                Sliders[index].ColorHex = normalized;
                ScheduleAutoSave();
                return true;
            case "roller" when index >= 0 && index < Rollers.Count:
                Rollers[index].ColorHex = normalized;
                ScheduleAutoSave();
                return true;
            case "knob" when index >= 0 && index < Knobs.Count:
                Knobs[index].ColorHex = normalized;
                ScheduleAutoSave();
                return true;
            default:
                return false;
        }
    }
}
