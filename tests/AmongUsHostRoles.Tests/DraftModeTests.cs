using AmongUsHostRoles.Hosting;
using Xunit;

namespace AmongUsHostRoles.Tests;

public sealed class DraftModeTests
{
    [Fact]
    public void DraftModeCanBeToggled()
    {
        DraftMode.Set(false);
        Assert.False(DraftMode.IsOn);
        DraftMode.Toggle();
        Assert.True(DraftMode.IsOn);
        DraftMode.Set(false);
        Assert.False(DraftMode.IsOn);
    }
}
