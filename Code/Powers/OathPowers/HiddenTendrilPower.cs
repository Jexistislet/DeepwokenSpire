using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Powers.OathPowers;

[RegisterPower]
public sealed class HiddenTendrilPower : Powers
{
    private const int TendrilAmount = 1;
    private const int TriggerThreshold = 2;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
    ];

    public static async Task Give(PlayerChoiceContext context, Creature target, Creature applier, CardModel? source)
    {
        if (target.IsAlive && target.CombatState is not null)
        {
            await PowerCmd.Apply<HiddenTendrilPower>(context, target, TendrilAmount, applier, source);
        }
    }

    public static async Task<bool> TriggerAll(PlayerChoiceContext context, Creature applier, CardModel? source)
    {
        if (applier.CombatState is not { } state)
        {
            return false;
        }

        var tendrils = state.GetOpponentsOf(applier)
            .Where(enemy => enemy.IsAlive)
            .SelectMany(enemy => enemy.Powers.OfType<HiddenTendrilPower>())
            .Where(power => power.Applier == applier)
            .Select(power => (Power: power, Target: power.Owner, Count: power.Amount))
            .ToArray();

        if (tendrils.Sum(tendril => tendril.Count) < TriggerThreshold)
        {
            return false;
        }

        foreach (var tendril in tendrils)
        {
            await PowerCmd.Remove(tendril.Power);
        }

        foreach (var tendril in tendrils)
        {
            await Trigger(context, tendril.Target, applier, source, tendril.Count);
        }

        return true;
    }

    private static async Task Trigger(PlayerChoiceContext context, Creature target, Creature applier, CardModel? source, int amount)
    {
        if (!target.IsAlive)
        {
            return;
        }

        await PowerCmd.Apply<WeakPower>(context, target, amount, applier, source);
        await PowerCmd.Apply<VulnerablePower>(context, target, amount, applier, source);
    }
}
