using AmongUsHostRoles.Roles;
using Hazel;

namespace AmongUsHostRoles.Hosting;

public static class NameService
{
    private sealed class NameState
    {
        public NameState(PlayerControl player, string originalName)
        {
            Player = player;
            OriginalName = originalName;
        }

        public PlayerControl Player { get; }
        public string OriginalName { get; }
    }

    private static readonly Dictionary<byte, NameState> States = new();

    public static void ShowRole(PlayerControl player, CustomRoleDefinition definition, bool revealToAll = false)
    {
        if (!HostContext.IsHost || player == null || player.Data == null)
        {
            return;
        }

        if (!States.TryGetValue(player.PlayerId, out var state))
        {
            state = new NameState(player, player.Data.PlayerName);
            States[player.PlayerId] = state;
        }

        var label = $"{state.OriginalName}\n{definition.DisplayName}";
        if (revealToAll)
        {
            SetName(player, label, -1);
            return;
        }

        SetName(player, label, AmongUsClient.Instance.ClientId);
        if (player.Data.ClientId != AmongUsClient.Instance.ClientId)
        {
            SetName(player, label, player.Data.ClientId);
        }
    }

    public static void ShowRoleTo(PlayerControl player, CustomRoleDefinition definition, PlayerControl[] recipients)
    {
        if (!HostContext.IsHost || player == null || player.Data == null)
        {
            return;
        }

        if (!States.TryGetValue(player.PlayerId, out var state))
        {
            state = new NameState(player, player.Data.PlayerName);
            States[player.PlayerId] = state;
        }

        var label = $"{state.OriginalName}\n{definition.DisplayName}";
        foreach (var recipient in recipients)
        {
            if (recipient == null || recipient.Data == null)
            {
                continue;
            }

            SetName(player, label, recipient.Data.ClientId);
        }
    }

    public static void Reset()
    {
        if (HostContext.IsHost)
        {
            foreach (var state in States.Values)
            {
                if (state.Player != null && state.Player.Data != null)
                {
                    SetName(state.Player, state.OriginalName, -1);
                }
            }
        }

        States.Clear();
    }

    private static void SetName(PlayerControl player, string name, int targetClientId)
    {
        var writer = AmongUsClient.Instance.StartRpcImmediately(player.NetId, (byte)RpcCalls.SetName, SendOption.Reliable, targetClientId);
        writer.Write(player.Data.NetId);
        writer.Write(name);
        writer.Write(false);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
    }
}
