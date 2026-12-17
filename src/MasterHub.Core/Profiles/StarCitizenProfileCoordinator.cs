using System;

namespace MasterHub.Core.Profiles;

/// <summary>
/// Product-specific Star Citizen profile policy. It owns only the in-game foreground context
/// and validates the Personal/Ship toggle; SmartProfileService remains the process watcher.
/// </summary>
public sealed class StarCitizenProfileCoordinator
{
    public const string ShipProfileId = "star-citizen-cockpit";
    public const string PersonalProfileId = "personal-controls";
    public const string DesktopProfileId = "windows-controls";

    private readonly object _gate = new();
    private bool _isStarCitizenForeground;
    private string _lastInGameProfileId = PersonalProfileId;

    public bool IsStarCitizenForeground
    {
        get { lock (_gate) return _isStarCitizenForeground; }
    }

    /// <summary>
    /// Records a Smart Profile result and returns the requested profile unchanged.
    /// The two product profiles define the game context; the desktop profile exits it.
    /// Other Smart Profile rules retain their existing behavior.
    /// </summary>
    public string ObserveAutomaticProfileRequest(string profileId)
    {
        if (string.IsNullOrWhiteSpace(profileId))
            throw new ArgumentException("A profile ID is required.", nameof(profileId));

        lock (_gate)
        {
            if (EqualsId(profileId, PersonalProfileId))
            {
                _isStarCitizenForeground = true;
                _lastInGameProfileId = PersonalProfileId;
            }
            else if (EqualsId(profileId, DesktopProfileId))
            {
                _isStarCitizenForeground = false;
            }
            return profileId;
        }
    }

    /// <summary>
    /// Accepts a configured GoToProfile only when it is the expected opposite in-game
    /// profile and Star Citizen is foreground. The caller must activate the result transiently.
    /// </summary>
    public bool TryResolveInGameToggle(string currentProfileId, string configuredTargetProfileId, out string targetProfileId)
    {
        lock (_gate)
        {
            targetProfileId = string.Empty;
            if (!_isStarCitizenForeground) return false;

            string expected;
            if (EqualsId(currentProfileId, ShipProfileId))
                expected = PersonalProfileId;
            else if (EqualsId(currentProfileId, PersonalProfileId))
                expected = ShipProfileId;
            else
                return false;

            if (!EqualsId(configuredTargetProfileId, expected)) return false;

            _lastInGameProfileId = expected;
            targetProfileId = expected;
            return true;
        }
    }

    /// <summary>Tracks explicit manual selection so a later valid toggle starts from the real deck state.</summary>
    public void RecordManualProfileSelection(string profileId)
    {
        if (string.IsNullOrWhiteSpace(profileId)) return;
        lock (_gate)
        {
            if (EqualsId(profileId, ShipProfileId) || EqualsId(profileId, PersonalProfileId))
                _lastInGameProfileId = profileId;
            else if (EqualsId(profileId, DesktopProfileId))
                _isStarCitizenForeground = false;
        }
    }

    private static bool EqualsId(string left, string right) =>
        string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}
