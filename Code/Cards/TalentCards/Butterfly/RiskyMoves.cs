using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace DeepwokenSpire.Code.Cards.TalentCards.Butterfly;

public abstract class RiskyMoves : Talent
{
    private const int BaseCost = 0;

    protected RiskyMoves() : base(BaseCost, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/cloak.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeyword.Exhaust
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var cards = PileType.Hand.GetPile(Owner).Cards.ToArray();
        return CardCmd.DiscardAndDraw(choiceContext, cards, cards.Length);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
