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
    // Six game-aligned power levels (0..5) across the physical fader's full travel.
    // Five transitions are available; the bottom OFF zone remains separate.
    private const int DetentPercent = 20;
    private const int DetentHysteresisPercent = 2;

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

        // Add a 2% dead band around each detent boundary. A small sensor fluctuation
        // cannot repeatedly emit increase/decrease inputs while the fader rests on an edge.
        int detent = _lastDetent.Value;
        while (detent < 5 &&
               value >= detent * DetentPercent + (DetentPercent / 2) + DetentHysteresisPercent)
        {
            detent++;
        }
        while (detent > 0 &&
               value <= detent * DetentPercent - (DetentPercent / 2) - DetentHysteresisPercent)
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
        Math.Clamp((int)Math.Round(percent / (double)DetentPercent), 0, 5);
}
