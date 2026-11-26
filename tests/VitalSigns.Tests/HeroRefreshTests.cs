using VitalSigns.Core;
using Xunit;

namespace VitalSigns.Tests;

public class HeroRefreshTests
{
    [Fact]
    public void A_new_world_is_read_at_once()
    {
        var refresh = new HeroRefresh();

        refresh.IsDue(1, hasHero: true, now: 0);

        Assert.False(refresh.IsDue(1, hasHero: true, now: 0.1));
        Assert.True(refresh.IsDue(2, hasHero: true, now: 0.2));
    }

    [Fact]
    public void The_same_world_is_read_again_once_a_second()
    {
        var refresh = new HeroRefresh();

        refresh.IsDue(1, hasHero: true, now: 10);

        Assert.False(refresh.IsDue(1, hasHero: true, now: 10 + HeroRefresh.EverySeconds - 0.01));
        Assert.True(refresh.IsDue(1, hasHero: true, now: 10 + HeroRefresh.EverySeconds));
    }

    [Fact]
    public void A_world_with_no_player_yet_is_read_every_frame()
    {
        var refresh = new HeroRefresh();

        refresh.IsDue(1, hasHero: false, now: 0);

        Assert.True(refresh.IsDue(1, hasHero: false, now: 0.02));
    }

    [Fact]
    public void With_no_world_it_is_read_only_once_a_second()
    {
        var refresh = new HeroRefresh();

        refresh.IsDue(0, hasHero: false, now: 0);

        Assert.False(refresh.IsDue(0, hasHero: false, now: 0.5));
    }
}
