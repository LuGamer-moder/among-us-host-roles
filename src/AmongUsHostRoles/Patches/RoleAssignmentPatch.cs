using AmongUsHostRoles.Hosting;
using HarmonyLib;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(RoleManager), nameof(RoleManager.SelectRoles))]
internal static class RoleAssignmentPatch
{
    private static void Postfix()
    {
        if (!HostContext.IsHost)
        {
            return;
        }

        HostRoleManager.ResetRound();
        HostRoleManager.ApplyPending();
    }
}
