using System.Runtime.CompilerServices;
using HarmonyLib;
using JetBrains.Annotations;
using UnityEngine;

namespace ItsNotRocketScience;
[HarmonyPatch(typeof(Grenade))]
public class RocketPatcher
{
    [UsedImplicitly]
    private class RocketData
    {
        public float Mult { get; set; } = RocketManager.RocketSpeedMultiplier;
        public void Reset() => Mult = RocketManager.RocketSpeedMultiplier;
    }

    private static readonly ConditionalWeakTable<Grenade, RocketData> Data = new();

    [HarmonyPostfix]
    [HarmonyPatch("FixedUpdate")]
    public static void RocketSpeedPatch(Grenade __instance)
    {
        var rd = Data.GetOrCreateValue(__instance);
        if (__instance is { playerRiding: true, frozen: false })
        {
            __instance.rb.velocity *= rd.Mult;
            if (!RocketManager.IsRocketAccelerative) return;
            rd.Mult = RocketManager.RocketSpeedAccelerate(rd.Mult, Time.fixedDeltaTime,
                                                          RocketManager.AccelerationMultiplier);
        }
        else
        {
            rd.Reset();
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch("OnDestroy")]
    public static void RocketDestroyPatch(Grenade __instance)
    {
        Data.Remove(__instance);
    }
}