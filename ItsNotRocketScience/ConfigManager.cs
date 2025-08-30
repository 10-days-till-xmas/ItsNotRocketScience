using BepInEx.Configuration;

namespace ItsNotRocketScience;

public static class ConfigManager
{
    public static ConfigEntry<float> RocketSpeedMultiplier = null!;
    public static ConfigEntry<bool> RocketAccelerationActive = null!;
    public static ConfigEntry<float> AccelerationMultiplier = null!;

    public static void Reload()
    {
        Plugin.Logger.LogInfo("Reloading configuration...");
        var config = Plugin.Instance.Config;
        RocketSpeedMultiplier = config.Bind("Console Variables",
                                            "RocketSpeedMultiplier",
                                            1f,
                                            new ConfigDescription("Multiplier for rocket speed.")
                                            );
        RocketAccelerationActive = config.Bind("Console Variables",
                                               "RocketAccelerationActive",
                                               false,
                                               new ConfigDescription("If true, the rocket will accelerate over time.")
                                               );
        AccelerationMultiplier = config.Bind("Console Variables",
                                             "AccelerationMultiplier",
                                             0f,
                                             new ConfigDescription("Multiplier for rocket acceleration. (recommended: 0 - 0.5)")
                                             );
    }

    public static void UpdateValue<T>(this ConfigEntry<T> configEntry, T newValue)
    {
        configEntry.Value = newValue;
        Plugin.Instance.Config.Save();
    }
}