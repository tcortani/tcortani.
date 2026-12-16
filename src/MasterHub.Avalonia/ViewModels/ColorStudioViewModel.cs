using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MasterHub.Avalonia.ViewModels.Canvas;
using MasterHub.Core.Profiles;

namespace MasterHub.Avalonia.ViewModels;

public sealed class ColorTargetOption
{
    public string Id { get; }
    public string Name { get; }
    public ColorTargetOption(string id, string name) { Id = id; Name = name; }
    public override string ToString() => Name;
}

/// <summary>Profile-aware RGB editor for every Creator Kit module.</summary>
public partial class ColorStudioViewModel : ObservableObject, IDisposable
{
    private readonly CanvasViewModel _canvas;
    private readonly IProfileService _profiles;
    private bool _loading;
    private ColorTargetOption? _selectedTarget;
    private int _red;
    private int _green;
    private int _blue;
    private string _previewColorHex = "#28A9D6";
    private string _selectedPresetId = "default";
    private ProfileColorSchemeService.PresetOption? _selectedPresetOption;
    private string _newSchemeName = "";
    private string? _selectedSavedSchemeName;
    private string _activeProfileName = "";
    private bool _isStarCitizenProfile;
    private string _statusMessage = "";

    public ObservableCollection<ColorTargetOption> Targets { get; } = new();
    public ObservableCollection<string> SavedSchemeNames { get; } = new();
    public IReadOnlyList<ProfileColorSchemeService.PresetOption> Presets => ProfileColorSchemeService.Presets;

    public ColorTargetOption? SelectedTarget
    {
        get => _selectedTarget;
        set
        {
            if (SetProperty(ref _selectedTarget, value))
                LoadSelectedColor();
        }
    }

    public int Red { get => _red; set { if (SetProperty(ref _red, Math.Clamp(value, 0, 255))) UpdateColorFromChannels(); } }
    public int Green { get => _green; set { if (SetProperty(ref _green, Math.Clamp(value, 0, 255))) UpdateColorFromChannels(); } }
    public int Blue { get => _blue; set { if (SetProperty(ref _blue, Math.Clamp(value, 0, 255))) UpdateColorFromChannels(); } }

    public string PreviewColorHex
    {
        get => _previewColorHex;
        private set
        {
            if (SetProperty(ref _previewColorHex, value))
                OnPropertyChanged(nameof(PreviewBrush));
        }
    }

    public IBrush PreviewBrush => Brush.Parse(PreviewColorHex);
    public string SelectedPresetId { get => _selectedPresetId; private set => SetProperty(ref _selectedPresetId, value); }
    public ProfileColorSchemeService.PresetOption? SelectedPresetOption
    {
        get => _selectedPresetOption;
        set
        {
            if (SetProperty(ref _selectedPresetOption, value) && value != null)
                SelectedPresetId = value.Id;
        }
    }
    public bool HasSavedSchemes => SavedSchemeNames.Count > 0;
    public string NewSchemeName { get => _newSchemeName; set => SetProperty(ref _newSchemeName, value); }
    public string? SelectedSavedSchemeName { get => _selectedSavedSchemeName; set => SetProperty(ref _selectedSavedSchemeName, value); }
    public string ActiveProfileName { get => _activeProfileName; private set => SetProperty(ref _activeProfileName, value); }
    public bool IsStarCitizenProfile { get => _isStarCitizenProfile; private set => SetProperty(ref _isStarCitizenProfile, value); }
    public string StatusMessage { get => _statusMessage; private set => SetProperty(ref _statusMessage, value); }

    public ColorStudioViewModel(CanvasViewModel canvas, IProfileService profiles)
    {
        _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        _profiles = profiles ?? throw new ArgumentNullException(nameof(profiles));

        for (int i = 0; i < 15; i++) Targets.Add(new ColorTargetOption($"key:{i}", $"LCD Key {i + 1}"));
        for (int i = 0; i < 5; i++) Targets.Add(new ColorTargetOption($"slider:{i}", $"Fader {i + 1}"));
        for (int i = 0; i < 2; i++) Targets.Add(new ColorTargetOption($"roller:{i}", $"Roller {i + 1}"));
        for (int i = 0; i < 3; i++) Targets.Add(new ColorTargetOption($"knob:{i}", $"Knob {i + 1}"));
        Targets.Add(new ColorTargetOption("dial", "Dial IPS"));
        Targets.Add(new ColorTargetOption("base", "Dock lighting"));

        _selectedTarget = Targets.FirstOrDefault();
        _canvas.PropertyChanged += OnCanvasPropertyChanged;
        RefreshProfileState();
    }

    private void OnCanvasPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CanvasViewModel.LoadedProfileId))
            RefreshProfileState();
    }

    public void RefreshProfileState()
    {
        var profile = _profiles.GetActiveProfile();
        if (profile == null) return;

        _loading = true;
        try
        {
            ActiveProfileName = profile.Name;
            IsStarCitizenProfile = profile.Id.Equals("star-citizen-cockpit", StringComparison.OrdinalIgnoreCase) ||
                                   profile.Id.Equals("personal-controls", StringComparison.OrdinalIgnoreCase);
            SelectedPresetId = string.IsNullOrWhiteSpace(profile.ColorSchemeId) ? "default" : profile.ColorSchemeId;
            SelectedPresetOption = Presets.FirstOrDefault(x => x.Id == SelectedPresetId) ?? Presets[0];
            SavedSchemeNames.Clear();
            foreach (var scheme in profile.SavedColorSchemes ?? new())
                SavedSchemeNames.Add(scheme.Name);
            OnPropertyChanged(nameof(HasSavedSchemes));
            if (SelectedSavedSchemeName == null || !SavedSchemeNames.Contains(SelectedSavedSchemeName))
                SelectedSavedSchemeName = SavedSchemeNames.FirstOrDefault();
        }
        finally { _loading = false; }
        LoadSelectedColor();
    }

    private void LoadSelectedColor()
    {
        if (SelectedTarget == null) return;
        string hex = _canvas.GetColorStudioTargetColor(SelectedTarget.Id);
        if (!Color.TryParse(hex, out var color)) color = Color.FromRgb(0x28, 0xA9, 0xD6);
        _loading = true;
        try
        {
            _red = color.R;
            _green = color.G;
            _blue = color.B;
            OnPropertyChanged(nameof(Red));
            OnPropertyChanged(nameof(Green));
            OnPropertyChanged(nameof(Blue));
            PreviewColorHex = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }
        finally { _loading = false; }
    }

    private void UpdateColorFromChannels()
    {
        if (_loading) return;
        PreviewColorHex = $"#{Red:X2}{Green:X2}{Blue:X2}";
        if (SelectedTarget != null)
            _canvas.SetColorStudioTargetColor(SelectedTarget.Id, PreviewColorHex);
    }

    [RelayCommand]
    private void ApplyPreset()
    {
        if (!IsStarCitizenProfile)
        {
            StatusMessage = "The built-in palettes are available for the Star Citizen profiles.";
            return;
        }

        _canvas.SaveCurrentStateToActiveProfile();
        var profile = _profiles.GetActiveProfile();
        if (profile == null) return;
        try
        {
            ProfileColorSchemeService.ApplyPreset(profile, SelectedPresetId);
            _profiles.SaveProfile(profile);
            _canvas.ApplyProfile(profile, saveCurrent: false);
            RefreshProfileState();
            StatusMessage = $"Applied {SelectedPresetId} to {profile.Name}.";
        }
        catch (ArgumentOutOfRangeException)
        {
            StatusMessage = "That colour preset is not available.";
        }
    }

    [RelayCommand]
    private void SaveCustomScheme()
    {
        _canvas.SaveCurrentStateToActiveProfile();
        var profile = _profiles.GetActiveProfile();
        if (profile == null) return;
        if (!ProfileColorSchemeService.SaveCustomScheme(profile, NewSchemeName))
        {
            StatusMessage = "Enter a name for the custom colour scheme.";
            return;
        }

        _profiles.SaveProfile(profile);
        NewSchemeName = "";
        RefreshProfileState();
        SelectedSavedSchemeName = profile.SavedColorSchemes.LastOrDefault()?.Name;
        StatusMessage = "Custom colour scheme saved to this profile.";
    }

    [RelayCommand]
    private void ApplySavedScheme()
    {
        if (string.IsNullOrWhiteSpace(SelectedSavedSchemeName)) return;
        _canvas.SaveCurrentStateToActiveProfile();
        var profile = _profiles.GetActiveProfile();
        if (profile == null || !ProfileColorSchemeService.ApplyCustomScheme(profile, SelectedSavedSchemeName))
        {
            StatusMessage = "That saved colour scheme could not be found.";
            return;
        }

        _profiles.SaveProfile(profile);
        _canvas.ApplyProfile(profile, saveCurrent: false);
        RefreshProfileState();
        StatusMessage = $"Applied saved scheme: {SelectedSavedSchemeName}.";
    }

    [RelayCommand]
    private void Refresh() => RefreshProfileState();

    public void Dispose() => _canvas.PropertyChanged -= OnCanvasPropertyChanged;
}
