using DeepwokenSpire.Code.Powers.ShadowcastPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class FearTheDark : Shadowcast
{
    private const int BaseCost = 1;
    private const int UpgradeCost = -1;
    private const int Vulnerable = 3;

    protected FearTheDark() : base(BaseCost, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ShadowcastVulnerablePower>(Vulnerable)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<ShadowcastVulnerablePower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await PowerCmd.Apply<ShadowcastVulnerablePower>(choiceContext, cardPlay.Target,
            DynamicVars["ShadowcastVulnerablePower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(UpgradeCost);
    }
}
