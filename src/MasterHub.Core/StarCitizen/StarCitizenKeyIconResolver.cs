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
                false => "lucide:plane",
                null => null
            },
            "VTOL" => snapshot.VtolDeployed switch
            {
                true => "lucide:plane-landing",
                false => "lucide:plane",
                null => null
            },
            _ => null
        };
    }
}
