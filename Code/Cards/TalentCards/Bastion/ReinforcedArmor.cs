using DeepwokenSpire.Code.Powers.TalentPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace DeepwokenSpire.Code.Cards.TalentCards.Bastion;

public abstract class ReinforcedArmor : Talent
{
    private const int BaseCost = 3;
    private const int UpgradeCost = -1;
    private const int PowerAmount = 1;

    protected ReinforcedArmor() : base(BaseCost, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/fist.png";

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<ReinforcedArmorPower>()
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<ReinforcedArmorPower>(choiceContext, Owner.Creature, PowerAmount, Owner.Creature, this);

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(UpgradeCost);
    }
}
