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

    /// <summary>
    /// Resolves a profile image for rendering. Missing portable assets are intentionally
    /// rendered as empty media, while their original token remains available for persistence.
    /// </summary>
    public static string ResolveForRendering(string path, string? dataRoot = null)
    {
        if (string.IsNullOrWhiteSpace(path)) return path;
        if (!path.StartsWith(AssetPrefix, StringComparison.OrdinalIgnoreCase)) return path;
        return ResolveAssetPath(path, dataRoot);
    }

    /// <summary>
    /// Returns a media-store copy, the resolved source path, or the original portable token
    /// when its bundled asset is not currently installed. Preserving the token prevents a
    /// missing asset from being erased by profile autosave.
    /// </summary>
    public static string ToStore(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return path;
        string resolved = ResolveAssetPath(path);
        if (string.IsNullOrWhiteSpace(resolved))
        {
            return path.StartsWith(AssetPrefix, StringComparison.OrdinalIgnoreCase) ? path : resolved;
        }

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
