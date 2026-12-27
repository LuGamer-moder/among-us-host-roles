using AmongUsHostRoles.Hosting;
using HarmonyLib;
using Hazel;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.HandleRpc))]
internal static class CustomRpcPatch
{
    private static bool Prefix(PlayerControl __instance, byte callId, MessageReader reader)
    {
        if (callId != CustomRpcIds.SetRole)
        {
            return true;
        }

        CustomRoleSync.Receive(__instance, reader);
        return false;
    }
}
