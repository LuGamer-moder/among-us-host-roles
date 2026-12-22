using AmongUsHostRoles.Hosting;
using AmongUsHostRoles.Roles;
using HarmonyLib;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.MurderPlayer))]
internal static class DeathPatch
{
    private static void Postfix(PlayerControl target)
    {
        if (!HostContext.IsHost || target == null || target.Data == null || !target.Data.IsDead)
        {
            return;
        }

        var definition = HostRoleManager.GetDefinition(target.PlayerId);
        if (definition?.WinCondition != NeutralWinCondition.Death)
        {
            return;
        }

        HostRoleManager.MarkNeutralWin(definition.Id);
        ChatService.Send($"{definition.DisplayName} venceu a ronda!");
    }
}
