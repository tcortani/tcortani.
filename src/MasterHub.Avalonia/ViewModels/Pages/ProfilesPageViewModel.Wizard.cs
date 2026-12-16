using System;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MasterHub.Core.Profiles;

namespace MasterHub.Avalonia.ViewModels.Pages;

public partial class ProfilesPageViewModel
{
    [ObservableProperty] private bool _isCreationWizardOpen;
    [ObservableProperty] private string _wizardProfileName = "";
    [ObservableProperty] private int _wizardProfileKindIndex;
    [ObservableProperty] private bool _wizardLinkApp;

    [RelayCommand]
    private void OpenCreationWizard()
    {
        WizardProfileName = "";
        WizardProfileKindIndex = 0;
        WizardLinkApp = false;
        IsCreationWizardOpen = true;
    }

    [RelayCommand]
    private void CancelCreationWizard() => IsCreationWizardOpen = false;

    [RelayCommand]
    private void CreateFromWizard()
    {
        string kind = WizardProfileKindIndex switch { 1 => "Desktop", 2 => "Family", _ => "Game" };
        string name = string.IsNullOrWhiteSpace(WizardProfileName)
            ? kind switch
            {
                "Desktop" => "Desktop profile",
                "Family" => "Family profile",
                _ => "Game profile"
            }
            : WizardProfileName.Trim();

        ProfileModel created;
        string? templateId = kind switch
        {
            "Game" => "game-action-bar",
            "Desktop" => "everyday-desk",
            _ => null
        };

        var template = templateId == null
            ? null
            : _templateService?.GetAll().FirstOrDefault(t => string.Equals(t.Id, templateId, StringComparison.OrdinalIgnoreCase));

        if (template != null)
            created = _templateService!.Instantiate(template, name, linkApps: false);
        else
            created = _profileService.CreateProfile(name, setAsActive: true);

        bool linkApp = WizardLinkApp;
        IsCreationWizardOpen = false;
        RememberManualPick(created.Id);
        RefreshProfiles();

        var item = Profiles.FirstOrDefault(p => p.Id == created.Id);
        if (item != null)
        {
            ActivateProfile(item);
            if (linkApp) OpenPicker(item);
        }
        else
        {
            ProfileActivatedCallback?.Invoke(created);
        }

        StatusIsError = false;
        StatusMessage = $"Created {kind.ToLowerInvariant()} profile \"{created.Name}\".";
    }
}
