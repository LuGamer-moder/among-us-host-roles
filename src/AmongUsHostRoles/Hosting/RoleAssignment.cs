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
            ApplyDesync(player, definition.BaseRole, RoleTypes.Crewmate);
            return;
        }

        RoleManager.Instance.SetRole(player, definition.BaseRole);
        player.RpcSetRole(definition.BaseRole, true);
    }

    private static void ApplyDesync(PlayerControl player, RoleTypes playerRole, RoleTypes hostRole)
    {
        var hostId = PlayerControl.LocalPlayer.PlayerId;
        foreach (var seer in HostRoleManager.AllPlayers())
        {
            if (seer.PlayerId == hostId)
            {
                player.StartCoroutine(player.CoSetRole(hostRole, false));
                continue;
            }

            var roleForSeer = seer.PlayerId == player.PlayerId ? playerRole : RoleTypes.Scientist;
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
