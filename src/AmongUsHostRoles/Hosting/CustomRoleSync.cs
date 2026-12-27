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

    public static void ReceiveRole(PlayerControl player, MessageReader reader)
    {
        if (player == null || player != PlayerControl.LocalPlayer)
        {
            return;
        }

        var roleId = (CustomRoleId)reader.ReadByte();
        Local = CustomRoleCatalog.Find(roleId);
    }

    public static void SendAbilityToHost(PlayerControl target)
    {
        if (target == null || PlayerControl.LocalPlayer == null)
        {
            return;
        }

        var writer = AmongUsClient.Instance.StartRpcImmediately(PlayerControl.LocalPlayer.NetId, CustomRpcIds.UseAbility, SendOption.Reliable, AmongUsClient.Instance.HostId);
        writer.Write(target.PlayerId);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
    }

    public static void SendResult(PlayerControl player, string message)
    {
        if (player == null || player.Data == null)
        {
            return;
        }

        if (player.PlayerId == PlayerControl.LocalPlayer.PlayerId)
        {
            ChatService.Send(message);
            return;
        }

        var writer = AmongUsClient.Instance.StartRpcImmediately(player.NetId, CustomRpcIds.AbilityResult, SendOption.Reliable, player.Data.ClientId);
        writer.Write(message);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
    }

    public static void ReceiveResult(MessageReader reader) => ChatService.Send(reader.ReadString());
}
