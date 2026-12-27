using AmongUsHostRoles.Roles;

namespace AmongUsHostRoles.Hosting;

public static class HostRoleManager
{
    private static readonly Dictionary<byte, PlayerRoleState> States = new();
    private static readonly Dictionary<byte, CustomRoleId> Pending = new();

    public static CustomRoleId? NeutralWinner { get; private set; }
    public static IReadOnlyDictionary<byte, PlayerRoleState> Current => States;

    public static IEnumerable<PlayerControl> AllPlayers() => PlayerControl.AllPlayerControls.ToArray();

    public static void ResetRound()
    {
        NameService.Reset();
        SnitchService.Reset();
        RoleAbilityService.Reset();
        States.Clear();
        NeutralWinner = null;
    }

    public static void SetPending(byte playerId, CustomRoleId roleId) => Pending[playerId] = roleId;

    public static void ApplyPending()
    {
        if (!HostContext.IsHost)
        {
            return;
        }

        foreach (var pair in Pending.ToArray())
        {
            var player = AllPlayers().FirstOrDefault(candidate => candidate.PlayerId == pair.Key);
            if (player != null)
            {
                Assign(player, pair.Value);
            }
        }

        Pending.Clear();
    }

    public static void Assign(PlayerControl player, CustomRoleId roleId)
    {
        var definition = CustomRoleCatalog.Find(roleId) ?? throw new ArgumentException($"Unknown role {roleId}", nameof(roleId));
        if (DraftMode.IsOn)
        {
            DraftMode.Log($"Atribuição de {definition.DisplayName} a {player.Data.PlayerName}");
            return;
        }

        RoleAssignment.Apply(player, definition);
        States[player.PlayerId] = new PlayerRoleState(definition);
        NameService.ShowRole(player, definition);
    }

    public static PlayerRoleState? Get(byte playerId) => States.TryGetValue(playerId, out var state) ? state : null;

    public static CustomRoleDefinition? GetDefinition(byte playerId) => Get(playerId)?.Definition;

    public static bool IsImpostor(PlayerControl player)
    {
        var definition = GetDefinition(player.PlayerId);
        if (definition != null)
        {
            return definition.Team == RoleTeam.Impostor;
        }

        return player.Data?.Role != null && player.Data.Role.IsImpostor;
    }

    public static KillCheckResult CheckKill(PlayerControl killer, PlayerControl target)
    {
        if (killer == null || target == null || killer.PlayerId == target.PlayerId || killer.Data.IsDead || target.Data.IsDead)
        {
            return KillCheckResult.Deny;
        }

        var definition = GetDefinition(killer.PlayerId);
        var state = Get(killer.PlayerId);
        var result = RoleRules.CheckKill(
            definition?.DesyncImpostor == true,
            definition?.Team,
            IsImpostor(killer),
            IsImpostor(target),
            state?.ShotsRemaining ?? 0,
            definition?.MisfireKillsSelf == true);

        if (result == KillCheckResult.Allow && definition?.DesyncImpostor == true && state != null)
        {
            state.ShotsRemaining--;
        }

        return result;
    }

    public static PlayerControl? FindPlayer(string query)
    {
        if (byte.TryParse(query, out var playerId))
        {
            return AllPlayers().FirstOrDefault(player => player.PlayerId == playerId);
        }

        return AllPlayers().FirstOrDefault(player => string.Equals(player.Data.PlayerName, query, StringComparison.OrdinalIgnoreCase));
    }

    public static void MarkNeutralWin(CustomRoleId roleId) => NeutralWinner = roleId;
}
