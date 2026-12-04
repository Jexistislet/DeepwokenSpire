using DeepwokenSpire.Code.Powers;
using DeepwokenSpire.Code.Powers.OathPowers;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;

namespace DeepwokenSpire.Code.Patchs;

//中途打断行动。

internal static class EnemyMoveInterruptPatch
{
    private sealed class InterruptedMoveException(Creature attacker, IReadOnlyList<DamageResult> results) : Exception
    {
        internal Creature Attacker { get; } = attacker;
        internal IReadOnlyList<DamageResult> Results { get; } = results;
    }

    [HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.Damage), new[]
    {
        typeof(PlayerChoiceContext), typeof(IEnumerable<DamageTargetData>), typeof(decimal),
        typeof(ValueProp), typeof(Creature), typeof(CardModel),
        typeof(MegaCrit.Sts2.Core.Entities.Cards.CardPlay), typeof(ModifyDamageHookType)
    })]
    private static class DamagePatch
    {
        [HarmonyPrefix]
        private static void Capture(IEnumerable<DamageTargetData>? targetData, out BlueAuraPower[] __state)
        {
            __state = targetData?.SelectMany(data => data.target.Powers.OfType<BlueAuraPower>()).ToArray() ?? [];
        }

        [HarmonyPostfix]
        private static void Complete(Creature? dealer, BlueAuraPower[] __state, ref Task<IEnumerable<DamageResult>> __result)
        {
            if (__state.Length > 0)
            {
                __result = FinishDamage(__result, dealer, __state);
            }
        }

        private static async Task<IEnumerable<DamageResult>> FinishDamage(Task<IEnumerable<DamageResult>> damage,
            Creature? dealer, BlueAuraPower[] auras)
        {
            var results = await damage;
            var triggered = auras.Where(aura => aura.Triggered && aura.TriggeredBy == dealer).ToArray();
            if (triggered.Length == 0)
            {
                return results;
            }

            foreach (var aura in triggered)
            {
                await PowerCmd.Remove(aura);
            }

            if (dealer is { Side: CombatSide.Enemy, Monster.IsPerformingMove: true })
            {
                throw new InterruptedMoveException(dealer, results.ToArray());
            }

            return results;
        }
    }

    [HarmonyPatch(typeof(AttackCommand), nameof(AttackCommand.Execute))]
    private static class AttackPatch
    {
        [HarmonyPostfix]
        private static void Complete(AttackCommand __instance, PlayerChoiceContext? choiceContext, ref Task<AttackCommand> __result)
        {
            if (!__result.IsCompletedSuccessfully &&
                __instance.Attacker is { Side: CombatSide.Enemy, Monster.IsPerformingMove: true })
                __result = FinishAttack(__result, __instance, choiceContext);
        }

        private static async Task<AttackCommand> FinishAttack(Task<AttackCommand> attack, AttackCommand command,
            PlayerChoiceContext? context)
        {
            try
            {
                return await attack;
            }
            catch (InterruptedMoveException interruption) when (interruption.Attacker == command.Attacker)
            {
                command.AddResultsInternal(interruption.Results);
                var attacker = interruption.Attacker;
                var state = attacker.CombatState!;
                CombatManager.Instance.History.CreatureAttacked(state, attacker,
                    command.Results.SelectMany(results => results).ToList());
                await Hook.AfterAttack(state, context ?? new BlockingPlayerChoiceContext(), command);
                throw;
            }
        }
    }

    [HarmonyPatch(typeof(MoveState), nameof(MoveState.PerformMove))]
    private static class MovePatch
    {
        [HarmonyPostfix]
        private static void Complete(ref Task __result)
        {
            if (!__result.IsCompletedSuccessfully)
                __result = FinishMove(__result);
        }

        private static async Task FinishMove(Task move)
        {
            try
            {
                await move;
            }
            catch (InterruptedMoveException)
            {
            }
        }
    }
}
