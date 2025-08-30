using GameConsole;
using HarmonyLib;

namespace ItsNotRocketScience.ConsolePatchers;

[HarmonyPatch(typeof(Console))]
public class ConsolePatcher
{
    [HarmonyPrefix]
    [HarmonyPatch("Awake")]
    public static void AddConsoleCommands(Console __instance)
    {
        __instance.RegisterCommand(new RocketSpeedCommand(__instance));
    }
}