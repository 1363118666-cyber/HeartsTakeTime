using HeartsTakeTime.Core.Config;
using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class ConfigTests
{
    [Fact]
    public void Defaults_match_the_approved_relationship_curve()
    {
        var config = new ModConfig();

        Assert.True(config.Enabled);
        Assert.Equal(1.0f, config.MultiplierHearts0To3);
        Assert.Equal(0.9f, config.MultiplierHeart4);
        Assert.Equal(0.8f, config.MultiplierHeart5);
        Assert.Equal(0.7f, config.MultiplierHeart6);
        Assert.Equal(0.45f, config.MultiplierHeart7);
        Assert.Equal(0.65f, config.MultiplierHeart8);
        Assert.Equal(0.4f, config.MultiplierHeart9);
        Assert.Equal(0.6f, config.MultiplierHeart10);
        Assert.Equal(0.6f, config.MultiplierHeart11);
        Assert.Equal(0.5f, config.MultiplierHeart12);
        Assert.Equal(0.3f, config.MultiplierHeart13);
        Assert.Equal(0.3f, config.MultiplierHeart14AndAbove);
        Assert.Equal(0.1f, config.DailyDecayMultiplier);
        Assert.Equal(0.5f, config.OtherNegativeMultiplier);
        Assert.Equal(1, config.MinimumPositiveGain);
        Assert.Equal(1, config.MinimumNegativeLoss);
        Assert.False(config.DebugLogging);
    }
}