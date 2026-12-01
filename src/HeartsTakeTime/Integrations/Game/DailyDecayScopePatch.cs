using System;
using HarmonyLib;
using HeartsTakeTime.Modules.FriendshipScaling.Domain;
using StardewValley;

namespace HeartsTakeTime.Integrations.Game;

internal static class DailyDecayScopePatch
{
    public static void Apply(Harmony harmony)
    {
        var target = AccessTools.Method(typeof(Farmer), nameof(Farmer.resetFriendshipsForNewDay));
        harmony.Patch(
            target,
            prefix: new HarmonyMethod(typeof(DailyDecayScopePatch), nameof(Prefix)),
            finalizer: new HarmonyMethod(typeof(DailyDecayScopePatch), nameof(Finalizer)));
    }

    private static void Prefix()
    {
        DailyDecayScope.Enter();
    }

    private static Exception? Finalizer(Exception? __exception)
    {
        DailyDecayScope.Exit();
        return __exception;
    }
}