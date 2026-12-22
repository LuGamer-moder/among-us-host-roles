using AmongUs.GameOptions;

namespace AmongUsHostRoles.Roles;

public static class CustomRoleCatalog
{
    public static IReadOnlyList<CustomRoleDefinition> Roles { get; } = new[]
    {
        new CustomRoleDefinition(CustomRoleId.Crewmate, "Crewmate", RoleTypes.Crewmate, RoleTeam.Crewmate, false, 0, false, "Função base de tripulante."),
        new CustomRoleDefinition(CustomRoleId.Impostor, "Impostor", RoleTypes.Impostor, RoleTeam.Impostor, false, 0, false, "Função base de impostor."),
        new CustomRoleDefinition(CustomRoleId.Scientist, "Scientist", RoleTypes.Scientist, RoleTeam.Crewmate, false, 0, false, "Usa o sensor de vida para procurar impostores."),
        new CustomRoleDefinition(CustomRoleId.Engineer, "Engineer", RoleTypes.Engineer, RoleTeam.Crewmate, false, 0, false, "Repara portas, luzes e outros dispositivos."),
        new CustomRoleDefinition(CustomRoleId.GuardianAngel, "Guardian Angel", RoleTypes.GuardianAngel, RoleTeam.Crewmate, false, 0, false, "Protege um jogador de um abate."),
        new CustomRoleDefinition(CustomRoleId.Shapeshifter, "Shapeshifter", RoleTypes.Shapeshifter, RoleTeam.Impostor, false, 0, false, "Muda de aparência para confundir a tripulação."),
        new CustomRoleDefinition(CustomRoleId.Noisemaker, "Noisemaker", RoleTypes.Noisemaker, RoleTeam.Crewmate, false, 0, false, "Cria ruído para desviar a atenção."),
        new CustomRoleDefinition(CustomRoleId.Phantom, "Phantom", RoleTypes.Phantom, RoleTeam.Impostor, false, 0, false, "Fica invisível e aproxima-se das vítimas."),
        new CustomRoleDefinition(CustomRoleId.Tracker, "Tracker", RoleTypes.Tracker, RoleTeam.Crewmate, false, 0, false, "Rastreia a posição de um jogador."),
        new CustomRoleDefinition(CustomRoleId.Detective, "Detective", RoleTypes.Detective, RoleTeam.Crewmate, false, 0, false, "Investiga jogadores, locais e mortes."),
        new CustomRoleDefinition(CustomRoleId.Viper, "Viper", RoleTypes.Viper, RoleTeam.Impostor, false, 0, false, "Envenena alvos com a capacidade Viper."),
        new CustomRoleDefinition(CustomRoleId.Judge, "Judge", RoleTypes.Judge, RoleTeam.Crewmate, false, 0, false, "Usa a capacidade de juiz durante as votações."),
        new CustomRoleDefinition(CustomRoleId.SpiritGuide, "Spirit Guide", RoleTypes.SpiritGuide, RoleTeam.Crewmate, false, 0, false, "Assiste espíritos durante a ronda."),
        new CustomRoleDefinition(CustomRoleId.Sheriff, "Sheriff", RoleTypes.Impostor, RoleTeam.Crewmate, true, 3, true, "Tem 3 disparos; errar num crewmate mata o Xerife."),
        new CustomRoleDefinition(CustomRoleId.Deputy, "Deputy", RoleTypes.Impostor, RoleTeam.Crewmate, true, 2, true, "Tem 2 disparos; errar num crewmate mata o Deputy."),
        new CustomRoleDefinition(CustomRoleId.Vigilante, "Vigilante", RoleTypes.Impostor, RoleTeam.Crewmate, true, 1, false, "Tem 1 disparo e não pode abater crewmates."),
        new CustomRoleDefinition(CustomRoleId.Marksman, "Marksman", RoleTypes.Impostor, RoleTeam.Crewmate, true, 5, false, "Tem 5 disparos e só abate impostores."),
        new CustomRoleDefinition(CustomRoleId.Sharpshooter, "Sharpshooter", RoleTypes.Impostor, RoleTeam.Crewmate, true, 2, false, "Tem 2 disparos de precisão e só abate impostores."),
        new CustomRoleDefinition(CustomRoleId.Mayor, "Mayor", RoleTypes.Crewmate, RoleTeam.Crewmate, false, 0, false, "O voto conta como dois.", VoteWeight: 2),
        new CustomRoleDefinition(CustomRoleId.Senator, "Senator", RoleTypes.Crewmate, RoleTeam.Crewmate, false, 0, false, "O voto conta como dois.", VoteWeight: 2),
        new CustomRoleDefinition(CustomRoleId.President, "President", RoleTypes.Crewmate, RoleTeam.Crewmate, false, 0, false, "O voto conta como três.", VoteWeight: 3),
        new CustomRoleDefinition(CustomRoleId.Jester, "Jester", RoleTypes.Crewmate, RoleTeam.Neutral, false, 0, false, "Ganha a ronda se for expulso.", WinCondition: NeutralWinCondition.Exile),
        new CustomRoleDefinition(CustomRoleId.Terrorist, "Terrorist", RoleTypes.Crewmate, RoleTeam.Neutral, false, 0, false, "Ganha a ronda se morrer.", WinCondition: NeutralWinCondition.Death),
        new CustomRoleDefinition(CustomRoleId.Miner, "Miner", RoleTypes.Shapeshifter, RoleTeam.Impostor, false, 0, false, "Variante de Shapeshifter para impostores."),
        new CustomRoleDefinition(CustomRoleId.Camouflage, "Camouflage", RoleTypes.Shapeshifter, RoleTeam.Impostor, false, 0, false, "Variante de Shapeshifter para impostores."),
        new CustomRoleDefinition(CustomRoleId.Escapee, "Escapee", RoleTypes.Shapeshifter, RoleTeam.Impostor, false, 0, false, "Variante de Shapeshifter para impostores."),
        new CustomRoleDefinition(CustomRoleId.Ninja, "Ninja", RoleTypes.Shapeshifter, RoleTeam.Impostor, false, 0, false, "Variante de Shapeshifter para impostores."),
        new CustomRoleDefinition(CustomRoleId.Cleaner, "Cleaner", RoleTypes.Shapeshifter, RoleTeam.Impostor, false, 0, false, "Variante de Shapeshifter para impostores."),
        new CustomRoleDefinition(CustomRoleId.Gangster, "Gangster", RoleTypes.Impostor, RoleTeam.Impostor, false, 0, false, "Função base de impostor com abate e sabotage."),
        new CustomRoleDefinition(CustomRoleId.SerialKiller, "Serial Killer", RoleTypes.Impostor, RoleTeam.Impostor, false, 0, false, "Função base de impostor com abate e sabotage.")
    };

    public static CustomRoleDefinition? Find(CustomRoleId id) => Roles.FirstOrDefault(role => role.Id == id);

    public static CustomRoleDefinition? Find(string query)
    {
        var normalized = Normalize(query);
        return Roles.FirstOrDefault(role => Normalize(role.Id.ToString()) == normalized || Normalize(role.DisplayName) == normalized);
    }

    private static string Normalize(string value) => value.Replace("-", string.Empty).Replace(" ", string.Empty).ToLowerInvariant();
}
