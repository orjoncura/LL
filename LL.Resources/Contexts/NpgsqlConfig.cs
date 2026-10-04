namespace LL.Resources.Contexts;

public static class NpgsqlConfig
{
    public static void EnableLegacyTimestampBehavior() =>
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
}
