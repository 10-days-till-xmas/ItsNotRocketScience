using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using ItsNotRocketScience.ConsolePatchers;
using UnityEngine;

namespace ItsNotRocketScience;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public sealed class Plugin : BaseUnityPlugin
{
    private ManualLogSource log => base.Logger;
    internal new static ManualLogSource Logger => Instance.log;

    internal static Plugin Instance { get; private set; } = null!;
    private void Awake()
    {
        Instance = this;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
        gameObject.hideFlags = HideFlags.DontSaveInEditor;
        var harmony = Harmony.CreateAndPatchAll(typeof(ConsolePatcher), MyPluginInfo.PLUGIN_GUID);
        harmony.PatchAll(typeof(RocketPatcher));
        ConfigManager.Reload();
    }
}