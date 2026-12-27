using AmongUs.GameOptions;

namespace AmongUsHostRoles.Roles;

public static class CustomRoleCatalog
{
    public static IReadOnlyList<CustomRoleDefinition> Roles { get; } = new[]
    {
        new CustomRoleDefinition(CustomRoleId.Snitch, "Snitch", RoleTypes.Detective, RoleTeam.Crewmate, false, 0, false, "Ao completar todas as tarefas, revela impostores para todos."),
        new CustomRoleDefinition(CustomRoleId.Doctor, "Doctor", RoleTypes.GuardianAngel, RoleTeam.Crewmate, false, 0, false, "Usa /protect <doctor> <jogador> para proteger de um abate.", AbilityUses: 3),
        new CustomRoleDefinition(CustomRoleId.Guardian, "Guardian", RoleTypes.GuardianAngel, RoleTeam.Crewmate, false, 0, false, "Usa /guard <guardian> <jogador> para proteger até ao fim da ronda.", AbilityUses: 1),
        new CustomRoleDefinition(CustomRoleId.Detective, "Detective", RoleTypes.Detective, RoleTeam.Crewmate, false, 0, false, "Usa /investigate <detective> <jogador> para revelar se é impostor ao host.", AbilityUses: 3),
        new CustomRoleDefinition(CustomRoleId.Witness, "Witness", RoleTypes.Tracker, RoleTeam.Crewmate, false, 0, false, "O host vê quem abateu cada jogador."),
        new CustomRoleDefinition(CustomRoleId.Executioner, "Executioner", RoleTypes.Crewmate, RoleTeam.Neutral, false, 0, false, "Usa /settarget <executioner> <alvo>; ganha se o alvo for expulso."),
        new CustomRoleDefinition(CustomRoleId.Arsonist, "Arsonist", RoleTypes.Crewmate, RoleTeam.Neutral, false, 0, false, "Ganha se for o último jogador vivo."),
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
