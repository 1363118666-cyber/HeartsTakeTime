namespace HeartsTakeTime.Modules.FriendshipScaling.Domain;

public static class DailyDecayScope
{
    [System.ThreadStatic]
    private static int depth;

    public static bool IsActive => depth > 0;

    public static void Enter()
    {
        depth++;
    }

    public static void Exit()
    {
        if (depth > 0)
            depth--;
    }
}