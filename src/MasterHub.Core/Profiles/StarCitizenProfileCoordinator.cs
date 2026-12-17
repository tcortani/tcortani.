using System;
using System.Collections.Generic;
using System.Linq;
using MasterHub.Core.StarCitizen;

namespace MasterHub.Core.Profiles;

/// <summary>
/// Product-specific Star Citizen profile policy. SmartProfileService still detects the game process;
/// this coordinator handles the in-game profile catalog and conservative vehicle-identity matching.
/// </summary>
public sealed class StarCitizenProfileCoordinator
{
    public const string ShipProfileId = "star-citizen-cockpit";
    public const string PersonalProfileId = "personal-controls";
    public const string DesktopProfileId = "windows-controls";
    public const string GroundRoverProfileId = "ground-rover";
    public const string SpeederBikeProfileId = "speeder-bike";
    public const string RacingProfileId = "racing-vehicle";
    public const string IndustrialProfileId = "industrial-mining";
    public const string CargoProfileId = "cargo-logistics";
    public const string GroundCombatProfileId = "ground-combat";
    public const string MedicalProfileId = "medical-ground";
    public const string PowerSuitProfileId = "power-suit";

    private static readonly string[] SelectorOrder =
    {
        ShipProfileId, PersonalProfileId, GroundRoverProfileId, SpeederBikeProfileId,
        RacingProfileId, IndustrialProfileId, CargoProfileId, GroundCombatProfileId,
        MedicalProfileId, PowerSuitProfileId
    };

    public static IReadOnlyList<string> SelectableProfileIds => SelectorOrder;

    private readonly object _gate = new();
    private bool _isStarCitizenForeground;

    public bool IsStarCitizenForeground
    {
        get { lock (_gate) return _isStarCitizenForeground; }
    }

    public static bool IsStarCitizenProfile(string? profileId) =>
        !string.IsNullOrWhiteSpace(profileId) &&
        SelectorOrder.Any(id => EqualsId(id, profileId));

    public static bool IsVehicleProfile(string? profileId) =>
        IsStarCitizenProfile(profileId) &&
        !EqualsId(profileId!, ShipProfileId) &&
        !EqualsId(profileId!, PersonalProfileId);

    /// <summary>
    /// Records a Smart Profile result. Any product Star Citizen profile is in-game;
    /// Windows Controls ends the game context.
    /// </summary>
    public string ObserveAutomaticProfileRequest(string profileId)
    {
        if (string.IsNullOrWhiteSpace(profileId))
            throw new ArgumentException("A profile ID is required.", nameof(profileId));

        lock (_gate)
        {
            if (IsStarCitizenProfile(profileId)) _isStarCitizenForeground = true;
            else if (EqualsId(profileId, DesktopProfileId)) _isStarCitizenForeground = false;
            return profileId;
        }
    }

    /// <summary>
    /// Resolve a live vehicle identity against profile-declared aliases. Longest matching aliases win,
    /// so a racing or combat variant is not swallowed by its generic vehicle family.
    /// Unknown, stale, or absent telemetry never guesses a profile.
    /// </summary>
    public bool TryResolveVehicleProfile(
        StarCitizenTelemetrySnapshot snapshot,
        IEnumerable<ProfileModel> profiles,
        out string profileId)
    {
        profileId = string.Empty;
        if (snapshot == null || snapshot.Status != StarCitizenTelemetryStatus.Live || profiles == null)
            return false;

        // Prefer the telemetry vehicle class over the display name: the latter may be user-customized.
        // Fall back to ShipName only when the canonical class field is absent.
        string classIdentity = NormalizeVehicleIdentity(snapshot.ShipClass ?? string.Empty);
        bool hasCanonicalClass = classIdentity.Length > 0;
        string identity = hasCanonicalClass
            ? classIdentity
            : NormalizeVehicleIdentity(snapshot.ShipName ?? string.Empty);
        if (identity.Length == 0) return false;

        var candidates = profiles
            .Where(p => IsVehicleProfile(p.Id))
            .SelectMany(p => (p.StarCitizenVehicleMatch ?? new List<string>())
                .Where(alias => !string.IsNullOrWhiteSpace(alias))
                .Select(alias => new { ProfileId = p.Id, Alias = NormalizeVehicleIdentity(alias) }))
            .Where(x => x.Alias.Length >= 3 && identity.Contains(x.Alias, StringComparison.Ordinal))
            .OrderByDescending(x => x.Alias.Length)
            .ToList();

        if (candidates.Count == 0)
        {
            // Only a non-empty canonical class is strong enough to trigger the Ship baseline.
            // A display name alone may be user-customized, so an unrecognized name never guesses.
            if (!hasCanonicalClass) return false;
            profileId = ShipProfileId;
            return true;
        }
        profileId = candidates[0].ProfileId;
        return true;
    }

    public bool TryResolveInGameToggle(string currentProfileId, string configuredTargetProfileId, out string targetProfileId)
    {
        lock (_gate)
        {
            targetProfileId = string.Empty;
            if (!_isStarCitizenForeground) return false;

            string expected;
            if (EqualsId(currentProfileId, ShipProfileId)) expected = PersonalProfileId;
            else if (EqualsId(currentProfileId, PersonalProfileId)) expected = ShipProfileId;
            else return false;

            if (!EqualsId(configuredTargetProfileId, expected)) return false;
            targetProfileId = expected;
            return true;
        }
    }

    public void RecordManualProfileSelection(string profileId)
    {
        if (string.IsNullOrWhiteSpace(profileId)) return;
        lock (_gate)
        {
            if (!IsStarCitizenProfile(profileId)) _isStarCitizenForeground = false;
        }
    }

    private static string NormalizeVehicleIdentity(string value) =>
        new((value ?? string.Empty).Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());

    private static bool EqualsId(string left, string right) =>
        string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}