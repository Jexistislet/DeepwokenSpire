using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Powers.ShadowcastPowers;

[RegisterPower]
public sealed class DarkWaltzPower : Powers
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    internal static decimal GetEffectBonus(Creature creature)
    {
        if (creature.CombatState is not { } combatState)
        {
            return 0m;
        }

        return combatState.Creatures
            .SelectMany(target => target.GetPowerInstances<DarkWaltzPower>())
            .Select(power => (decimal)power.Amount)
            .Sum();
    }

    public override bool TryModifyPowerAmountReceived(PowerModel canonicalPower, Creature target,
        decimal amount, Creature? applier, out decimal modifiedAmount)
    {
        modifiedAmount = amount;
        if (amount >= 0 || canonicalPower is not (WeakPower or ShadowcastVulnerablePower))
            return false;

        // 多个持有者的华尔兹加算，由首个实例统一处理，避免重复相乘。
        var powers = Owner.CombatState!.Creatures
            .SelectMany(creature => creature.GetPowerInstances<DarkWaltzPower>()).ToArray();
        if (!ReferenceEquals(powers.FirstOrDefault(), this)) return false;
        modifiedAmount = amount * (1m + powers.Sum(power => power.Amount));
        return true;
    }

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState state)
    {
        if (participants.Contains(Owner))
        {
            await PowerCmd.Remove(this);
        }
    }
}
