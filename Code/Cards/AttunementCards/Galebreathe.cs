using DeepwokenSpire.Code.Patchs;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace DeepwokenSpire.Code.Cards.AttunementCards;

public abstract class Galebreathe : Card
{
    protected Galebreathe(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeywordsPatch.Get("Galebreathe")
    ];
}
