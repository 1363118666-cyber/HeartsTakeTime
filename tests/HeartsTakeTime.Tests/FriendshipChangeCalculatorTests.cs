using HeartsTakeTime.Core.Config;
using HeartsTakeTime.Modules.FriendshipScaling.Domain;
using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class FriendshipChangeCalculatorTests
{
    private readonly FriendshipChangeCalculator calculator = new();

    [Theory]
    [InlineData(0, 20, 20)]
    [InlineData(1000, 20, 18)]
    [InlineData(1250, 20, 16)]
    [InlineData(1500, 20, 14)]
    [InlineData(1750, 20, 9)]
    [InlineData(2000, 20, 13)]
    [InlineData(2250, 20, 8)]
    [InlineData(2500, 20, 12)]
    [InlineData(2750, 20, 12)]
    [InlineData(3000, 20, 10)]
    [InlineData(3250, 20, 6)]
    [InlineData(3500, 20, 6)]
    public void Positive_change_uses_the_multiplier_for_the_current_heart(
        int currentPoints,
        int amount,
        int expected)
    {
        var result = this.calculator.ScaleChange(currentPoints, amount, new ModConfig(), isDailyDecay: false);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Large_positive_change_crosses_multiple_heart_ranges()
    {
        var result = this.calculator.ScaleChange(750, 1000, new ModConfig(), isDailyDecay: false);

        Assert.Equal(850, result);
    }

    [Fact]
    public void Positive_change_at_heart_four_rounds_an_exact_half_up()
    {
        var result = this.calculator.ScaleChange(1000, 45, new ModConfig(), isDailyDecay: false);

        Assert.Equal(41, result);
    }
    [Fact]
    public void Positive_change_rounds_half_away_from_zero()
    {
        var result = this.calculator.ScaleChange(3000, 5, new ModConfig(), isDailyDecay: false);

        Assert.Equal(3, result);
    }

    [Fact]
    public void Positive_change_never_rounds_a_real_gain_to_zero()
    {
        var result = this.calculator.ScaleChange(3250, 1, new ModConfig(), isDailyDecay: false);

        Assert.Equal(1, result);
    }

    [Theory]
    [InlineData(-40, -20)]
    [InlineData(-30, -15)]
    [InlineData(-8, -4)]
    [InlineData(-1, -1)]
    public void Other_negative_change_uses_half_multiplier_with_minimum_loss(
        int amount,
        int expected)
    {
        var result = this.calculator.ScaleChange(2500, amount, new ModConfig(), isDailyDecay: false);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(-20, -2)]
    [InlineData(-8, -1)]
    [InlineData(-2, -1)]
    [InlineData(-1, -1)]
    public void Daily_decay_uses_ten_percent_multiplier_with_minimum_loss(
        int amount,
        int expected)
    {
        var result = this.calculator.ScaleChange(2500, amount, new ModConfig(), isDailyDecay: true);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Disabled_config_returns_positive_and_negative_amounts_unchanged()
    {
        var config = new ModConfig { Enabled = false };

        Assert.Equal(20, this.calculator.ScaleChange(2500, 20, config, isDailyDecay: false));
        Assert.Equal(-20, this.calculator.ScaleChange(2500, -20, config, isDailyDecay: true));
    }

    [Fact]
    public void Zero_is_never_scaled()
    {
        var result = this.calculator.ScaleChange(2500, 0, new ModConfig(), isDailyDecay: false);

        Assert.Equal(0, result);
    }

    [Fact]
    public void Int_minimum_value_does_not_overflow_when_scaled()
    {
        var result = this.calculator.ScaleChange(2500, int.MinValue, new ModConfig(), isDailyDecay: false);

        Assert.Equal(-1073741824, result);
    }
}