using DeepwokenSpire.Code.Powers.TalentPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace DeepwokenSpire.Code.Cards.TalentCards.Bastion;

public abstract class BattleTendency : Talent
{
    private const int BaseCost = 0;
    private const int BaseBlock = 2;
    private const int UpgradeBlock = 1;

    protected BattleTendency() : base(BaseCost, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/lungs.png";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<BattleTendencyPower>(BaseBlock)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<BattleTendencyPower>(choiceContext, Owner.Creature,
            DynamicVars["BattleTendencyPower"].BaseValue, Owner.Creature, this);

    protected override void OnUpgrade()
    {
        DynamicVars["BattleTendencyPower"].UpgradeValueBy(UpgradeBlock);
    }
}
