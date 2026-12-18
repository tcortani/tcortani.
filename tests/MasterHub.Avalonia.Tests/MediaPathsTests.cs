using System;
using System.IO;
using MasterHub.Avalonia.Services;

namespace MasterHub.Avalonia.Tests;

public sealed class MediaPathsTests
{
    [Fact]
    public void ResolveAssetPath_ResolvesPortableTokenInsideDataRoot()
    {
        string dataRoot = Path.Combine(Path.GetTempPath(), "MasterHub-MediaPaths-" + Guid.NewGuid().ToString("N"));
        string expected = Path.Combine(dataRoot, "assets", "StarCitizen", "Ship_Controls", "01_MOBIGLAS.png");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(expected)!);
            File.WriteAllBytes(expected, new byte[] { 1, 2, 3 });

            string actual = MediaPaths.ResolveAssetPath(
                "masterhub-asset:StarCitizen/Ship_Controls/01_MOBIGLAS.png", dataRoot);

            Assert.Equal(expected, actual);
        }
        finally
        {
            if (Directory.Exists(dataRoot)) Directory.Delete(dataRoot, recursive: true);
        }
    }

    [Fact]
    public void ResolveAssetPath_RejectsTraversalAndMissingFiles()
    {
        string dataRoot = Path.Combine(Path.GetTempPath(), "MasterHub-MediaPaths-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(dataRoot);

            Assert.Equal("", MediaPaths.ResolveAssetPath("masterhub-asset:../outside.png", dataRoot));
            Assert.Equal("", MediaPaths.ResolveAssetPath("masterhub-asset:StarCitizen/missing.png", dataRoot));
        }
        finally
        {
            if (Directory.Exists(dataRoot)) Directory.Delete(dataRoot, recursive: true);
        }
    }

    [Fact]
    public void ResolveForRendering_ResolvesExistingPortableToken()
    {
        string dataRoot = Path.Combine(Path.GetTempPath(), "MasterHub-MediaPaths-" + Guid.NewGuid().ToString("N"));
        string expected = Path.Combine(dataRoot, "assets", "StarCitizen", "profile", "01_KEY.png");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(expected)!);
            File.WriteAllBytes(expected, new byte[] { 1, 2, 3 });

            Assert.Equal(expected, MediaPaths.ResolveForRendering(
                "masterhub-asset:StarCitizen/profile/01_KEY.png", dataRoot));
        }
        finally
        {
            if (Directory.Exists(dataRoot)) Directory.Delete(dataRoot, recursive: true);
        }
    }

    [Fact]
    public void ResolveForRendering_ReturnsEmptyForMissingPortableToken()
    {
        string dataRoot = Path.Combine(Path.GetTempPath(), "MasterHub-MediaPaths-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(dataRoot);
            Assert.Equal("", MediaPaths.ResolveForRendering(
                "masterhub-asset:StarCitizen/profile/missing.png", dataRoot));
        }
        finally
        {
            if (Directory.Exists(dataRoot)) Directory.Delete(dataRoot, recursive: true);
        }
    }

    [Fact]
    public void ToStore_PreservesMissingPortableTokenForLaterAutosave()
    {
        const string token = "masterhub-asset:StarCitizen/profile/missing.png";
        string dataRoot = Path.Combine(Path.GetTempPath(), "MasterHub-MediaPaths-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(dataRoot);
            Assert.Equal(token, MediaPaths.ToStore(token));
        }
        finally
        {
            if (Directory.Exists(dataRoot)) Directory.Delete(dataRoot, recursive: true);
        }
    }

    [Fact]
    public void ResolveAssetPath_LeavesOrdinaryPathsUnchanged()
    {
        const string path = "C:\\User\\Pictures\\custom.png";
        Assert.Equal(path, MediaPaths.ResolveAssetPath(path));
    }
}
