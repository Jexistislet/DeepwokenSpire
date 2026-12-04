using DeepwokenSpire.Code.Powers.ShadowcastPowers;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DeepwokenSpire.Code.Patchs;

//控制效果增减。

[HarmonyPatch]
internal static class PowerDurationPatch
{
    private static readonly (Type Protector, Type[] Powers)[] Rules =
    [
        (typeof(LastingSorrowPower), [typeof(WeakPower), typeof(ShadowcastVulnerablePower)])
    ];

    [HarmonyPrefix, HarmonyPatch(typeof(PowerCmd), nameof(PowerCmd.TickDownDuration))]
    private static bool PreserveDuration(PowerModel power, ref Task __result)
    {
        foreach (var rule in Rules)
        {
            if (!rule.Powers.Any(type => type.IsInstanceOfType(power)) ||
                power.Owner.CombatState?.Creatures.Any(creature => creature.Powers.Any(protector =>
                    protector.Amount > 0 && rule.Protector.IsInstanceOfType(protector))) != true)
                continue;

            power.SkipNextDurationTick = false;
            __result = Task.CompletedTask;
            return false;
        }
        return true;
    }
}
