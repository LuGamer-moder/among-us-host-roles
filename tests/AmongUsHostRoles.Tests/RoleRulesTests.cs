using AmongUsHostRoles.Roles;
using Xunit;

namespace AmongUsHostRoles.Tests;

public sealed class RoleRulesTests
{
    [Fact]
    public void DesyncKillerCanKillImpostor()
    {
        var result = RoleRules.CheckKill(true, RoleTeam.Crewmate, false, true, 3);
        Assert.Equal(KillCheckResult.Allow, result);
    }

    [Fact]
    public void DesyncKillerMisfiresOnCrewmate()
    {
        var result = RoleRules.CheckKill(true, RoleTeam.Crewmate, false, false, 3);
        Assert.Equal(KillCheckResult.Misfire, result);
    }

    [Fact]
    public void DesyncKillerWithoutShotsCannotKill()
    {
        var result = RoleRules.CheckKill(true, RoleTeam.Crewmate, false, true, 0);
        Assert.Equal(KillCheckResult.Deny, result);
    }

    [Fact]
    public void DesyncKillerWithoutMisfireDeniesCrewmate()
    {
        var result = RoleRules.CheckKill(true, RoleTeam.Crewmate, false, false, 3, false);
        Assert.Equal(KillCheckResult.Deny, result);
    }

    [Fact]
    public void DisconnectedPlayerIsNotActive()
    {
        Assert.False(RoleRules.IsActivePlayer(false, true));
    }

    [Fact]
    public void DeadPlayerIsNotActive()
    {
        Assert.False(RoleRules.IsActivePlayer(true, false));
    }

    [Fact]
    public void ConnectedAlivePlayerIsActive()
    {
        Assert.True(RoleRules.IsActivePlayer(false, false));
    }

    [Fact]
    public void VanillaImpostorCanKill()
    {
        var result = RoleRules.CheckKill(false, null, true, false, 0);
        Assert.Equal(KillCheckResult.Allow, result);
    }

    [Fact]
    public void CustomCrewmateCannotKill()
    {
        var result = RoleRules.CheckKill(false, RoleTeam.Crewmate, false, true, 0);
        Assert.Equal(KillCheckResult.Deny, result);
    }
}
