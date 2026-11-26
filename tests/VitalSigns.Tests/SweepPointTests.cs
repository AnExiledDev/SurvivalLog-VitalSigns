using VitalSigns.Timers.Core;
using Xunit;

namespace VitalSigns.Tests;

public class SweepPointTests
{
    [Fact]
    public void A_small_list_is_not_swept()
    {
        var sweep = new SweepPoint();

        Assert.False(sweep.IsDue(SweepPoint.Least - 1));
        Assert.True(sweep.IsDue(SweepPoint.Least));
    }

    [Fact]
    public void The_next_sweep_waits_until_what_was_left_has_doubled()
    {
        var sweep = new SweepPoint();

        sweep.Swept(300);

        Assert.False(sweep.IsDue(599));
        Assert.True(sweep.IsDue(600));
    }

    [Fact]
    public void A_sweep_that_left_a_few_waits_for_the_least_size_again()
    {
        var sweep = new SweepPoint();

        sweep.Swept(10);

        Assert.False(sweep.IsDue(SweepPoint.Least - 1));
        Assert.True(sweep.IsDue(SweepPoint.Least));
    }
}
