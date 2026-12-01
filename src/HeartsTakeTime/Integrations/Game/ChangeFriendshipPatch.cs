using System;
using HarmonyLib;
using HeartsTakeTime.Modules.FriendshipScaling;
using StardewModdingAPI;
using StardewValley;

namespace HeartsTakeTime.Integrations.Game;

internal static class ChangeFriendshipPatch
{
    private static FriendshipScalingRuntime? runtime;
    private static IMonitor? monitor;

    public static void Apply(
        Harmony harmony,
        FriendshipScalingRuntime scalingRuntime,
        IMonitor modMonitor)
    {
        runtime = scalingRuntime;
        monitor = modMonitor;

        var target = AccessTools.Method(
            typeof(Farmer),
            nameof(Farmer.changeFriendship),
            new[] { typeof(int), typeof(NPC) });

        harmony.Patch(
            target,
            prefix: new HarmonyMethod(typeof(ChangeFriendshipPatch), nameof(Prefix)));
    }

    private static void Prefix(Farmer __instance, ref int amount, NPC n)
    {
        try
        {
            if (runtime is null || n is null || amount == 0)
                return;

            if (!__instance.friendshipData.TryGetValue(n.Name, out var friendship))
                return;

            amount = runtime.Scale(friendship.Points, amount, n.Name);
        }
        catch (Exception ex)
        {
            monitor?.Log(
                $"Failed to scale friendship change for '{n?.Name ?? "unknown"}'. " +
                $"The original amount will be used. Error: {ex}",
                LogLevel.Error);
        }
    }
}