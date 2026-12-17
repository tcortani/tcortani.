namespace MasterHub.Core.StarCitizen;

/// <summary>
/// Converts absolute Creator Kit slider samples into safe relative Star Citizen detents.
/// The bottom OFF zone disengages output; a wider engage threshold provides hysteresis.
/// The first sample after startup, profile changes, or game refocus is pickup-only.
/// </summary>
public sealed class StarCitizenFaderPickupState
{
    public const int DisengageThreshold = 5;
    public const int EngageThreshold = 8;
    private const int DetentPercent = 10;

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

        int detent = ToDetent(value);
        if (!_lastDetent.HasValue)
        {
            _lastDetent = detent;
            return null;
        }

        int delta = detent - _lastDetent.Value;
        _lastDetent = detent;
        return delta;
    }

    public void Reset()
    {
        _engaged = false;
        _lastDetent = null;
    }

    private static int ToDetent(int percent) =>
        Math.Clamp((int)Math.Round(percent / (double)DetentPercent), 0, 10);
}
