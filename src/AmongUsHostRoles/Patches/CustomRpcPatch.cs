using AmongUsHostRoles.Hosting;
using HarmonyLib;
using Hazel;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.HandleRpc))]
internal static class CustomRpcPatch
{
    private static bool Prefix(PlayerControl __instance, byte callId, MessageReader reader)
    {
        if (callId == CustomRpcIds.SetRole)
        {
            CustomRoleSync.ReceiveRole(__instance, reader);
            return false;
        }

        if (callId == CustomRpcIds.UseAbility && HostContext.IsHost)
        {
            var targetId = reader.ReadByte();
            var target = HostRoleManager.AllPlayers().FirstOrDefault(player => player.PlayerId == targetId);
            if (target != null)
            {
                RoleAbilityService.HandleButton(__instance, target);
            }
            return false;
        }

        if (callId == CustomRpcIds.AbilityResult)
        {
            CustomRoleSync.ReceiveResult(reader);
            return false;
        }

        return true;
    }
}
