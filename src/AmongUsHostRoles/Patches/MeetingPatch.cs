using AmongUsHostRoles.Hosting;
using HarmonyLib;
using InnerNet;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.CalculateVotes))]
internal static class MeetingPatch
{
    private static void Postfix(MeetingHud __instance, ref Il2CppSystem.Collections.Generic.Dictionary<byte, int> __result)
    {
        if (!HostContext.IsHost || __result == null || __instance.playerStates == null)
        {
            return;
        }

        if (DraftMode.IsOn)
        {
            return;
        }

        foreach (var area in __instance.playerStates)
        {
            if (area == null || !area.DidVote)
            {
                continue;
            }

            byte voterId = area.PlayerId;
            byte votedFor = area.VotedForId;
            var definition = HostRoleManager.GetDefinition(voterId);
            if (votedFor == PlayerId.Invalid.Value || definition == null || definition.VoteWeight <= 1)
            {
                continue;
            }

            var extraVotes = definition.VoteWeight - 1;
            __result[votedFor] = __result.TryGetValue(votedFor, out var count) ? count + extraVotes : extraVotes;
        }
    }
}
