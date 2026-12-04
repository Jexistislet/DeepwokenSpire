using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DeepwokenSpire.Code.Cards.TalentCards.Butterfly;

public abstract class Ghost : Talent
{
    private const int BaseCost = 2;
    private const int BaseIntangible = 1;

    protected Ghost() : base(BaseCost, CardType.Skill, CardRarity.Rare, TargetType.Self)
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
        new PowerVar<IntangiblePower>(BaseIntangible)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<IntangiblePower>()
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        PowerCmd.Apply<IntangiblePower>(choiceContext, Owner.Creature,
            DynamicVars["IntangiblePower"].BaseValue, Owner.Creature, this);

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
