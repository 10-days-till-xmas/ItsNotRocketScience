using GameConsole;
using GameConsole.CommandTree;
using plog;

namespace ItsNotRocketScience.ConsolePatchers;

public sealed class RocketSpeedCommand(Console con) : CommandRoot(con), IConsoleLogger
{

    public override string Name => "rocketspeed";
    public override string Description => "Sets the rocket speed multiplier.";

    protected override Branch BuildTree(Console con)
    {
        return Branch(Name,
                      Branch("set",
                             Leaf<float>("speed-multiplier", sm => RocketManager.RocketSpeedMultiplier = sm),
                             Leaf<float>("acceleration", a => RocketManager.AccelerationMultiplier = a)
                             ),
                      Branch("get",
                             Leaf("speed-multiplier",
                                  () => Log.Info($"Speed multiplier = {RocketManager.RocketSpeedMultiplier}")),
                             Leaf("acceleration",
                                  () => Log.Info($"Acceleration = {RocketManager.AccelerationMultiplier}"))
                             ),
                      Leaf<bool>("acceleration-active",
                           active =>
                           {
                               RocketManager.IsRocketAccelerative = active;
                               Log.Info($"Rocket acceleration {(active ? "activated" : "deactivated")}.");
                           })
                      );
    }

    public Logger Log { get; } = new("rocketspeed");
}