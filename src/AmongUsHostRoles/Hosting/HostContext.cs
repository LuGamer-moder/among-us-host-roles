namespace AmongUsHostRoles.Hosting;

public static class HostContext
{
    public static bool IsHost => AmongUsClient.Instance != null && AmongUsClient.Instance.AmHost;
}
