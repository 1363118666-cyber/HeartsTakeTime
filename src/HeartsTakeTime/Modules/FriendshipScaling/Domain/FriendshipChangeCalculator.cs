using HeartsTakeTime.Core.Config;
using System;

namespace HeartsTakeTime.Modules.FriendshipScaling.Domain;

public sealed class FriendshipChangeCalculator
{
    private const int PointsPerHeart = 250;
    private const int MaximumConfiguredHeart = 14;

    public int ScaleChange(int currentPoints, int amount, ModConfig config, bool isDailyDecay)
    {
        if (!config.Enabled || amount == 0)
            return amount;

        return amount > 0
            ? this.ScalePositiveChange(currentPoints, amount, config)
            : ScaleNegativeChange(amount, config, isDailyDecay);
    }

    private int ScalePositiveChange(int currentPoints, int amount, ModConfig config)
    {
        var simulatedPoints = Math.Max(0L, currentPoints);
        var remaining = (long)amount;
        var scaledTotal = 0m;

        while (remaining > 0)
        {
            var heart = (int)Math.Min(MaximumConfiguredHeart, simulatedPoints / PointsPerHeart);
            var boundary = heart >= MaximumConfiguredHeart
                ? long.MaxValue
                : (heart + 1L) * PointsPerHeart;
            var segment = Math.Min(remaining, Math.Max(1L, boundary - simulatedPoints));

            scaledTotal += segment * GetPositiveMultiplier(heart, config);
            simulatedPoints += segment;
            remaining -= segment;
        }

        var scaled = RoundPositive(scaledTotal);
        return Math.Max(config.MinimumPositiveGain, scaled);
    }

    private static int ScaleNegativeChange(int amount, ModConfig config, bool isDailyDecay)
    {
        var magnitude = amount == int.MinValue
            ? 2147483648L
            : Math.Abs((long)amount);
        var multiplier = isDailyDecay
            ? config.DailyDecayMultiplier
            : config.OtherNegativeMultiplier;
        var scaledMagnitude = RoundNegativeMagnitude(magnitude * (decimal)multiplier);
        scaledMagnitude = Math.Max((long)config.MinimumNegativeLoss, scaledMagnitude);

        if (scaledMagnitude >= 2147483648L)
            return int.MinValue;

        return -(int)scaledMagnitude;
    }

    private static decimal GetPositiveMultiplier(int heart, ModConfig config)
    {
        return heart switch
        {
            <= 3 => (decimal)config.MultiplierHearts0To3,
            4 => (decimal)config.MultiplierHeart4,
            5 => (decimal)config.MultiplierHeart5,
            6 => (decimal)config.MultiplierHeart6,
            7 => (decimal)config.MultiplierHeart7,
            8 => (decimal)config.MultiplierHeart8,
            9 => (decimal)config.MultiplierHeart9,
            10 => (decimal)config.MultiplierHeart10,
            11 => (decimal)config.MultiplierHeart11,
            12 => (decimal)config.MultiplierHeart12,
            13 => (decimal)config.MultiplierHeart13,
            _ => (decimal)config.MultiplierHeart14AndAbove
        };
    }

    private static int RoundPositive(decimal value)
    {
        var rounded = Math.Round(value, MidpointRounding.AwayFromZero);
        return rounded >= int.MaxValue ? int.MaxValue : (int)rounded;
    }

    private static long RoundNegativeMagnitude(decimal value)
    {
        var rounded = Math.Round(value, MidpointRounding.AwayFromZero);
        return rounded >= 2147483648m ? 2147483648L : (long)rounded;
    }
}