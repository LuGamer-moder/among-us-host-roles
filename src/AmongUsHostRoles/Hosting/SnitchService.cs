using AmongUsHostRoles.Roles;

namespace AmongUsHostRoles.Hosting;

public static class SnitchService
{
    private static readonly HashSet<byte> Revealed = new();

    public static void Reset() => Revealed.Clear();

    public static void Check(PlayerControl player)
    {
        if (!HostContext.IsHost || player == null || player.Data == null || player.Data.IsDead || Revealed.Contains(player.PlayerId))
        {
            return;
        }

        var definition = HostRoleManager.GetDefinition(player.PlayerId);
        if (definition?.Id != CustomRoleId.Snitch || !player.AllTasksCompleted())
        {
            return;
        }

        Revealed.Add(player.PlayerId);
        var crew = HostRoleManager.AllPlayers()
            .Where(candidate => !candidate.Data.IsDead && HostRoleManager.GetDefinition(candidate.PlayerId)?.Team != RoleTeam.Impostor)
            .ToArray();

        foreach (var candidate in HostRoleManager.AllPlayers())
        {
            var candidateDefinition = HostRoleManager.GetDefinition(candidate.PlayerId);
            if (candidateDefinition?.Team == RoleTeam.Impostor && !candidate.Data.IsDead)
            {
                NameService.ShowRoleTo(candidate, candidateDefinition, crew);
            }
        }

        ChatService.Send($"{player.Data.PlayerName} completou as tarefas e revelou impostores à tripulação.");
    }
}
