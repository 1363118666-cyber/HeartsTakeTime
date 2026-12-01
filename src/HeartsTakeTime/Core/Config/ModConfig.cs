namespace HeartsTakeTime.Core.Config;

public sealed class ModConfig
{
    public bool Enabled { get; set; } = true;

    public float MultiplierHearts0To3 { get; set; } = 1.0f;

    public float MultiplierHeart4 { get; set; } = 0.9f;

    public float MultiplierHeart5 { get; set; } = 0.8f;

    public float MultiplierHeart6 { get; set; } = 0.7f;

    public float MultiplierHeart7 { get; set; } = 0.45f;

    public float MultiplierHeart8 { get; set; } = 0.65f;

    public float MultiplierHeart9 { get; set; } = 0.4f;

    public float MultiplierHeart10 { get; set; } = 0.6f;

    public float MultiplierHeart11 { get; set; } = 0.6f;

    public float MultiplierHeart12 { get; set; } = 0.5f;

    public float MultiplierHeart13 { get; set; } = 0.3f;

    public float MultiplierHeart14AndAbove { get; set; } = 0.3f;

    public float DailyDecayMultiplier { get; set; } = 0.1f;

    public float OtherNegativeMultiplier { get; set; } = 0.5f;

    public int MinimumPositiveGain { get; set; } = 1;

    public int MinimumNegativeLoss { get; set; } = 1;

    public bool DebugLogging { get; set; }
}