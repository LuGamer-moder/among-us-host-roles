using AmongUsHostRoles.Roles;

namespace AmongUsHostRoles.Hosting;

public static class SnitchService
{
    private static readonly HashSet<byte> Revealed = new();

    public static void Reset() => Revealed.Clear();

    public static void Check(PlayerControl player)
    {
        if (DraftMode.IsOn)
        {
            DraftMode.Log("Verificação do Snitch");
            return;
        }

        if (!HostContext.IsHost || player == null || player.Data == null || Revealed.Contains(player.PlayerId))
        {
            return;
        }

        var definition = HostRoleManager.GetDefinition(player.PlayerId);
        if (definition?.Id != CustomRoleId.Snitch || !player.AllTasksCompleted())
        {
            return;
        }

        Revealed.Add(player.PlayerId);
        foreach (var candidate in HostRoleManager.AllPlayers())
        {
            var candidateDefinition = HostRoleManager.GetDefinition(candidate.PlayerId);
            if (candidateDefinition?.Team == RoleTeam.Impostor)
            {
                NameService.ShowRole(candidate, candidateDefinition, true);
            }
        }

        ChatService.Send($"{player.Data.PlayerName} completou as tarefas e revelou os impostores.");
    }
}
