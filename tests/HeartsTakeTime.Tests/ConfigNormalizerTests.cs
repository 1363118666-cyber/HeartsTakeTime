using HeartsTakeTime.Core.Config;
using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class ConfigNormalizerTests
{
    [Fact]
    public void Normalize_clamps_multipliers_to_supported_range()
    {
        var config = new ModConfig
        {
            MultiplierHeart4 = -1f,
            MultiplierHeart5 = 2f,
            DailyDecayMultiplier = 0f,
            OtherNegativeMultiplier = 4f
        };

        var warnings = ModConfigNormalizer.Normalize(config);

        Assert.Equal(0.01f, config.MultiplierHeart4);
        Assert.Equal(1f, config.MultiplierHeart5);
        Assert.Equal(0.01f, config.DailyDecayMultiplier);
        Assert.Equal(1f, config.OtherNegativeMultiplier);
        Assert.NotEmpty(warnings);
    }

    [Fact]
    public void Normalize_replaces_non_finite_multiplier_with_default()
    {
        var config = new ModConfig
        {
            MultiplierHeart6 = float.NaN,
            MultiplierHeart7 = float.PositiveInfinity
        };

        ModConfigNormalizer.Normalize(config);

        Assert.Equal(0.7f, config.MultiplierHeart6);
        Assert.Equal(0.45f, config.MultiplierHeart7);
    }

    [Fact]
    public void Normalize_raises_minimum_changes_to_one()
    {
        var config = new ModConfig
        {
            MinimumPositiveGain = 0,
            MinimumNegativeLoss = -5
        };

        ModConfigNormalizer.Normalize(config);

        Assert.Equal(1, config.MinimumPositiveGain);
        Assert.Equal(1, config.MinimumNegativeLoss);
    }

    [Fact]
    public void Normalize_keeps_valid_configuration_unchanged_without_warnings()
    {
        var config = new ModConfig();
        var expectedHeart7 = config.MultiplierHeart7;

        var warnings = ModConfigNormalizer.Normalize(config);

        Assert.Empty(warnings);
        Assert.Equal(expectedHeart7, config.MultiplierHeart7);
    }
}