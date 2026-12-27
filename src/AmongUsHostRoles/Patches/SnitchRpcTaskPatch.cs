using AmongUsHostRoles.Hosting;
using HarmonyLib;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcCompleteTask))]
internal static class SnitchRpcTaskPatch
{
    private static void Postfix(PlayerControl __instance) => SnitchService.Check(__instance);
}
