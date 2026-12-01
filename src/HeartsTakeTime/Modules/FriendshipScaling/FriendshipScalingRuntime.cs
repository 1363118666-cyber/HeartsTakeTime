using System;
using HeartsTakeTime.Core.Config;
using HeartsTakeTime.Modules.FriendshipScaling.Domain;

namespace HeartsTakeTime.Modules.FriendshipScaling;

public sealed class FriendshipScalingRuntime
{
    private readonly ModConfig config;
    private readonly FriendshipChangeCalculator calculator;
    private readonly Action<string>? debugLog;

    public FriendshipScalingRuntime(ModConfig config, Action<string>? debugLog = null)
    {
        this.config = config;
        this.debugLog = debugLog;
        this.calculator = new FriendshipChangeCalculator();
    }

    public int Scale(int currentPoints, int amount, string? targetName = null)
    {
        if (amount == 0)
            return 0;

        var isDailyDecay = DailyDecayScope.IsActive;
        var scaled = this.calculator.ScaleChange(currentPoints, amount, this.config, isDailyDecay);

        if (this.config.DebugLogging)
        {
            this.debugLog?.Invoke(
                $"Friendship change for {targetName ?? "unknown"}: {amount} -> {scaled} " +
                $"at {currentPoints} points (daily decay: {isDailyDecay}).");
        }

        return scaled;
    }
}