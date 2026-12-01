using HeartsTakeTime.Modules.FriendshipScaling.Domain;
using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class DailyDecayScopeTests
{
    [Fact]
    public void Nested_entries_remain_active_until_every_scope_exits()
    {
        try
        {
            DailyDecayScope.Enter();
            DailyDecayScope.Enter();

            Assert.True(DailyDecayScope.IsActive);

            DailyDecayScope.Exit();
            Assert.True(DailyDecayScope.IsActive);

            DailyDecayScope.Exit();
            Assert.False(DailyDecayScope.IsActive);
        }
        finally
        {
            while (DailyDecayScope.IsActive)
                DailyDecayScope.Exit();
        }
    }

    [Fact]
    public void Exit_without_entry_does_not_make_scope_active_or_negative()
    {
        while (DailyDecayScope.IsActive)
            DailyDecayScope.Exit();

        DailyDecayScope.Exit();

        Assert.False(DailyDecayScope.IsActive);
    }
}