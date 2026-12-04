using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace DeepwokenSpire.Code.Cards.TalentCards.Butterfly;

public abstract class SwiftRebound : Talent
{
    private const int BaseCost = 1;
    private const int BaseCards = 3;
    private const int UpgradeCost = -1;

    protected SwiftRebound() : base(BaseCost, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/cloak.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(BaseCards)
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(UpgradeCost);
    }
}
