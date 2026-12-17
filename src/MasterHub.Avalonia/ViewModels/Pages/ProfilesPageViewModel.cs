using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MasterHub.Core.Apps;
using MasterHub.Core.Dialogs;
using MasterHub.Core.Localization;
using MasterHub.Core.Profiles;
using MasterHub.Core.Rendering;

namespace MasterHub.Avalonia.ViewModels.Pages;

/// <summary>An app linked to a profile (one Smart Profile rule), shown as a chip on the profile row.</summary>
public sealed class LinkedAppItemViewModel
{
    public LinkedAppItemViewModel(SmartProfileRule rule)
    {
        Rule = rule;
        Name = string.IsNullOrWhiteSpace(rule.WindowTitle) ? rule.ProcessName : $"{rule.ProcessName} · {rule.WindowTitle}";
    }

    public SmartProfileRule Rule { get; }
    public string Name { get; }
}

public partial class ProfileItemViewModel : ObservableObject
{
    public ProfileModel Profile { get; }
    public string Id => Profile.Id;
    public string Name => Profile.Name;
    /// <summary>Distinct profile-card emblem: spacecraft for Ship Controls, people for other profiles.</summary>
    public StreamGeometry ProfileIcon => StreamGeometry.Parse(
        string.Equals(Id, "star-citizen-cockpit", StringComparison.OrdinalIgnoreCase)
            ? "M12 2.5 14.4 8l6.1 4.1v3.2l-6.8-1.8-1.2 7h-1l-1.2-7-6.8 1.8v-3.2L9.6 8 12 2.5z"
            : "M16 11c1.66 0 2.99-1.34 2.99-3S17.66 5 16 5c-1.66 0-3 1.34-3 3s1.34 3 3 3zM8 11c1.66 0 2.99-1.34 2.99-3S9.66 5 8 5C6.34 5 5 6.34 5 8s1.34 3 3 3zM8 13c-2.33 0-7 1.17-7 3.5V19h14v-2.5C15 14.17 10.33 13 8 13zM16 13c-.29 0-.62.02-.97.05 1.16.84 1.97 1.97 1.97 3.45V19h6v-2.5c0-2.33-4.67-3.5-7-3.5z");

    [ObservableProperty]
    private bool _isActive;

    /// <summary>Group heading: Home / Your profiles / For apps and games.</summary>
    [ObservableProperty]
    private string _groupLabel = "";

    /// <summary>True for the first profile of a group (the list shows the heading above it).</summary>
    [ObservableProperty]
    private bool _showGroupHeader;

    public ObservableCollection<LinkedAppItemViewModel> LinkedApps { get; } = new();

    /// <summary>Prepared by the assistant and still switched off (T-37): shown under "Ready for your apps" with a Switch on button.</summary>
    [ObservableProperty]
    private bool _isReady;

    /// <summary>Prepared by the assistant and not looked at yet: carries a "New" mark.</summary>
    [ObservableProperty]
    private bool _isNew;

    /// <summary>"Not linked yet: it switches in with OBS once you switch it on."</summary>
    public string ReadyHint { get; set; } = "";

    public bool HasLinkedApps => LinkedApps.Count > 0;

    public ProfileItemViewModel(ProfileModel profile, bool isActive)
    {
        Profile = profile;
        _isActive = isActive;
        foreach (var rule in profile.SmartRules ?? new()) LinkedApps.Add(new LinkedAppItemViewModel(rule));
    }
}

public partial class ProfilesPageViewModel : ObservableObject
{
    private readonly IProfileService _profileService;
    private readonly StarCitizenProfileCoordinator? _starCitizenProfiles;
    private readonly IConfirmDialogService _confirmDialog;
    private readonly ISmartProfileService? _smart;
    private readonly MasterHub.Core.Profiles.Auto.IAutoProfileService? _auto;
    private readonly MasterHub.Core.Profiles.Packages.ProfilePackageService? _packages;
    private readonly MasterHub.Core.Profiles.Templates.IProfileTemplateService? _templateService;

    public ObservableCollection<ProfileItemViewModel> Profiles { get; } = new();

    /// <summary>The "Link app…" picker (running apps + installed apps/games).</summary>
    public AppPickerViewModel Picker { get; }

    /// <summary>The "From a ready-made profile" picker (T-10).</summary>
    public TemplatePickerViewModel Templates { get; }

    [ObservableProperty]
    private ProfileItemViewModel? _selectedProfile;

    [ObservableProperty]
    private string _newProfileName = "";

    [ObservableProperty]
    private string _statusMessage = "";

    [ObservableProperty]
    private bool _statusIsError;

    public Action<ProfileModel>? ProfileActivatedCallback { get; set; }

    public ProfilesPageViewModel(
        IProfileService profileService,
        IConfirmDialogService? confirmDialog = null,
        ISmartProfileService? smartProfiles = null,
        IInstalledAppsService? installedApps = null,
        IAppIconExtractorService? iconExtractor = null,
        MasterHub.Core.Profiles.Packages.ProfilePackageService? packages = null,
        MasterHub.Core.Profiles.Templates.IProfileTemplateService? templates = null,
        MasterHub.Core.Profiles.Auto.IAutoProfileService? autoProfiles = null,
        StarCitizenProfileCoordinator? starCitizenProfiles = null)
    {
        _auto = autoProfiles;
        _starCitizenProfiles = starCitizenProfiles;
        _profileService = profileService ?? throw new ArgumentNullException(nameof(profileService));
        _confirmDialog = confirmDialog ?? new AutoConfirmDialogService();
        _smart = smartProfiles;
        _packages = packages;
        _templateService = templates;
        Picker = new AppPickerViewModel(installedApps, iconExtractor);
        Picker.Picked += LinkApp;

        // "New profile -> From a ready-made profile" (T-10)
        Templates = new TemplatePickerViewModel(templates);
        Templates.Added += profile =>
        {
            RefreshProfiles();
            var item = Profiles.FirstOrDefault(p => p.Id == profile.Id);
            if (item != null) ActivateProfile(item);
            StatusIsError = false;
            StatusMessage = string.Format(LocalizationService.Instance.GetString("Templates_Added", "Profile \"{0}\" was added from a ready-made profile."), profile.Name);
        };

        InitializeSmartProfiles();
        RefreshProfiles();
    }

    /// <summary>Run once after the shell has wired profile activation to the hardware canvas.</summary>
    public void CheckForegroundWindowNow() => _smart?.CheckForegroundWindowNow();

    public void RefreshProfiles()
    {
        Profiles.Clear();
        var all = _profileService.GetAllProfiles();
        var active = _profileService.GetActiveProfile();

        // Home (the default profile), then the user's own profiles, then profiles linked to apps/games.
        // A profile the assistant prepared and that is still switched off (T-37) has its own group: it does nothing until switched on.
        static bool IsReady(ProfileModel p) => MasterHub.Core.Profiles.Auto.AutoProfileService.IsReady(p);
        static bool IsForApps(ProfileModel p) => !p.IsDefault && !IsReady(p) && p.SmartRules?.Any(r => !string.IsNullOrWhiteSpace(r.ProcessName)) == true;
        var loc = LocalizationService.Instance;
        var unseen = (_auto?.UnseenProfileIds() ?? Array.Empty<string>()).ToHashSet();
        var groups = new (string Label, Func<ProfileModel, bool> Match)[]
        {
            (loc.GetString("Profiles_GroupHome", "Home"), p => p.IsDefault),
            (loc.GetString("Profiles_GroupReady", "Ready for your apps"), IsReady),
            (loc.GetString("Profiles_GroupYours", "Your profiles"), p => !p.IsDefault && !IsReady(p) && !IsForApps(p)),
            (loc.GetString("Profiles_GroupApps", "For apps and games"), IsForApps)
        };

        foreach (var (label, match) in groups)
        {
            bool first = true;
            foreach (var p in all.Where(match))
            {
                bool isActive = (active != null && p.Id == active.Id);
                var item = new ProfileItemViewModel(p, isActive) { GroupLabel = label, ShowGroupHeader = first, IsReady = IsReady(p), IsNew = unseen.Contains(p.Id) };
                if (item.IsReady)
                    item.ReadyHint = string.Format(loc.GetString("Profiles_ReadyHint", "Not linked yet: it switches in with {0} once you switch it on."),
                        string.Join(", ", p.SmartRules.Select(r => r.ProcessName)));
                first = false;
                Profiles.Add(item);
                if (isActive) SelectedProfile = item;
            }
        }

        if (SelectedProfile == null && Profiles.Count > 0)
        {
            SelectedProfile = Profiles[0];
        }

        RebuildSmartRules();
    }

    /// <summary>"Switch on" on a prepared profile (T-37): its rules turn on, so it switches in with its programs from now on.</summary>
    [RelayCommand]
    private void SwitchOn(ProfileItemViewModel? item)
    {
        if (item == null || _auto == null) return;
        if (!_auto.SwitchOn(item.Id)) return;

        StatusIsError = false;
        StatusMessage = string.Format(
            LocalizationService.Instance.GetString("Profiles_SwitchedOn", "Profile \"{0}\" is switched on: it now switches in with {1}."),
            item.Name, string.Join(", ", item.Profile.SmartRules.Select(r => r.ProcessName)));
        RefreshProfiles();
    }

    [RelayCommand]
    public void CreateProfile()
    {
        string name = string.IsNullOrWhiteSpace(NewProfileName) ? $"Profil {Profiles.Count + 1}" : NewProfileName.Trim();
        var created = _profileService.CreateProfile(name, setAsActive: true);
        NewProfileName = "";
        _starCitizenProfiles?.RecordManualProfileSelection(created.Id);
        RememberManualPick(created.Id);
        RefreshProfiles();
        ProfileActivatedCallback?.Invoke(created);
    }

    /// <summary>The user picked a profile (a click). Selecting a profile only switches to it – it never changes Home.</summary>
    [RelayCommand]
    public void ActivateProfile(ProfileItemViewModel item)
    {
        if (item == null) return;
        _profileService.SetActiveProfile(item.Id);
        _starCitizenProfiles?.RecordManualProfileSelection(item.Id);
        RememberManualPick(item.Id);
        MarkActive(item);
        ProfileActivatedCallback?.Invoke(item.Profile);
    }

    private void MarkActive(ProfileItemViewModel item)
    {
        foreach (var p in Profiles)
        {
            p.IsActive = (p.Id == item.Id);
        }
        SelectedProfile = item;
    }

    [RelayCommand]
    public async System.Threading.Tasks.Task DeleteProfileAsync(ProfileItemViewModel item)
    {
        if (item == null) return;
        if (!await _confirmDialog.ConfirmAsync(MasterHub.Avalonia.Services.ConfirmRequests.DeleteProfile(item.Name))) return;
        _profileService.DeleteProfile(item.Id);
        var active = _profileService.GetActiveProfile();
        if (_smart != null && _smart.FallbackProfileId == item.Id) _smart.FallbackProfileId = active.Id;
        RefreshProfiles();
        ProfileActivatedCallback?.Invoke(active);
    }

    public void ExportProfile(ProfileItemViewModel item, string targetFilePath)
    {
        if (item == null || string.IsNullOrWhiteSpace(targetFilePath)) return;
        try
        {
            if (_packages != null && targetFilePath.EndsWith(MasterHub.Core.Profiles.Packages.ProfilePackageService.Extension, StringComparison.OrdinalIgnoreCase))
                _packages.Export(item.Id, targetFilePath);   // .mhdeck: profile + pictures, no credentials
            else
                _profileService.ExportProfileToFile(item.Id, targetFilePath);   // settings only
            StatusIsError = false;
            StatusMessage = LocalizationService.Instance.GetString("Profiles_ExportSuccess", "Pomyślnie wyeksportowano profil do pliku JSON (bez wrażliwych haseł).");
        }
        catch (Exception ex)
        {
            StatusIsError = true;
            StatusMessage = $"Błąd eksportu: {ex.Message}";
        }
    }

    public void ImportProfile(string sourceFilePath) => _ = ImportProfileAsync(sourceFilePath);

    public async System.Threading.Tasks.Task ImportProfileAsync(string sourceFilePath)
    {
        if (string.IsNullOrWhiteSpace(sourceFilePath)) return;
        if (_packages != null && sourceFilePath.EndsWith(MasterHub.Core.Profiles.Packages.ProfilePackageService.Extension, StringComparison.OrdinalIgnoreCase))
        {
            await ImportPackageAsync(sourceFilePath);
            return;
        }

        try
        {
            var imported = _profileService.ImportProfileFromFile(sourceFilePath);
            RefreshProfiles();
            var importedItem = Profiles.FirstOrDefault(p => p.Id == imported.Id);
            if (importedItem != null)
            {
                ActivateProfile(importedItem);
            }
            StatusIsError = false;
            StatusMessage = LocalizationService.Instance.GetString("Profiles_ImportSuccess", "Pomyślnie zaimportowano profil.");
            await RunCheckAsync(imported);   // T-34 #9: what this PC lacks for the imported profile
        }
        catch (Exception ex)
        {
            StatusIsError = true;
            StatusMessage = LocalizationService.Instance.GetString("Profiles_ImportError", "Błąd podczas importu profilu: ") + ex.Message;
        }
    }
}
