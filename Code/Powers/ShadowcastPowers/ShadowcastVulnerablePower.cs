using DeepwokenSpire.Code.Patchs;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Powers.ShadowcastPowers;

[RegisterPower]
public sealed class ShadowcastVulnerablePower : Powers
{
    private const decimal DamageBonus = 0.5m;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("DamageIncrease", 1m + DamageBonus)
    ];

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount,
        ValueProp props, Creature? dealer, CardModel? cardSource, MegaCrit.Sts2.Core.Entities.Cards.CardPlay? cardPlay)
    {
        if (target != Owner || !props.IsPoweredAttack() ||
            !CardKeywordsPatch.Has(cardSource, "Shadowcast"))
            return 1m;

        var vulnerableMultiplier = target.GetPower<VulnerablePower>()?
            .ModifyDamageMultiplicative(target, amount, props, dealer, cardSource, cardPlay) ?? 1m;
        var bonus = DamageBonus * PowerEffectMultiplierPatch.GetMultiplier<ShadowcastVulnerablePower>(Owner);
        return (vulnerableMultiplier + bonus) / vulnerableMultiplier;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Enemy)
            await PowerCmd.TickDownDuration(this);
    }
}
