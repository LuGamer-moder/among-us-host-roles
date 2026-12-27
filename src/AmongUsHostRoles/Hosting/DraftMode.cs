namespace AmongUsHostRoles.Hosting;

public static class DraftMode
{
    public static bool IsOn { get; private set; }

    public static void Set(bool enabled) => IsOn = enabled;

    public static void Toggle() => IsOn = !IsOn;

    public static void Log(string action) => HostRolesPlugin.Logger.LogInfo($"[DRAFT] {action}");
}
