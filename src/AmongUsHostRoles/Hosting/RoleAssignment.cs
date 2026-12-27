using AmongUs.GameOptions;
using AmongUsHostRoles.Roles;
using Hazel;

namespace AmongUsHostRoles.Hosting;

public static class RoleAssignment
{
    public static void Apply(PlayerControl player, CustomRoleDefinition definition)
    {
        if (!HostContext.IsHost)
        {
            return;
        }

        if (definition.DesyncImpostor)
        {
            ApplyDesync(player, definition.BaseRole, RoleTypes.Crewmate, RoleTypes.Scientist);
            CustomRoleSync.SendToOwner(player, definition);
            return;
        }

        ApplyDesync(player, definition.BaseRole, RoleTypes.Crewmate, RoleTypes.Crewmate);
        CustomRoleSync.SendToOwner(player, definition);
    }

    private static void ApplyDesync(PlayerControl player, RoleTypes playerRole, RoleTypes hostRole, RoleTypes otherRole)
    {
        var hostId = PlayerControl.LocalPlayer.PlayerId;
        foreach (var seer in HostRoleManager.AllPlayers())
        {
            var roleForSeer = seer.PlayerId == hostId ? hostRole : seer.PlayerId == player.PlayerId ? playerRole : otherRole;
            RpcSetRoleDesync(player, roleForSeer, seer.Data.ClientId);
        }
    }

    private static void RpcSetRoleDesync(PlayerControl player, RoleTypes role, int clientId)
    {
        if (AmongUsClient.Instance.ClientId == clientId)
        {
            player.StartCoroutine(player.CoSetRole(role, false));
            return;
        }

        var writer = AmongUsClient.Instance.StartRpcImmediately(player.NetId, (byte)RpcCalls.SetRole, SendOption.Reliable, clientId);
        writer.Write((ushort)role);
        writer.Write(false);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
    }
}
