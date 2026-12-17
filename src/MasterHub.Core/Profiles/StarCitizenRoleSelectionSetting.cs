namespace MasterHub.Core.Profiles;

/// <summary>Persisted manual role and station choice for one Star Citizen vehicle profile.</summary>
public sealed class StarCitizenRoleSelectionSetting
{
    public string JobId { get; set; } = "";
    public string StationId { get; set; } = "";
}
