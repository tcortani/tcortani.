namespace MasterHub.Core.StarCitizen;

/// <summary>
/// Resolves icon-only live feedback for Star Citizen controls. A null result means
/// the telemetry is unknown/unavailable or the control has no supported state mapping.
/// </summary>
public static class StarCitizenKeyIconResolver
{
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
