using System;
using System.Collections.Generic;
using System.Linq;

namespace MasterHub.Core.Profiles;

/// <summary>A named, profile-local snapshot of every configurable module colour.</summary>
public sealed class ProfileColorSchemeModel
{
    public string Name { get; set; } = "";
    public Dictionary<string, string> Colors { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

/// <summary>Built-in Star Citizen palettes and lossless custom colour snapshots.</summary>
public static class ProfileColorSchemeService
{
    public sealed record PresetOption(string Id, string Name)
    {
        public override string ToString() => Name;
    }

    public static IReadOnlyList<PresetOption> Presets { get; } = new[]
    {
        new PresetOption("default", "Default"),
        new PresetOption("arctic", "Arctic"),
        new PresetOption("neon", "Neon")
    };

    public static Dictionary<string, string> CaptureColors(ProfileModel profile)
    {
        var colors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["base"] = profile.LedColorHex,
            ["dial"] = profile.Dial?.ColorHex ?? "#00E5A3"
        };

        foreach (var slider in profile.Sliders ?? new())
            colors[$"slider:{slider.Index}"] = slider.ColorHex;
        foreach (var roller in profile.Rollers ?? new())
            colors[$"roller:{roller.Index}"] = roller.ColorHex;
        foreach (var knob in profile.Knobs ?? new())
            colors[$"knob:{knob.Index}"] = knob.ColorHex;

        foreach (var key in profile.Keys ?? new())
            colors[$"key:legacy:{key.Index}"] = key.BackgroundColorHex;
        foreach (var page in profile.Pages ?? new())
            foreach (var key in page.Keys ?? new())
                colors[$"key:page:{page.Id}:{key.Index}"] = key.BackgroundColorHex;
        foreach (var folder in profile.Folders ?? new())
            foreach (var key in folder.Keys ?? new())
                colors[$"key:folder:{folder.Id}:{key.Index}"] = key.BackgroundColorHex;

        return colors;
    }

    public static void EnsureOriginalColorMap(ProfileModel profile)
    {
        if (profile == null) throw new ArgumentNullException(nameof(profile));
        if (profile.OriginalColorMap == null &&
            (string.IsNullOrWhiteSpace(profile.ColorSchemeId) || profile.ColorSchemeId.Equals("default", StringComparison.OrdinalIgnoreCase)))
            profile.OriginalColorMap = CaptureColors(profile);
    }

    public static void ApplyPreset(ProfileModel profile, string presetId)
    {
        if (profile == null) throw new ArgumentNullException(nameof(profile));
        presetId = (presetId ?? "default").Trim().ToLowerInvariant();

        if (presetId == "default")
        {
            if (profile.OriginalColorMap != null)
                ApplyColors(profile, profile.OriginalColorMap);
            profile.ColorSchemeId = "default";
            return;
        }

        if (presetId is not ("arctic" or "neon"))
            throw new ArgumentOutOfRangeException(nameof(presetId), presetId, "Unknown colour preset.");

        // Capture the existing profile look exactly once. Switching presets never overwrites this baseline.
        EnsureOriginalColorMap(profile);
        var colors = CaptureColors(profile);
        bool personal = profile.Id.Equals("personal-controls", StringComparison.OrdinalIgnoreCase) ||
                        profile.Name.Contains("Personal", StringComparison.OrdinalIgnoreCase);

        string[] keys;
        string[] sliders;
        string[] rollers;
        string[] knobs;
        string baseColor;
        string dialColor;

        if (presetId == "arctic")
        {
            keys = new[] { personal ? "#18384A" : "#102D46", personal ? "#214B5D" : "#17445F" };
            sliders = new[] { "#36C5E8", "#5AADEB", "#69D7C8", "#8AC9F0", "#5D91D8" };
            rollers = new[] { "#36C5E8", "#69D7C8" };
            knobs = new[] { "#36C5E8", "#5AADEB", "#8AC9F0" };
            baseColor = "#36C5E8";
            dialColor = "#8AC9F0";
        }
        else
        {
            keys = new[] { personal ? "#431C3A" : "#2B1745", personal ? "#63234B" : "#46236A" };
            sliders = new[] { "#E94FA8", "#B65CFF", "#7A63F2", "#F06B83", "#D84BDB" };
            rollers = new[] { "#E94FA8", "#B65CFF" };
            knobs = new[] { "#B65CFF", "#7A63F2", "#E94FA8" };
            baseColor = "#B65CFF";
            dialColor = "#E94FA8";
        }

        SetKeyColors(profile, colors, keys);
        ApplyIndexed(colors, profile.Sliders.Select(x => x.Index), "slider", sliders);
        ApplyIndexed(colors, profile.Rollers.Select(x => x.Index), "roller", rollers);
        ApplyIndexed(colors, profile.Knobs.Select(x => x.Index), "knob", knobs);
        colors["base"] = baseColor;
        colors["dial"] = dialColor;
        ApplyColors(profile, colors);
        profile.ColorSchemeId = presetId;
    }

    public static bool SaveCustomScheme(ProfileModel profile, string name)
    {
        if (profile == null) throw new ArgumentNullException(nameof(profile));
        name = (name ?? "").Trim();
        if (name.Length == 0) return false;

        profile.SavedColorSchemes ??= new();
        var existing = profile.SavedColorSchemes.FirstOrDefault(x =>
            string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
        if (existing != null) profile.SavedColorSchemes.Remove(existing);

        profile.SavedColorSchemes.Add(new ProfileColorSchemeModel
        {
            Name = name,
            Colors = CaptureColors(profile)
        });
        profile.ColorSchemeId = "custom:" + name;
        return true;
    }

    public static bool ApplyCustomScheme(ProfileModel profile, string name)
    {
        if (profile == null) throw new ArgumentNullException(nameof(profile));
        var scheme = profile.SavedColorSchemes?.FirstOrDefault(x =>
            string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
        if (scheme == null) return false;

        ApplyColors(profile, scheme.Colors);
        profile.ColorSchemeId = "custom:" + scheme.Name;
        return true;
    }

    public static void ApplyColors(ProfileModel profile, IReadOnlyDictionary<string, string> colors)
    {
        if (colors.TryGetValue("base", out var baseColor)) profile.LedColorHex = baseColor;
        if (profile.Dial != null && colors.TryGetValue("dial", out var dialColor)) profile.Dial.ColorHex = dialColor;

        foreach (var slider in profile.Sliders ?? new())
            if (colors.TryGetValue($"slider:{slider.Index}", out var color)) slider.ColorHex = color;
        foreach (var roller in profile.Rollers ?? new())
            if (colors.TryGetValue($"roller:{roller.Index}", out var color)) roller.ColorHex = color;
        foreach (var knob in profile.Knobs ?? new())
            if (colors.TryGetValue($"knob:{knob.Index}", out var color)) knob.ColorHex = color;

        foreach (var key in profile.Keys ?? new())
            if (colors.TryGetValue($"key:legacy:{key.Index}", out var color)) key.BackgroundColorHex = color;
        foreach (var page in profile.Pages ?? new())
            foreach (var key in page.Keys ?? new())
                if (colors.TryGetValue($"key:page:{page.Id}:{key.Index}", out var color)) key.BackgroundColorHex = color;
        foreach (var folder in profile.Folders ?? new())
            foreach (var key in folder.Keys ?? new())
                if (colors.TryGetValue($"key:folder:{folder.Id}:{key.Index}", out var color)) key.BackgroundColorHex = color;
    }

    private static void SetKeyColors(ProfileModel profile, IDictionary<string, string> colors, string[] palette)
    {
        int index = 0;
        foreach (var key in profile.Keys ?? new())
            colors[$"key:legacy:{key.Index}"] = palette[Math.Min(index++, palette.Length - 1)];
        index = 0;
        foreach (var page in profile.Pages ?? new())
            foreach (var key in page.Keys ?? new())
                colors[$"key:page:{page.Id}:{key.Index}"] = palette[Math.Min(index++, palette.Length - 1)];
        index = 0;
        foreach (var folder in profile.Folders ?? new())
            foreach (var key in folder.Keys ?? new())
                colors[$"key:folder:{folder.Id}:{key.Index}"] = palette[Math.Min(index++, palette.Length - 1)];
    }

    private static void ApplyIndexed(IDictionary<string, string> colors, IEnumerable<int> indexes, string prefix, string[] palette)
    {
        foreach (var index in indexes)
            colors[$"{prefix}:{index}"] = palette[index % palette.Length];
    }
}
