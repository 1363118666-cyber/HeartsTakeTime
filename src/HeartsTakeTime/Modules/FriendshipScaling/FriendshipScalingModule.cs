using System;
using HeartsTakeTime.Core.Config;
using StardewModdingAPI;

namespace HeartsTakeTime.Modules.FriendshipScaling;

public sealed class FriendshipScalingModule
{
    public FriendshipScalingModule(ModConfig config, IMonitor monitor)
    {
        this.Runtime = new FriendshipScalingRuntime(
            config,
            message => monitor.Log(message, LogLevel.Info));
    }

    public FriendshipScalingRuntime Runtime { get; }
}