using DeepwokenSpire.Code.Pools;
using DeepwokenSpire.Code.Powers;
using DeepwokenSpire.Code.Powers.OathPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Cards.OathCards.Contractor;

[RegisterCard(typeof(ContractorCardPool))]
public sealed class LordsSlice : Contractor
{
    private const int BaseCost = 1;
    private const int BaseBlock = 5;
    private const int UpgradeBlock = 3;
    private const int BaseDamage = 6;
    private const int UpgradeDamage = 3;
    private const int BlockPerGrowth = 1;
    private const int BaseProgressPerPoint = 2;
    private const int UpgradeProgressPerPoint = -1;

    public LordsSlice() : base(BaseCost, CardType.Skill, TargetType.AnyEnemy)
    {
    }

    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(BaseBlock),
        new CalculationExtraVar(BlockPerGrowth),
        new DynamicVar("ProgressPerPoint", BaseProgressPerPoint),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier(ProgressBonus),
        new DamageVar(BaseDamage, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<HiddenTendrilPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await CreatureCmd.GainBlock(
            Owner.Creature,
            DynamicVars.CalculatedBlock.Calculate(cardPlay.Target),
            DynamicVars.CalculatedBlock.Props,
            cardPlay);

        if (cardPlay.Target.IsAlive && cardPlay.Target.Powers.Any(power => power is HiddenTendrilPower))
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(UpgradeBlock);
        DynamicVars["ProgressPerPoint"].UpgradeValueBy(UpgradeProgressPerPoint);
        DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
    }
}
