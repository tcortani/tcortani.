using MasterHub.Core.Profiles;

namespace MasterHub.Core.Tests;

public class ProfileColorSchemeTests
{
    [Fact]
    public void Presets_AreProfileScoped_AndDefaultRestoresTheOriginalColours()
    {
        var profile = ProfileModel.CreateEmpty("Star Citizen - Ship Controls");
        profile.Id = "star-citizen-cockpit";
        profile.LedColorHex = "#28A9D6";
        profile.Sliders[0].ColorHex = "#28A9D6";
        profile.Pages[0].Keys[0].BackgroundColorHex = "#142B43";

        ProfileColorSchemeService.ApplyPreset(profile, "arctic");
        Assert.Equal("arctic", profile.ColorSchemeId);
        Assert.NotEqual("#28A9D6", profile.LedColorHex);
        Assert.NotEqual("#142B43", profile.Pages[0].Keys[0].BackgroundColorHex);

        ProfileColorSchemeService.ApplyPreset(profile, "neon");
        Assert.Equal("neon", profile.ColorSchemeId);
        Assert.Equal("#B65CFF", profile.LedColorHex);

        ProfileColorSchemeService.ApplyPreset(profile, "default");
        Assert.Equal("default", profile.ColorSchemeId);
        Assert.Equal("#28A9D6", profile.LedColorHex);
        Assert.Equal("#28A9D6", profile.Sliders[0].ColorHex);
        Assert.Equal("#142B43", profile.Pages[0].Keys[0].BackgroundColorHex);
    }

    [Fact]
    public void CustomSchemes_SaveAndRestoreEveryModuleColourWithoutChangingAssignments()
    {
        var profile = ProfileModel.CreateEmpty("Star Citizen - Personal Controls");
        profile.Id = "personal-controls";
        profile.LedColorHex = "#D49A4F";
        profile.Sliders[0].ColorHex = "#C58B45";
        profile.Rollers[0].ColorHex = "#E0A75B";
        profile.Knobs[0].ColorHex = "#B87A36";
        profile.Dial!.ColorHex = "#D49A4F";
        profile.Pages[0].Keys[0].BackgroundColorHex = "#5B431F";
        profile.Pages[0].Keys[0].CustomTitle = "KEEP THIS";
        profile.Pages[0].Keys[0].ActionParameter = "unchanged";

        Assert.True(ProfileColorSchemeService.SaveCustomScheme(profile, "My colours"));
        profile.LedColorHex = "#000000";
        profile.Sliders[0].ColorHex = "#000000";
        profile.Rollers[0].ColorHex = "#000000";
        profile.Knobs[0].ColorHex = "#000000";
        profile.Dial.ColorHex = "#000000";
        profile.Pages[0].Keys[0].BackgroundColorHex = "#000000";

        Assert.True(ProfileColorSchemeService.ApplyCustomScheme(profile, "My colours"));
        Assert.Equal("#D49A4F", profile.LedColorHex);
        Assert.Equal("#C58B45", profile.Sliders[0].ColorHex);
        Assert.Equal("#E0A75B", profile.Rollers[0].ColorHex);
        Assert.Equal("#B87A36", profile.Knobs[0].ColorHex);
        Assert.Equal("#D49A4F", profile.Dial.ColorHex);
        Assert.Equal("#5B431F", profile.Pages[0].Keys[0].BackgroundColorHex);
        Assert.Equal("KEEP THIS", profile.Pages[0].Keys[0].CustomTitle);
        Assert.Equal("unchanged", profile.Pages[0].Keys[0].ActionParameter);
        Assert.Equal("custom:My colours", profile.ColorSchemeId);
    }
    [Fact]
    public void DefaultPreset_RestoresThePaletteCapturedWhenTheProfileLoads()
    {
        var profile = ProfileModel.CreateEmpty("Star Citizen - Ship Controls");
        profile.Id = "star-citizen-cockpit";
        profile.LedColorHex = "#28A9D6";
        profile.Pages[0].Keys[0].BackgroundColorHex = "#142B43";

        ProfileColorSchemeService.EnsureOriginalColorMap(profile);
        profile.LedColorHex = "#FF00FF";
        profile.Pages[0].Keys[0].BackgroundColorHex = "#FFFFFF";

        ProfileColorSchemeService.ApplyPreset(profile, "default");

        Assert.Equal("#28A9D6", profile.LedColorHex);
        Assert.Equal("#142B43", profile.Pages[0].Keys[0].BackgroundColorHex);
    }

}
