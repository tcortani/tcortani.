namespace MasterHub.Core.StarCitizen;

/// <summary>
/// Converts absolute Creator Kit slider samples into safe relative Star Citizen detents.
/// Star Citizen's six-position power bars are represented as six physical positions (five
/// transitions). The bottom OFF zone disengages output; a wider engage threshold provides
/// hysteresis. The first sample after startup, profile changes, or game refocus is pickup-only.
/// </summary>
public sealed class StarCitizenFaderPickupState
{
    public const int DisengageThreshold = 5;
    public const int EngageThreshold = 8;
    public const int DetentCount = 6;
    private const double DetentHysteresisPercent = 2.0;

    private bool _engaged;
    private int? _lastDetent;

    public bool IsEngaged => _engaged;

    /// <summary>Returns a relative detent delta. Null means OFF, pickup, or no change.</summary>
    public int? Observe(int percent)
    {
        int value = Math.Clamp(percent, 0, 100);

        if (_engaged && value <= DisengageThreshold)
        {
            Reset();
            return null;
        }

        if (!_engaged)
        {
            if (value < EngageThreshold) return null;
            _engaged = true;
            _lastDetent = ToDetent(value);
            return null;
        }

        if (!_lastDetent.HasValue)
        {
            _lastDetent = ToDetent(value);
            return null;
        }

        // Six stable positions across the fader travel. A 2% dead band around each
        // transition prevents small sensor fluctuations from repeating key presses.
        int detent = _lastDetent.Value;
        double interval = 100.0 / (DetentCount - 1);
        while (detent < DetentCount - 1 &&
               value >= ((detent + 0.5) * interval) + DetentHysteresisPercent)
        {
            detent++;
        }
        while (detent > 0 &&
               value <= ((detent - 0.5) * interval) - DetentHysteresisPercent)
        {
            detent--;
        }

        int delta = detent - _lastDetent.Value;
        _lastDetent = detent;
        return delta == 0 ? null : delta;
    }

    public void Reset()
    {
        _engaged = false;
        _lastDetent = null;
    }

    private static int ToDetent(int percent) =>
        Math.Clamp((int)Math.Round(percent / 100.0 * (DetentCount - 1)), 0, DetentCount - 1);
}
