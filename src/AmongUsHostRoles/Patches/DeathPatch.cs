using AmongUsHostRoles.Hosting;
using AmongUsHostRoles.Roles;
using HarmonyLib;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.MurderPlayer))]
internal static class DeathPatch
{
    private static void Postfix(PlayerControl __instance, PlayerControl target)
    {
        if (!HostContext.IsHost || target == null || target.Data == null || !target.Data.IsDead)
        {
            return;
        }

        if (DraftMode.IsOn)
        {
            return;
        }

        RoleAbilityService.WitnessKill(__instance, target);
        RoleAbilityService.CheckArsonistWin();
    }
}
