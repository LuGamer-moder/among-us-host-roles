using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace AmongUsHostRoles;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
[BepInProcess("Among Us.exe")]
public sealed class HostRolesPlugin : BasePlugin
{
    public const string PluginGuid = "com.lugamer.among-us-host-roles";
    public const string PluginName = "Among Us Host Roles";
    public const string PluginVersion = "0.11.0";

    public static ManualLogSource Logger { get; private set; } = null!;
    public Harmony Harmony { get; } = new(PluginGuid);

    public override void Load()
    {
        Logger = BepInEx.Logging.Logger.CreateLogSource(PluginName);
        Harmony.PatchAll();
        Logger.LogInfo($"{PluginName} {PluginVersion} loaded");
    }
}
