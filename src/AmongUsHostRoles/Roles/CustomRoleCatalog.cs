using AmongUs.GameOptions;

namespace AmongUsHostRoles.Roles;

public static class CustomRoleCatalog
{
    public static IReadOnlyList<CustomRoleDefinition> Roles { get; } = new[]
    {
        new CustomRoleDefinition(CustomRoleId.Sheriff, "Sheriff", RoleTypes.Impostor, RoleTeam.Crewmate, true, 3, true, "Pode abater impostores; um tiro num crewmate mata o Xerife."),
        new CustomRoleDefinition(CustomRoleId.Jester, "Jester", RoleTypes.Crewmate, RoleTeam.Neutral, false, 0, false, "Ganha a ronda se for expulso."),
        new CustomRoleDefinition(CustomRoleId.Mayor, "Mayor", RoleTypes.Crewmate, RoleTeam.Crewmate, false, 0, false, "O voto do Mayor conta como dois."),
        new CustomRoleDefinition(CustomRoleId.Engineer, "Engineer", RoleTypes.Engineer, RoleTeam.Crewmate, false, 0, false, "Pode reparar portas, luzes e outros dispositivos."),
        new CustomRoleDefinition(CustomRoleId.Guardian, "Guardian", RoleTypes.GuardianAngel, RoleTeam.Crewmate, false, 0, false, "Pode proteger um jogador de um abate."),
        new CustomRoleDefinition(CustomRoleId.Detective, "Detective", RoleTypes.Detective, RoleTeam.Crewmate, false, 0, false, "Investiga jogadores, locais e mortes."),
        new CustomRoleDefinition(CustomRoleId.Tracker, "Tracker", RoleTypes.Tracker, RoleTeam.Crewmate, false, 0, false, "Rastreia a posição de um jogador."),
        new CustomRoleDefinition(CustomRoleId.Phantom, "Phantom", RoleTypes.Phantom, RoleTeam.Impostor, false, 0, false, "Pode ficar invisível e aproximar-se das vítimas."),
        new CustomRoleDefinition(CustomRoleId.Viper, "Viper", RoleTypes.Viper, RoleTeam.Impostor, false, 0, false, "Pode envenenar alvos com a capacidade Viper."),
        new CustomRoleDefinition(CustomRoleId.Scientist, "Scientist", RoleTypes.Scientist, RoleTeam.Crewmate, false, 0, false, "Usa o sensor de vida para procurar impostores."),
        new CustomRoleDefinition(CustomRoleId.Shapeshifter, "Shapeshifter", RoleTypes.Shapeshifter, RoleTeam.Impostor, false, 0, false, "Pode mudar de aparência para confundir a tripulação."),
        new CustomRoleDefinition(CustomRoleId.Noisemaker, "Noisemaker", RoleTypes.Noisemaker, RoleTeam.Crewmate, false, 0, false, "Cria ruído para desviar a atenção dos impostores.")
    };

    public static CustomRoleDefinition? Find(CustomRoleId id) => Roles.FirstOrDefault(role => role.Id == id);

    public static CustomRoleDefinition? Find(string query)
    {
        var normalized = Normalize(query);
        return Roles.FirstOrDefault(role => Normalize(role.Id.ToString()) == normalized || Normalize(role.DisplayName) == normalized);
    }

    private static string Normalize(string value) => value.Replace("-", string.Empty).Replace(" ", string.Empty).ToLowerInvariant();
}
