using AmongUsHostRoles.Roles;

namespace AmongUsHostRoles.Hosting;

public static class RoleAbilityService
{
    private enum ProtectionKind
    {
        Doctor,
        Guardian
    }

    private sealed record Protection(byte ProtectorId, ProtectionKind Kind);

    private static readonly Dictionary<byte, Protection> Protections = new();
    private static readonly Dictionary<byte, byte> ExecutionerTargets = new();

    public static void Reset()
    {
        Protections.Clear();
        ExecutionerTargets.Clear();
    }

    public static bool TryProtect(PlayerControl protector, PlayerControl target)
    {
        if (protector == null || target == null || protector.PlayerId == target.PlayerId)
        {
            return false;
        }

        var state = HostRoleManager.Get(protector.PlayerId);
        if (state == null || state.AbilityUsesRemaining <= 0)
        {
            return false;
        }

        ProtectionKind kind;
        if (state.Definition.Id == CustomRoleId.Doctor)
        {
            kind = ProtectionKind.Doctor;
        }
        else if (state.Definition.Id == CustomRoleId.Guardian)
        {
            kind = ProtectionKind.Guardian;
        }
        else
        {
            return false;
        }

        Protections[target.PlayerId] = new Protection(protector.PlayerId, kind);
        state.AbilityUsesRemaining--;
        return true;
    }

    public static bool TryConsumeProtection(PlayerControl target)
    {
        if (target == null || !Protections.TryGetValue(target.PlayerId, out var protection))
        {
            return false;
        }

        if (protection.Kind == ProtectionKind.Doctor)
        {
            Protections.Remove(target.PlayerId);
        }

        return true;
    }

    public static void SetExecutionerTarget(PlayerControl executioner, PlayerControl target)
    {
        if (executioner == null || target == null || executioner.PlayerId == target.PlayerId)
        {
            return;
        }

        ExecutionerTargets[executioner.PlayerId] = target.PlayerId;
    }

    public static bool IsExecutionerTarget(byte playerId) => ExecutionerTargets.Values.Contains(playerId);

    public static void WitnessKill(PlayerControl killer, PlayerControl target)
    {
        if (killer == null || target == null || killer.Data == null || target.Data == null)
        {
            return;
        }

        foreach (var witness in HostRoleManager.AllPlayers())
        {
            if (witness.Data.IsDead || HostRoleManager.GetDefinition(witness.PlayerId)?.Id != CustomRoleId.Witness)
            {
                continue;
            }

            ChatService.Send($"Witness viu {killer.Data.PlayerName} abater {target.Data.PlayerName}.");
            return;
        }
    }

    public static void CheckArsonistWin()
    {
        if (HostRoleManager.NeutralWinner.HasValue)
        {
            return;
        }

        var alive = HostRoleManager.AllPlayers().Where(player => !player.Data.IsDead).ToArray();
        if (alive.Length == 1 && HostRoleManager.GetDefinition(alive[0].PlayerId)?.Id == CustomRoleId.Arsonist)
        {
            HostRoleManager.MarkNeutralWin(CustomRoleId.Arsonist);
            ChatService.Send("Arsonist venceu a ronda por ser o último jogador vivo.");
        }
    }
}
