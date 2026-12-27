using AmongUs.GameOptions;

namespace AmongUsHostRoles.Roles;

public enum RoleTeam
{
    Crewmate,
    Impostor,
    Neutral
}

public enum KillCheckResult
{
    Allow,
    Deny,
    Misfire
}

public enum NeutralWinCondition
{
    None,
    Exile,
    Death
}

public sealed record CustomRoleDefinition(
    CustomRoleId Id,
    string DisplayName,
    RoleTypes BaseRole,
    RoleTeam Team,
    bool DesyncImpostor,
    int ShotLimit,
    bool MisfireKillsSelf,
    string Description,
    int VoteWeight = 1,
    NeutralWinCondition WinCondition = NeutralWinCondition.None,
    int AbilityUses = 0,
    bool CanKillCrewmates = false);

public static class RoleRules
{
    public static KillCheckResult CheckKill(
        bool killerIsDesync,
        RoleTeam? killerTeam,
        bool killerIsImpostor,
        bool targetIsImpostor,
        int shotsRemaining,
        bool misfireKillsSelf = true,
        bool canKillCrewmates = false)
    {
        if (killerIsDesync)
        {
            if (shotsRemaining <= 0)
            {
                return KillCheckResult.Deny;
            }

            if (targetIsImpostor || canKillCrewmates)
            {
                return KillCheckResult.Allow;
            }

            return misfireKillsSelf ? KillCheckResult.Misfire : KillCheckResult.Deny;
        }

        if (killerTeam.HasValue)
        {
            return killerTeam.Value == RoleTeam.Impostor ? KillCheckResult.Allow : KillCheckResult.Deny;
        }

        return killerIsImpostor ? KillCheckResult.Allow : KillCheckResult.Deny;
    }
}
