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

public sealed record CustomRoleDefinition(
    CustomRoleId Id,
    string DisplayName,
    RoleTypes BaseRole,
    RoleTeam Team,
    bool DesyncImpostor,
    int ShotLimit,
    bool MisfireKillsSelf,
    string Description);

public static class RoleRules
{
    public static KillCheckResult CheckKill(
        bool killerIsDesync,
        RoleTeam? killerTeam,
        bool killerIsImpostor,
        bool targetIsImpostor,
        int shotsRemaining)
    {
        if (killerIsDesync)
        {
            if (shotsRemaining <= 0)
            {
                return KillCheckResult.Deny;
            }

            return targetIsImpostor ? KillCheckResult.Allow : KillCheckResult.Misfire;
        }

        if (killerTeam.HasValue)
        {
            return killerTeam.Value == RoleTeam.Impostor ? KillCheckResult.Allow : KillCheckResult.Deny;
        }

        return killerIsImpostor ? KillCheckResult.Allow : KillCheckResult.Deny;
    }
}
