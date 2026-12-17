using System;
using System.Collections.Generic;
using System.Linq;

namespace MasterHub.Core.Profiles;

public sealed record StarCitizenStationOption(string Id, string Name);

public sealed record StarCitizenJobOption(
    string Id,
    string Name,
    IReadOnlyList<StarCitizenStationOption> Stations,
    bool RequiresManualVerification);

/// <summary>
/// Manual job/station selection layered under the main vehicle profile selector.
/// Selections are stored per vehicle profile; the coordinator never guesses a crew role
/// from telemetry because the current game feed does not identify the active operator seat.
/// </summary>
public sealed class StarCitizenRoleSelectionCoordinator
{
    private static StarCitizenStationOption Station(string id, string name) => new(id, name);
    private static StarCitizenJobOption Job(string id, string name, bool manual, params StarCitizenStationOption[] stations) =>
        new(id, name, stations, manual);

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<StarCitizenJobOption>> Catalog =
        new Dictionary<string, IReadOnlyList<StarCitizenJobOption>>(StringComparer.OrdinalIgnoreCase)
        {
            [StarCitizenProfileCoordinator.ShipProfileId] = new[]
            {
                Job("pilot", "Pilot", false, Station("pilot-seat", "Pilot Seat")),
                Job("copilot-systems", "Co-Pilot / Systems Officer", true, Station("copilot-station", "Co-Pilot / Systems Station")),
                Job("engineering", "Engineering", true, Station("engineering-station", "Engineering Station")),
                Job("turret-gunner", "Turret Gunner", true,
                    Station("turret-1", "Turret 1"), Station("turret-2", "Turret 2"),
                    Station("turret-3", "Turret 3"), Station("turret-4", "Turret 4")),
                Job("salvage-operator", "Salvage Operator", true,
                    Station("salvage-operator", "Salvage Operator Station"), Station("salvage-remote-turret", "Remote Salvage Turret")),
                Job("electronic-warfare", "Electronic Warfare & Interdiction", true,
                    Station("ewar-systems", "E-Warfare / Systems Station")),
                Job("bombardier", "Bombing & Ordnance", true,
                    Station("bombardier", "Bombardier Station"))
            },
            [StarCitizenProfileCoordinator.PersonalProfileId] = new[]
            {
                Job("on-foot", "On Foot", false, Station("on-foot", "On Foot"))
            },
            [StarCitizenProfileCoordinator.GroundRoverProfileId] = new[]
            {
                Job("driver", "Driver", false, Station("driver-seat", "Driver Seat"))
            },
            [StarCitizenProfileCoordinator.SpeederBikeProfileId] = new[]
            {
                Job("driver", "Rider / Driver", false, Station("rider-seat", "Rider Seat"))
            },
            [StarCitizenProfileCoordinator.RacingProfileId] = new[]
            {
                Job("driver", "Racing Driver", false, Station("driver-seat", "Driver Seat"))
            },
            [StarCitizenProfileCoordinator.IndustrialProfileId] = new[]
            {
                Job("mining-operator", "Mining Operator", true, Station("mining-seat", "Mining Operator Seat")),
                Job("driver", "Vehicle Driver", false, Station("driver-seat", "Driver Seat"))
            },
            [StarCitizenProfileCoordinator.CargoProfileId] = new[]
            {
                Job("cargo-operator", "Cargo Operator", true,
                    Station("tractor-beam", "Tractor Beam Station"), Station("cargo-station", "Cargo Station")),
                Job("driver", "Vehicle Driver", false, Station("driver-seat", "Driver Seat"))
            },
            [StarCitizenProfileCoordinator.GroundCombatProfileId] = new[]
            {
                Job("driver", "Driver", false, Station("driver-seat", "Driver Seat")),
                Job("turret-gunner", "Turret Gunner", true,
                    Station("remote-turret", "Remote Turret"), Station("crew-turret", "Crew Turret"))
            },
            [StarCitizenProfileCoordinator.MedicalProfileId] = new[]
            {
                Job("medical-operator", "Medical Operator", true, Station("medical-station", "Medical Station")),
                Job("driver", "Vehicle Driver", false, Station("driver-seat", "Driver Seat"))
            },
            [StarCitizenProfileCoordinator.PowerSuitProfileId] = new[]
            {
                Job("power-suit-operator", "Power Suit Operator", false, Station("suit-controls", "Suit Controls"))
            }
        };

    private readonly IDictionary<string, StarCitizenRoleSelectionSetting> _saved;
    private string _vehicleProfileId = "";
    private string _selectionKey = "";
    private string _activeJobId = "";
    private string _activeStationId = "";
    private int _pendingJobIndex = -1;
    private int _pendingStationIndex = -1;

    public StarCitizenRoleSelectionCoordinator(IDictionary<string, StarCitizenRoleSelectionSetting>? saved = null)
    {
        _saved = saved ?? new Dictionary<string, StarCitizenRoleSelectionSetting>(StringComparer.OrdinalIgnoreCase);
    }

    public string VehicleProfileId => _vehicleProfileId;
    public IReadOnlyList<StarCitizenJobOption> AvailableJobs =>
        Catalog.TryGetValue(_vehicleProfileId, out var jobs) ? jobs : Array.Empty<StarCitizenJobOption>();
    public StarCitizenJobOption? ActiveJob => AvailableJobs.FirstOrDefault(x => EqualsId(x.Id, _activeJobId));
    public StarCitizenStationOption? ActiveStation => ActiveJob?.Stations.FirstOrDefault(x => EqualsId(x.Id, _activeStationId));
    public StarCitizenJobOption? PendingJob => _pendingJobIndex >= 0 && _pendingJobIndex < AvailableJobs.Count
        ? AvailableJobs[_pendingJobIndex] : null;
    public StarCitizenStationOption? PendingStation => ActiveJob is { } job && _pendingStationIndex >= 0 && _pendingStationIndex < job.Stations.Count
        ? job.Stations[_pendingStationIndex] : null;
    public bool HasPendingJobPreview => _pendingJobIndex >= 0;
    public bool HasPendingStationPreview => _pendingStationIndex >= 0;
    public int PendingJobIndex => _pendingJobIndex;
    public int PendingStationIndex => _pendingStationIndex;

    public void SelectVehicle(string? profileId, string? vehicleIdentity = null)
    {
        _vehicleProfileId = profileId ?? "";
        string normalizedIdentity = NormalizeIdentity(vehicleIdentity ?? "");
        _selectionKey = normalizedIdentity.Length == 0
            ? _vehicleProfileId
            : _vehicleProfileId + "|" + normalizedIdentity;
        _pendingJobIndex = -1;
        _pendingStationIndex = -1;

        var jobs = AvailableJobs;
        if (jobs.Count == 0)
        {
            _activeJobId = "";
            _activeStationId = "";
            return;
        }

        if (_saved.TryGetValue(_selectionKey, out var saved) &&
            !string.IsNullOrWhiteSpace(saved.JobId))
        {
            var savedJob = jobs.FirstOrDefault(x => EqualsId(x.Id, saved.JobId));
            if (savedJob != null && savedJob.Stations.Count > 0)
            {
                var savedStation = savedJob.Stations.FirstOrDefault(x => EqualsId(x.Id, saved.StationId));
                _activeJobId = savedJob.Id;
                _activeStationId = (savedStation ?? savedJob.Stations[0]).Id;
                return;
            }
        }

        _activeJobId = jobs[0].Id;
        _activeStationId = jobs[0].Stations[0].Id;
    }

    public StarCitizenJobOption? PreviewJob(int delta)
    {
        var jobs = AvailableJobs;
        if (delta == 0 || jobs.Count < 2) return null;
        int current = _pendingJobIndex >= 0
            ? _pendingJobIndex
            : Math.Max(0, IndexOf(jobs, _activeJobId));
        _pendingJobIndex = Wrap(current + delta, jobs.Count);
        _pendingStationIndex = -1;
        return jobs[_pendingJobIndex];
    }

    public bool ConfirmJob()
    {
        var job = PendingJob;
        if (job == null || job.Stations.Count == 0) return false;
        _activeJobId = job.Id;
        _activeStationId = job.Stations[0].Id;
        _pendingJobIndex = -1;
        _pendingStationIndex = -1;
        SaveActiveSelection();
        return true;
    }

    public StarCitizenStationOption? PreviewStation(int delta)
    {
        if (delta == 0 || HasPendingJobPreview || ActiveJob is not { } job || job.Stations.Count < 2)
            return null;
        int current = _pendingStationIndex >= 0
            ? _pendingStationIndex
            : Math.Max(0, job.Stations.ToList().FindIndex(x => EqualsId(x.Id, _activeStationId)));
        _pendingStationIndex = Wrap(current + delta, job.Stations.Count);
        return job.Stations[_pendingStationIndex];
    }

    public bool ConfirmStation()
    {
        var station = PendingStation;
        if (station == null) return false;
        _activeStationId = station.Id;
        _pendingStationIndex = -1;
        SaveActiveSelection();
        return true;
    }

    public void CancelPreview()
    {
        _pendingJobIndex = -1;
        _pendingStationIndex = -1;
    }

    private void SaveActiveSelection()
    {
        if (string.IsNullOrWhiteSpace(_vehicleProfileId) ||
            string.IsNullOrWhiteSpace(_activeJobId) ||
            string.IsNullOrWhiteSpace(_activeStationId)) return;
        _saved[_selectionKey] = new StarCitizenRoleSelectionSetting
        {
            JobId = _activeJobId,
            StationId = _activeStationId
        };
    }

    private static int IndexOf(IReadOnlyList<StarCitizenJobOption> jobs, string id)
    {
        for (int i = 0; i < jobs.Count; i++)
            if (EqualsId(jobs[i].Id, id)) return i;
        return 0;
    }

    private static int Wrap(int index, int count) => (index % count + count) % count;
    private static string NormalizeIdentity(string value) =>
        new(value.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
    private static bool EqualsId(string? left, string? right) =>
        string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Candidate continuous functions for the five physical faders. Labels are advisory only:
/// a role with an unverified game binding remains TargetType.None and displays BIND REQUIRED.
/// </summary>
public static class StarCitizenRoleFaderCatalog
{
    private static readonly string[] Empty = { "", "", "", "", "" };

    public static IReadOnlyList<string> GetFunctionLabels(string? jobId, string? stationId = null)
    {
        if (string.Equals(jobId, "pilot", StringComparison.OrdinalIgnoreCase))
            return new[] { "", "", "WEAPONS TOGGLE", "SHIP SPEED LIMITER", "ACCELERATION LIMITER" };
        if (string.Equals(jobId, "turret-gunner", StringComparison.OrdinalIgnoreCase))
            return new[] { "TURRET SPEED LIMITER", "OPTIC ZOOM", "", "", "" };
        if (string.Equals(jobId, "salvage-operator", StringComparison.OrdinalIgnoreCase))
        {
            if (string.Equals(stationId, "salvage-remote-turret", StringComparison.OrdinalIgnoreCase))
                return new[] { "TURRET SPEED LIMITER", "OPTIC ZOOM", "", "", "" };
            return new[] { "SALVAGE BEAM SPACING", "TRACTOR BEAM DISTANCE", "", "", "" };
        }
        if (string.Equals(jobId, "cargo-operator", StringComparison.OrdinalIgnoreCase))
            return string.Equals(stationId, "tractor-beam", StringComparison.OrdinalIgnoreCase)
                ? new[] { "TRACTOR BEAM DISTANCE", "", "", "", "" }
                : Empty;
        if (string.Equals(jobId, "mining-operator", StringComparison.OrdinalIgnoreCase))
            return new[] { "MINING LASER POWER", "", "", "", "" };
        if (string.Equals(jobId, "driver", StringComparison.OrdinalIgnoreCase))
            return new[] { "VEHICLE SPEED", "BRAKE MODULATION", "STEERING AXIS (IF SUPPORTED)", "", "" };
        if (string.Equals(jobId, "power-suit-operator", StringComparison.OrdinalIgnoreCase))
            return new[] { "MOVEMENT SPEED", "TOOL CONTROL (IF SUPPORTED)", "", "", "" };
        return Empty;
    }
}
