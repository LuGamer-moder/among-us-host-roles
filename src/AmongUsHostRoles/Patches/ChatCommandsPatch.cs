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
        var command = args[0].ToLowerInvariant();
        if (command == "/draft")
        {
            if (args.Length > 1 && args[1].Equals("on", StringComparison.OrdinalIgnoreCase))
            {
                DraftMode.Set(true);
            }
            else if (args.Length > 1 && args[1].Equals("off", StringComparison.OrdinalIgnoreCase))
            {
                DraftMode.Set(false);
            }
            else
            {
                DraftMode.Toggle();
            }

            ChatService.Send(DraftMode.IsOn ? "Modo draft ativado." : "Modo draft desativado.");
            return false;
        }

        if (DraftMode.IsOn && command is "/setrole" or "/protect" or "/guard" or "/investigate" or "/settarget")
        {
            ChatService.Send("Modo draft: comando não executará. Usa `/draft off` para sair.");
            return false;
        }

        switch (command)
        {
            case "/roles":
                ChatService.Send("Papéis:\n" + string.Join("\n", CustomRoleCatalog.Roles.Select(role => $"{role.Id}: {role.DisplayName} ({role.BaseRole})")));
                return false;
            case "/setrole":
                SetRole(args);
                return false;
            case "/protect":
                Protect(args, CustomRoleId.Doctor, "/protect <doctor> <jogador>");
                return false;
            case "/guard":
                Protect(args, CustomRoleId.Guardian, "/guard <guardian> <jogador>");
                return false;
            case "/investigate":
                Investigate(args);
                return false;
            case "/settarget":
                SetTarget(args);
                return false;
            case "/myrole":
                ShowMyRole();
                return false;
            case "/help":
                ChatService.Send("Comandos: /roles, /setrole, /protect, /guard, /investigate, /settarget, /myrole, /draft");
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

    private static void Protect(string[] args, CustomRoleId roleId, string usage)
    {
        if (args.Length < 3)
        {
            ChatService.Send($"Uso: {usage}");
            return;
        }

        var protector = FindByRole(args[1], roleId);
        var target = HostRoleManager.FindPlayer(string.Join(' ', args.Skip(2)));
        if (protector == null || target == null)
        {
            ChatService.Send("Protector ou jogador não encontrado.");
            return;
        }

        if (!RoleAbilityService.TryProtect(protector, target))
        {
            ChatService.Send("Não foi possível proteger: usos esgotados ou alvo inválido.");
            return;
        }

        ChatService.Send($"{protector.Data.PlayerName} protegiu {target.Data.PlayerName}.");
    }

    private static void Investigate(string[] args)
    {
        if (args.Length < 3)
        {
            ChatService.Send("Uso: /investigate <detective> <jogador>");
            return;
        }

        var detective = FindByRole(args[1], CustomRoleId.Detective);
        var target = HostRoleManager.FindPlayer(string.Join(' ', args.Skip(2)));
        if (detective == null || target == null)
        {
            ChatService.Send("Detective ou jogador não encontrado.");
            return;
        }

        var state = HostRoleManager.Get(detective.PlayerId);
        if (state == null || state.AbilityUsesRemaining <= 0)
        {
            ChatService.Send("Detective sem usos disponíveis.");
            return;
        }

        state.AbilityUsesRemaining--;
        var result = HostRoleManager.IsImpostor(target) ? "impostor" : "crewmate";
        ChatService.Send($"Detective {detective.Data.PlayerName} investigou {target.Data.PlayerName}: {result}.");
    }

    private static void SetTarget(string[] args)
    {
        if (args.Length < 3)
        {
            ChatService.Send("Uso: /settarget <executioner> <alvo>");
            return;
        }

        var executioner = FindByRole(args[1], CustomRoleId.Executioner);
        var target = HostRoleManager.FindPlayer(string.Join(' ', args.Skip(2)));
        if (executioner == null || target == null)
        {
            ChatService.Send("Executioner ou alvo não encontrado.");
            return;
        }

        RoleAbilityService.SetExecutionerTarget(executioner, target);
        ChatService.Send($"{executioner.Data.PlayerName} tem agora como alvo {target.Data.PlayerName}.");
    }

    private static PlayerControl? FindByRole(string query, CustomRoleId roleId)
    {
        var player = HostRoleManager.FindPlayer(query);
        return player != null && HostRoleManager.GetDefinition(player.PlayerId)?.Id == roleId ? player : null;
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
