using AmongUsHostRoles.Hosting;
using HarmonyLib;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(AbilityButton), nameof(AbilityButton.Refresh))]
internal static class AbilityButtonPatch
{
    private static void Postfix(AbilityButton __instance)
    {
        var definition = CustomRoleSync.Local;
        if (definition == null || __instance == null)
        {
            return;
        }

        __instance.OverrideText(definition.DisplayName);
        __instance.Show();
    }
}
