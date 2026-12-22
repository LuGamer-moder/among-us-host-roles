using AmongUsHostRoles.Hosting;
using AmongUsHostRoles.Roles;
using HarmonyLib;

namespace AmongUsHostRoles.Patches;

[HarmonyPatch(typeof(ChatController), nameof(ChatController.SendChat))]
internal static class ChatCommandsPatch
{
    private static bool Prefix(ChatController __instance)
    {
        var text = __instance.freeChatField.textArea.text;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        if (!text.StartsWith('/'))
        {
            return true;
        }

        if (!HostContext.IsHost)
        {
            return true;
        }

        var args = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        switch (args[0].ToLowerInvariant())
        {
            case "/roles":
                ChatService.Send("Papéis:\n" + string.Join("\n", CustomRoleCatalog.Roles.Select(role => $"{role.Id}: {role.DisplayName} ({role.BaseRole})")));
                return false;
            case "/setrole":
                SetRole(args);
                return false;
            case "/myrole":
                ShowMyRole();
                return false;
            case "/help":
                ChatService.Send("Comandos: /roles, /setrole <jogador|id> <papel>, /myrole");
                return false;
            default:
                return true;
        }
    }

    private static void SetRole(string[] args)
    {
        if (args.Length < 3)
        {
            ChatService.Send("Uso: /setrole <jogador|id> <papel>");
            return;
        }

        var playerQuery = string.Join(' ', args.Skip(1).Take(args.Length - 2));
        var player = HostRoleManager.FindPlayer(playerQuery);
        var definition = CustomRoleCatalog.Find(args[^1]);
        if (player == null)
        {
            ChatService.Send($"Jogador não encontrado: {playerQuery}");
            return;
        }

        if (definition == null)
        {
            ChatService.Send($"Papel não encontrado: {args[^1]}");
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.GameHasStarted)
        {
            HostRoleManager.Assign(player, definition.Id);
        }
        else
        {
            HostRoleManager.SetPending(player.PlayerId, definition.Id);
        }

        ChatService.Send($"{player.Data.PlayerName} será {definition.DisplayName}.");
    }

    private static void ShowMyRole()
    {
        if (PlayerControl.LocalPlayer == null)
        {
            return;
        }

        var state = HostRoleManager.Get(PlayerControl.LocalPlayer.PlayerId);
        ChatService.Send(state == null ? "Não tens um papel personalizado." : $"O teu papel é {state.Definition.DisplayName}. {state.Definition.Description}");
    }
}
