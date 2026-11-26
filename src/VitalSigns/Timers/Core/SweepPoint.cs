using System;

namespace VitalSigns.Timers.Core;

/// <summary>
/// When a weakly held list should drop what the game freed: each time it has doubled since the last sweep, so a sweep
/// costs about as much as what was added since the one before.
/// </summary>
public sealed class SweepPoint
{
    public const int Least = 256;

    private int _at = Least;

    public bool IsDue(int count) => count >= _at;

    /// <summary>After a sweep that left this many.</summary>
    public void Swept(int left) => _at = Math.Max(Least, left * 2);
}
