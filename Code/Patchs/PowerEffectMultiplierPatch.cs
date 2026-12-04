using System.Reflection;
using DeepwokenSpire.Code.Powers.ShadowcastPowers;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DeepwokenSpire.Code.Patchs;

// 放大增伤或减伤幅度，而非直接乘算最终伤害。
[HarmonyPatch]
internal static class PowerEffectMultiplierPatch
{
    private static readonly (Type[] Powers, Func<Creature, decimal> Multiplier)[] Rules =
    [
        ([typeof(WeakPower), typeof(ShadowcastVulnerablePower)], creature => 1m + DarkWaltzPower.GetEffectBonus(creature))
    ];

    internal static decimal GetMultiplier<TPower>(Creature? creature) where TPower : PowerModel
    {
        if (creature?.CombatState is null) return 1m;
        return Rules.Where(rule => rule.Powers.Contains(typeof(TPower)))
            .Aggregate(1m, (multiplier, rule) => multiplier * rule.Multiplier(creature));
    }

    [HarmonyTargetMethods]
    private static IEnumerable<MethodBase> TargetMethods() =>
    [
        AccessTools.Method(typeof(WeakPower), nameof(WeakPower.ModifyDamageMultiplicative)),
        AccessTools.Method(typeof(VulnerablePower), nameof(VulnerablePower.ModifyDamageMultiplicative))
    ];

    [HarmonyPostfix]
    private static void ModifyEffect(PowerModel __instance, Creature? target, Creature? dealer,
        ValueProp props, ref decimal __result)
    {
        if (!props.IsPoweredAttack()) return;
        decimal multiplier;
        if (__instance is WeakPower && dealer == __instance.Owner)
            multiplier = GetMultiplier<WeakPower>(__instance.Owner);
        else if (__instance is VulnerablePower && target == __instance.Owner)
            multiplier = GetMultiplier<VulnerablePower>(__instance.Owner);
        else
            return;

        __result = Math.Max(0m, 1m + (__result - 1m) * multiplier);
    }
}
