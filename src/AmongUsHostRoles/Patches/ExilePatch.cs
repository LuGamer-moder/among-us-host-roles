using AmongUsHostRoles.Hosting;
using AmongUsHostRoles.Roles;
using HarmonyLib;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(ExileController), nameof(ExileController.WrapUp))]
internal static class ExilePatch
{
    private static void Postfix(ExileController __instance)
    {
        if (!HostContext.IsHost)
        {
            return;
        }

        if (DraftMode.IsOn)
        {
            return;
        }

        var exiled = __instance.initData?.networkedPlayer;
        if (exiled == null)
        {
            return;
        }

        if (RoleAbilityService.IsExecutionerTarget(exiled.PlayerId))
        {
            HostRoleManager.MarkNeutralWin(CustomRoleId.Executioner);
            ChatService.Send("Executioner venceu a ronda porque o alvo foi expulso.");
            return;
        }

        RoleAbilityService.CheckArsonistWin();
    }
}
