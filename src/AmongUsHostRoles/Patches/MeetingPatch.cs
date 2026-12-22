using AmongUsHostRoles.Hosting;
using AmongUsHostRoles.Roles;
using HarmonyLib;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.CalculateVotes))]
internal static class MeetingPatch
{
    private const byte NoVote = 254;

    private static void Postfix(MeetingHud __instance, ref Dictionary<byte, int> __result)
    {
        if (!HostContext.IsHost || __result == null || __instance.playerStates == null)
        {
            return;
        }

        foreach (var area in __instance.playerStates)
        {
            if (area == null || !area.DidVote || area.VotedFor == NoVote)
            {
                continue;
            }

            if (HostRoleManager.GetDefinition(area.TargetPlayerId)?.Id != CustomRoleId.Mayor)
            {
                continue;
            }

            __result[area.VotedFor] = __result.TryGetValue(area.VotedFor, out var count) ? count + 1 : 1;
        }
    }
}
