using AmongUsHostRoles.Hosting;
using AmongUsHostRoles.Roles;
using HarmonyLib;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CheckMurder))]
internal static class KillPatch
{
    private static bool Prefix(PlayerControl __instance, PlayerControl target)
    {
        if (!HostContext.IsHost)
        {
            return true;
        }

        if (DraftMode.IsOn)
        {
            DraftMode.Log($"Abate de {__instance.Data.PlayerName} para {target.Data.PlayerName}");
            return false;
        }

        if (RoleAbilityService.TryConsumeProtection(target))
        {
            __instance.RpcMurderPlayer(target, false);
            ChatService.Send($"A proteção de {target.Data.PlayerName} bloqueou um abate.");
            return false;
        }

        var definition = HostRoleManager.GetDefinition(__instance.PlayerId);
        if (definition == null || !definition.DesyncImpostor)
        {
            return true;
        }

        var result = HostRoleManager.CheckKill(__instance, target);
        switch (result)
        {
            case KillCheckResult.Allow:
                __instance.RpcMurderPlayer(target, true);
                break;
            case KillCheckResult.Misfire:
                __instance.RpcMurderPlayer(__instance, true);
                __instance.RpcMurderPlayer(target, false);
                break;
            default:
                __instance.RpcMurderPlayer(target, false);
                break;
        }

        return false;
    }
}
