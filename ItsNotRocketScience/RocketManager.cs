namespace ItsNotRocketScience;

public static class RocketManager
{
    public static float RocketSpeedMultiplier
    {
        get => ConfigManager.RocketSpeedMultiplier.Value;
        set => ConfigManager.RocketSpeedMultiplier.UpdateValue(value);
    }

    public static bool IsRocketAccelerative
    {
        get => ConfigManager.RocketAccelerationActive.Value;
        set => ConfigManager.RocketAccelerationActive.UpdateValue(value);
    }

    public static float AccelerationMultiplier
    {
        get => ConfigManager.AccelerationMultiplier.Value;
        set => ConfigManager.AccelerationMultiplier.UpdateValue(value);
    }

    public static float RocketSpeedAccelerate(float speedMultiplier, float timeDelta, float accelValue)
    {
        return speedMultiplier + (accelValue * timeDelta);
    }
}