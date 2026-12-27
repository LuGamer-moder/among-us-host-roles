using AmongUsHostRoles.Roles;
using Hazel;

namespace AmongUsHostRoles.Hosting;

public static class CustomRoleSync
{
    public static CustomRoleDefinition? Local { get; private set; }

    public static void Reset() => Local = null;

    public static void SendToOwner(PlayerControl player, CustomRoleDefinition definition)
    {
        if (!HostContext.IsHost || player == null || player.Data == null)
        {
            return;
        }

        if (player.PlayerId == PlayerControl.LocalPlayer.PlayerId)
        {
            Local = definition;
            return;
        }

        var writer = AmongUsClient.Instance.StartRpcImmediately(player.NetId, CustomRpcIds.SetRole, SendOption.Reliable, player.Data.ClientId);
        writer.Write((byte)definition.Id);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
    }

    public static void Receive(PlayerControl player, MessageReader reader)
    {
        if (player == null || player != PlayerControl.LocalPlayer)
        {
            return;
        }

        var roleId = (CustomRoleId)reader.ReadByte();
        Local = CustomRoleCatalog.Find(roleId);
    }
}
