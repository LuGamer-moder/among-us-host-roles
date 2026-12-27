using AmongUsHostRoles.Hosting;
using AmongUsHostRoles.Roles;
using HarmonyLib;
using UnityEngine;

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

[HarmonyPatch(typeof(AbilityButton), nameof(AbilityButton.DoClick))]
internal static class AbilityButtonDoClickPatch
{
    private static bool Prefix()
    {
        var definition = CustomRoleSync.Local;
        if (definition == null || definition.Id is CustomRoleId.Witness or CustomRoleId.Witch)
        {
            return true;
        }

        var target = FindNearestTarget();
        if (target == null)
        {
            return false;
        }

        if (AmongUsClient.Instance.AmHost)
        {
            RoleAbilityService.HandleButton(PlayerControl.LocalPlayer, target);
        }
        else
        {
            CustomRoleSync.SendAbilityToHost(target);
        }

        return false;
    }

    private static PlayerControl? FindNearestTarget()
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null)
        {
            return null;
        }

        PlayerControl? nearest = null;
        var bestDistance = float.MaxValue;
        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player.PlayerId == local.PlayerId || player.Data.IsDead)
            {
                continue;
            }

            var distance = Vector3.Distance(local.transform.position, player.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = player;
            }
        }

        return nearest;
    }
}
