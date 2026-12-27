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

        SetName(player, $"{state.OriginalName}\n{definition.DisplayName}", revealToAll);
    }

    public static void Reset()
    {
        if (HostContext.IsHost)
        {
            foreach (var state in States.Values)
            {
                if (state.Player != null && state.Player.Data != null)
                {
                    SetName(state.Player, state.OriginalName, true);
                }
            }
        }

        States.Clear();
    }

    private static void SetName(PlayerControl player, string name, bool toAll)
    {
        var targetClientId = toAll ? -1 : AmongUsClient.Instance.ClientId;
        var writer = AmongUsClient.Instance.StartRpcImmediately(player.NetId, (byte)RpcCalls.SetName, SendOption.Reliable, targetClientId);
        writer.Write(player.Data.NetId);
        writer.Write(name);
        writer.Write(false);
        AmongUsClient.Instance.FinishRpcImmediately(writer);
    }
}
