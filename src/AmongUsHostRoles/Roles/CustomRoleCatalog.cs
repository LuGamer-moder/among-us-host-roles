using AmongUs.GameOptions;

namespace AmongUsHostRoles.Roles;

public static class CustomRoleCatalog
{
    public static IReadOnlyList<CustomRoleDefinition> Roles { get; } = new[]
    {
        new CustomRoleDefinition(CustomRoleId.Snitch, "Snitch", RoleTypes.Detective, RoleTeam.Crewmate, false, 0, false, "Botão ou conclusão das tarefas revela impostores para todos."),
        new CustomRoleDefinition(CustomRoleId.Sus, "Sus", RoleTypes.Detective, RoleTeam.Crewmate, false, 0, false, "Botão marca o jogador mais próximo como “sus” ou “limpo”; 2 usos.", AbilityUses: 2),
        new CustomRoleDefinition(CustomRoleId.Doctor, "Doctor", RoleTypes.GuardianAngel, RoleTeam.Crewmate, false, 0, false, "Botão protege o jogador mais próximo de um abate; 3 usos.", AbilityUses: 3),
        new CustomRoleDefinition(CustomRoleId.Guardian, "Guardian", RoleTypes.GuardianAngel, RoleTeam.Crewmate, false, 0, false, "Botão protege o jogador mais próximo até ao fim da ronda; 1 uso.", AbilityUses: 1),
        new CustomRoleDefinition(CustomRoleId.Detective, "Detective", RoleTypes.Detective, RoleTeam.Crewmate, false, 0, false, "Botão investiga o jogador mais próximo; 3 usos.", AbilityUses: 3),
        new CustomRoleDefinition(CustomRoleId.Witness, "Witness", RoleTypes.Tracker, RoleTeam.Crewmate, false, 0, false, "O host vê quem abateu cada jogador."),
        new CustomRoleDefinition(CustomRoleId.Executioner, "Executioner", RoleTypes.Crewmate, RoleTeam.Neutral, false, 0, false, "Botão define o jogador mais próximo como alvo; ganha se o alvo for expulso."),
        new CustomRoleDefinition(CustomRoleId.Arsonist, "Arsonist", RoleTypes.Crewmate, RoleTeam.Neutral, false, 0, false, "Botão mostra jogadores vivos; ganha se for o último vivo."),
        new CustomRoleDefinition(CustomRoleId.Witch, "Witch", RoleTypes.Impostor, RoleTeam.Crewmate, true, 2, false, "Tem 2 disparos e pode abater crewmates sem morrer.")
    };

    public static CustomRoleDefinition? Find(CustomRoleId id) => Roles.FirstOrDefault(role => role.Id == id);

    public static CustomRoleDefinition? Find(string query)
    {
        var normalized = Normalize(query);
        return Roles.FirstOrDefault(role => Normalize(role.Id.ToString()) == normalized || Normalize(role.DisplayName) == normalized);
    }

    private static string Normalize(string value) => value.Replace("-", string.Empty).Replace(" ", string.Empty).ToLowerInvariant();
}
