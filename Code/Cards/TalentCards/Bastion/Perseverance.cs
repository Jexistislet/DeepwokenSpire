using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DeepwokenSpire.Code.Cards.TalentCards.Bastion;

public abstract class Perseverance : Talent
{
    private const int BaseCost = 1;
    private const int BasePlating = 3;
    private const int UpgradePlating = 2;

    protected Perseverance() : base(BaseCost, CardType.Power, CardRarity.Common, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/grip.png";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<PlatingPower>(BasePlating)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<PlatingPower>(),
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<PlatingPower>(choiceContext, Owner.Creature,
            DynamicVars["PlatingPower"].BaseValue, Owner.Creature, this);

    protected override void OnUpgrade()
    {
        DynamicVars["PlatingPower"].UpgradeValueBy(UpgradePlating);
    }
}
