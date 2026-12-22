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

        var exiled = __instance.initData?.networkedPlayer;
        if (exiled == null)
        {
            return;
        }

        var definition = HostRoleManager.GetDefinition(exiled.PlayerId);
        if (definition == null || definition.WinCondition is not (NeutralWinCondition.Exile or NeutralWinCondition.Death))
        {
            return;
        }

        HostRoleManager.MarkNeutralWin(definition.Id);
        ChatService.Send($"{definition.DisplayName} venceu a ronda!");
    }
}
