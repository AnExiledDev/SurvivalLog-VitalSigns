namespace VitalSigns.Core;

/// <summary>
/// When to read the player's id again for the stat difficulty: once a second, at once when the game makes a new world,
/// and on every frame while a world has no player yet, so a newly loaded save is scaled from its first frame.
/// </summary>
public sealed class HeroRefresh
{
    public const double EverySeconds = 1;

    private long _world;
    private double _nextAt;

    /// <param name="world">The world's address, 0 while there is none.</param>
    /// <param name="hasHero">Whether the last read found the player.</param>
    /// <param name="now">Seconds on a clock that only moves forward.</param>
    public bool IsDue(long world, bool hasHero, double now)
    {
        var isNewWorld = world != _world;
        var isWaitingForHero = world != 0 && !hasHero;

        if (!isNewWorld && !isWaitingForHero && now < _nextAt) return false;

        _world = world;
        _nextAt = now + EverySeconds;

        return true;
    }
}
