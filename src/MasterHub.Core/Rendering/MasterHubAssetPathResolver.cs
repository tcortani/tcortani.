using System;
using System.IO;

namespace MasterHub.Core.Rendering;

/// <summary>
/// Resolves logical MasterHub asset URIs stored in portable profiles to the
/// per-user asset directory populated by the product profile installer.
/// </summary>
public static class MasterHubAssetPathResolver
{
    public const string AssetPrefix = "masterhub-asset:";

    public static string? Resolve(string? path, string? assetRoot = null)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        if (!path.StartsWith(AssetPrefix, StringComparison.OrdinalIgnoreCase))
            return path;

        string relative = path[AssetPrefix.Length..]
            .Replace('/', Path.DirectorySeparatorChar)
            .Replace('\\', Path.DirectorySeparatorChar);
        if (string.IsNullOrWhiteSpace(relative) || Path.IsPathRooted(relative))
            return null;

        string root = Path.GetFullPath(assetRoot ??
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MasterHub", "assets"));
        string candidate = Path.GetFullPath(Path.Combine(root, relative));
        string rootPrefix = Path.EndsInDirectorySeparator(root) ? root : root + Path.DirectorySeparatorChar;
        if (!candidate.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
            return null;

        return candidate;
    }
}
