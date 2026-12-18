namespace MasterHub.Core.StarCitizen;

/// <summary>
/// Resolves icon-only live feedback for Star Citizen controls. A null result means
/// the telemetry is unknown/unavailable or the control has no supported state mapping.
/// </summary>
public static class StarCitizenKeyIconResolver
{

    /// <summary>
    /// Matches a live-state control to its profile key. Artwork-backed keys intentionally
    /// have no subtitle overlay, so fall back to their stable configured hotkey identifier.
    /// </summary>
    public static bool MatchesControlLabel(string? controlLabel, string? configuredSubtitle, string? actionParameter)
    {
        if (string.IsNullOrWhiteSpace(controlLabel)) return false;

        string expected = controlLabel.Trim();
        if (!string.IsNullOrWhiteSpace(configuredSubtitle))
            return string.Equals(expected, configuredSubtitle.Trim(), StringComparison.OrdinalIgnoreCase);

        string? inferred = ResolveControlLabel(actionParameter);
        return string.Equals(expected, inferred, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Returns the stable display label for the five supported telemetry-driven ship controls.
    /// This label is used only while telemetry artwork replaces the normal labeled artwork.
    /// </summary>
    /// <summary>
    /// Selects the subtitle for a key while preserving the no-duplicate-label rule:
    /// normal artwork keeps its embedded label; only a telemetry image may receive a fallback.
    /// </summary>
    public static string? ResolveTelemetryOverrideLabel(bool telemetryImageActive, string? configuredSubtitle, string? actionParameter)
    {
        if (!string.IsNullOrWhiteSpace(configuredSubtitle)) return configuredSubtitle;
        return telemetryImageActive ? ResolveControlLabel(actionParameter) : null;
    }

    public static string? ResolveControlLabel(string? actionParameter) => actionParameter?.Trim().ToUpperInvariant() switch
    {
        "N" => "LANDING",
        "K" => "VTOL",
        "B" => "NAV MODE",
        "I" => "ENGINES",
        "O" => "SHIELDS",
        _ => null
    };

    public static string? Resolve(string? controlLabel, StarCitizenTelemetrySnapshot snapshot)
    {
        if (snapshot.Status != StarCitizenTelemetryStatus.Live || string.IsNullOrWhiteSpace(controlLabel))
            return null;

        return controlLabel.Trim().ToUpperInvariant() switch
        {
            "LANDING" => snapshot.GearDeployed switch
            {
                true => "lucide:plane-landing",
                false => "lucide:plane-takeoff",
                _ => null
            },
            "VTOL" => snapshot.VtolDeployed switch
            {
                true => "lucide:plane-takeoff",
                false => "lucide:plane",
                _ => null
            },
            "NAV MODE" => snapshot.MasterMode switch
            {
                "NAV" => "lucide:navigation",
                "SCM" => "lucide:crosshair",
                _ => null
            },
            "ENGINES" => snapshot.EnginesOnline switch
            {
                true => "lucide:gauge",
                false => "lucide:power",
                _ => null
            },
            "SHIELDS" => snapshot.ShieldsOnline switch
            {
                true => "lucide:shield-check",
                false => "lucide:shield-off",
                _ => null
            },
            _ => null
        };
    }
}
