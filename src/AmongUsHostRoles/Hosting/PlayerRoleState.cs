using AmongUsHostRoles.Roles;

namespace AmongUsHostRoles.Hosting;

public sealed class PlayerRoleState
{
    public PlayerRoleState(CustomRoleDefinition definition)
    {
        Definition = definition;
        ShotsRemaining = definition.ShotLimit;
    }

    public CustomRoleDefinition Definition { get; }
    public int ShotsRemaining { get; set; }
}
