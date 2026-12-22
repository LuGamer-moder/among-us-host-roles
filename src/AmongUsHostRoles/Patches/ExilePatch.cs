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
        if (exiled == null || HostRoleManager.GetDefinition(exiled.PlayerId)?.Id != CustomRoleId.Jester)
        {
            return;
        }

        HostRoleManager.MarkJesterWon();
        ChatService.Send("Jester foi expulso e venceu a ronda!");
    }
}
