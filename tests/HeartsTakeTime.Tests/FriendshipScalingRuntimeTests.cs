using System.Collections.Generic;
using HeartsTakeTime.Core.Config;
using HeartsTakeTime.Modules.FriendshipScaling;
using HeartsTakeTime.Modules.FriendshipScaling.Domain;
using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class FriendshipScalingRuntimeTests
{
    [Fact]
    public void Positive_change_uses_current_points_and_curve()
    {
        var config = new ModConfig();
        var runtime = new FriendshipScalingRuntime(config);

        var result = runtime.Scale(currentPoints: 1750, amount: 20, targetName: "Abigail");

        Assert.Equal(9, result);
    }

    [Fact]
    public void Daily_decay_uses_daily_multiplier_inside_scope()
    {
        var config = new ModConfig();
        var runtime = new FriendshipScalingRuntime(config);

        try
        {
            DailyDecayScope.Enter();
            var result = runtime.Scale(currentPoints: 2500, amount: -20, targetName: "Abigail");
            Assert.Equal(-2, result);
        }
        finally
        {
            while (DailyDecayScope.IsActive)
                DailyDecayScope.Exit();
        }
    }

    [Fact]
    public void Normal_negative_change_uses_event_multiplier_outside_scope()
    {
        var config = new ModConfig();
        var runtime = new FriendshipScalingRuntime(config);

        var result = runtime.Scale(currentPoints: 2500, amount: -40, targetName: "Abigail");

        Assert.Equal(-20, result);
    }

    [Fact]
    public void Disabled_config_preserves_amount()
    {
        var config = new ModConfig { Enabled = false };
        var runtime = new FriendshipScalingRuntime(config);

        Assert.Equal(20, runtime.Scale(1750, 20, "Abigail"));
        Assert.Equal(-20, runtime.Scale(2500, -20, "Abigail"));
    }

    [Fact]
    public void Debug_logging_reports_the_scaled_change_without_affecting_result()
    {
        var messages = new List<string>();
        var config = new ModConfig { DebugLogging = true };
        var runtime = new FriendshipScalingRuntime(config, messages.Add);

        var result = runtime.Scale(2000, 20, "Abigail");

        Assert.Equal(13, result);
        var message = Assert.Single(messages);
        Assert.Contains("Abigail", message);
        Assert.Contains("20", message);
        Assert.Contains("13", message);
    }
}