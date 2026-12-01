using System.Collections.Generic;

namespace HeartsTakeTime.Core.Config;

public static class ModConfigNormalizer
{
    private const float MinimumMultiplier = 0.01f;
    private const float MaximumMultiplier = 1.0f;

    public static IReadOnlyList<string> Normalize(ModConfig config)
    {
        var warnings = new List<string>();

        config.MultiplierHearts0To3 = NormalizeMultiplier(
            config.MultiplierHearts0To3,
            1.0f,
            nameof(config.MultiplierHearts0To3),
            warnings);
        config.MultiplierHeart4 = NormalizeMultiplier(
            config.MultiplierHeart4,
            0.9f,
            nameof(config.MultiplierHeart4),
            warnings);
        config.MultiplierHeart5 = NormalizeMultiplier(
            config.MultiplierHeart5,
            0.8f,
            nameof(config.MultiplierHeart5),
            warnings);
        config.MultiplierHeart6 = NormalizeMultiplier(
            config.MultiplierHeart6,
            0.7f,
            nameof(config.MultiplierHeart6),
            warnings);
        config.MultiplierHeart7 = NormalizeMultiplier(
            config.MultiplierHeart7,
            0.45f,
            nameof(config.MultiplierHeart7),
            warnings);
        config.MultiplierHeart8 = NormalizeMultiplier(
            config.MultiplierHeart8,
            0.65f,
            nameof(config.MultiplierHeart8),
            warnings);
        config.MultiplierHeart9 = NormalizeMultiplier(
            config.MultiplierHeart9,
            0.4f,
            nameof(config.MultiplierHeart9),
            warnings);
        config.MultiplierHeart10 = NormalizeMultiplier(
            config.MultiplierHeart10,
            0.6f,
            nameof(config.MultiplierHeart10),
            warnings);
        config.MultiplierHeart11 = NormalizeMultiplier(
            config.MultiplierHeart11,
            0.6f,
            nameof(config.MultiplierHeart11),
            warnings);
        config.MultiplierHeart12 = NormalizeMultiplier(
            config.MultiplierHeart12,
            0.5f,
            nameof(config.MultiplierHeart12),
            warnings);
        config.MultiplierHeart13 = NormalizeMultiplier(
            config.MultiplierHeart13,
            0.3f,
            nameof(config.MultiplierHeart13),
            warnings);
        config.MultiplierHeart14AndAbove = NormalizeMultiplier(
            config.MultiplierHeart14AndAbove,
            0.3f,
            nameof(config.MultiplierHeart14AndAbove),
            warnings);
        config.DailyDecayMultiplier = NormalizeMultiplier(
            config.DailyDecayMultiplier,
            0.1f,
            nameof(config.DailyDecayMultiplier),
            warnings);
        config.OtherNegativeMultiplier = NormalizeMultiplier(
            config.OtherNegativeMultiplier,
            0.5f,
            nameof(config.OtherNegativeMultiplier),
            warnings);

        if (config.MinimumPositiveGain < 1)
        {
            warnings.Add($"{nameof(config.MinimumPositiveGain)} must be at least 1; using 1.");
            config.MinimumPositiveGain = 1;
        }

        if (config.MinimumNegativeLoss < 1)
        {
            warnings.Add($"{nameof(config.MinimumNegativeLoss)} must be at least 1; using 1.");
            config.MinimumNegativeLoss = 1;
        }

        return warnings;
    }

    private static float NormalizeMultiplier(
        float value,
        float fallback,
        string name,
        List<string> warnings)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
        {
            warnings.Add($"{name} is not finite; using {fallback}.");
            return fallback;
        }

        var clamped = Math.Clamp(value, MinimumMultiplier, MaximumMultiplier);
        if (clamped != value)
            warnings.Add($"{name} is outside {MinimumMultiplier}..{MaximumMultiplier}; using {clamped}.");

        return clamped;
    }
}