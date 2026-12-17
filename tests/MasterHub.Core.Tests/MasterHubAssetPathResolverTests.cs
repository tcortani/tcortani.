using System.IO;
using MasterHub.Core.Rendering;

namespace MasterHub.Core.Tests;

public sealed class MasterHubAssetPathResolverTests
{
    [Fact]
    public void Resolve_MapsInstalledStarCitizenArtworkToPerUserAssetRoot()
    {
        string root = Path.Combine(Path.GetTempPath(), "MasterHub-asset-test");
        string? resolved = MasterHubAssetPathResolver.Resolve(
            "masterhub-asset:StarCitizen/Ship_Controls/01_SHIELDS.png", root);

        Assert.Equal(Path.GetFullPath(Path.Combine(root, "StarCitizen", "Ship_Controls", "01_SHIELDS.png")), resolved);
    }

    [Fact]
    public void Resolve_LeavesOrdinaryFilePathsUnchanged()
    {
        const string path = @"C:\Profiles\custom.png";
        Assert.Equal(path, MasterHubAssetPathResolver.Resolve(path));
    }

    [Theory]
    [InlineData("masterhub-asset:../outside.png")]
    [InlineData("masterhub-asset:/outside.png")]
    [InlineData("masterhub-asset:")]
    public void Resolve_RejectsInvalidOrEscapingAssetPaths(string path)
    {
        Assert.Null(MasterHubAssetPathResolver.Resolve(path, Path.GetTempPath()));
    }
}
