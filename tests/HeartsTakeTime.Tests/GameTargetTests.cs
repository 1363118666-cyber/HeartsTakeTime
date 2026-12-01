using System;
using System.Reflection;
using StardewValley;
using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class GameTargetTests
{
    [Fact]
    public void Change_friendship_target_has_expected_signature()
    {
        var method = typeof(Farmer).GetMethod(
            "changeFriendship",
            BindingFlags.Instance | BindingFlags.Public,
            binder: null,
            types: new[] { typeof(int), typeof(NPC) },
            modifiers: null);

        Assert.NotNull(method);
        Assert.Equal(typeof(void), method.ReturnType);
    }

    [Fact]
    public void Daily_friendship_reset_target_exists()
    {
        var method = typeof(Farmer).GetMethod(
            "resetFriendshipsForNewDay",
            BindingFlags.Instance | BindingFlags.Public,
            binder: null,
            types: Type.EmptyTypes,
            modifiers: null);

        Assert.NotNull(method);
        Assert.Equal(typeof(void), method.ReturnType);
    }
}