using AmongUs.GameOptions;

namespace AmongUsHostRoles.Roles;

public sealed record RoleDefinition(string Id, string DisplayName, RoleTypes BaseRole, string Description);

public static class RoleCatalog
{
    public static IReadOnlyList<RoleDefinition> Roles { get; } = new[]
    {
        new RoleDefinition("crewmate", "Crewmate", RoleTypes.Crewmate, "Função base de tripulante."),
        new RoleDefinition("impostor", "Impostor", RoleTypes.Impostor, "Função base de impostor."),
        new RoleDefinition("scientist", "Scientist", RoleTypes.Scientist, "Função base de cientista."),
        new RoleDefinition("engineer", "Engineer", RoleTypes.Engineer, "Função base de engenheiro."),
        new RoleDefinition("guardian-angel", "Guardian Angel", RoleTypes.GuardianAngel, "Função base de anjo da guarda."),
        new RoleDefinition("shapeshifter", "Shapeshifter", RoleTypes.Shapeshifter, "Função base de mudador de forma."),
        new RoleDefinition("noisemaker", "Noisemaker", RoleTypes.Noisemaker, "Função base de fazedor de ruído."),
        new RoleDefinition("phantom", "Phantom", RoleTypes.Phantom, "Função base de fantasma."),
        new RoleDefinition("tracker", "Tracker", RoleTypes.Tracker, "Função base de rastreador."),
        new RoleDefinition("detective", "Detective", RoleTypes.Detective, "Função base de detetive."),
        new RoleDefinition("viper", "Viper", RoleTypes.Viper, "Função base de víbora."),
        new RoleDefinition("judge", "Judge", RoleTypes.Judge, "Função base de juiz."),
        new RoleDefinition("spirit-guide", "Spirit Guide", RoleTypes.SpiritGuide, "Função base de guia espiritual.")
    };

    public static RoleDefinition? Find(string id) =>
        Roles.FirstOrDefault(role => string.Equals(role.Id, id, StringComparison.OrdinalIgnoreCase));
}
