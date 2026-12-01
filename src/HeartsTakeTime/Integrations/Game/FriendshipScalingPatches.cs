using System;
using HeartsTakeTime.Modules.FriendshipScaling;
using HarmonyLib;
using StardewModdingAPI;

namespace HeartsTakeTime.Integrations.Game;

internal static class FriendshipScalingPatches
{
    public static bool Apply(
        string uniqueId,
        FriendshipScalingRuntime runtime,
        IMonitor monitor)
    {
        try
        {
            var harmony = new Harmony(uniqueId);
            ChangeFriendshipPatch.Apply(harmony, runtime, monitor);
            DailyDecayScopePatch.Apply(harmony);
            monitor.Log("Friendship scaling Harmony patches applied.", LogLevel.Trace);
            return true;
        }
        catch (Exception ex)
        {
            monitor.Log($"Failed to apply friendship scaling patches: {ex}", LogLevel.Error);
            return false;
        }
    }
}