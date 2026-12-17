using System;
using System.IO;
using Microsoft.Extensions.DependencyInjection;
using MasterHub.Core.Profiles.Packages;

namespace MasterHub.Avalonia.Services;

/// <summary>Resolves bundled Master Control artwork and imports it into the media store.</summary>
public static class MediaPaths
{
    private const string AssetPrefix = "masterhub-asset:";

    /// <summary>
    /// Resolves a portable profile asset token against the per-user MasterHub assets folder.
    /// Non-token paths are returned unchanged. Invalid, missing, or escaping asset paths return an empty string.
    /// </summary>
    public static string ResolveAssetPath(string path, string? dataRoot = null)
    {
        if (string.IsNullOrWhiteSpace(path) || !path.StartsWith(AssetPrefix, StringComparison.OrdinalIgnoreCase))
            return path;

        try
        {
            string relative = path[AssetPrefix.Length..]
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);
            if (Path.IsPathRooted(relative)) return "";

            string root = Path.GetFullPath(Path.Combine(
                dataRoot ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MasterHub"),
                "assets")).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string full = Path.GetFullPath(Path.Combine(root, relative));
            string prefix = root + Path.DirectorySeparatorChar;
            if (!full.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || !File.Exists(full)) return "";
            return full;
        }
        catch
        {
            return "";
        }
    }

    /// <summary>The path of a media-store copy, or the resolved source path when no store is available.</summary>
    public static string ToStore(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return path;
        string resolved = ResolveAssetPath(path);
        if (string.IsNullOrWhiteSpace(resolved)) return resolved;
        try
        {
            return App.Services?.GetService<IMediaStore>()?.Import(resolved) ?? resolved;
        }
        catch
        {
            return resolved;
        }
    }
}
