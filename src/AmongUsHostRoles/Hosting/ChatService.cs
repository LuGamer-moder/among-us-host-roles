namespace AmongUsHostRoles.Hosting;

public static class ChatService
{
    public static void Send(string message)
    {
        HostRolesPlugin.Logger.LogInfo(message);
        if (HudManager.Instance != null && PlayerControl.LocalPlayer != null)
        {
            HudManager.Instance.Chat.AddChat(PlayerControl.LocalPlayer, message, false);
        }
    }
}
