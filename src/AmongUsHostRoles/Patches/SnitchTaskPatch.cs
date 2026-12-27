using AmongUsHostRoles.Hosting;
using HarmonyLib;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CompleteTask))]
internal static class SnitchTaskPatch
{
    private static void Postfix(PlayerControl __instance) => SnitchService.Check(__instance);
}
