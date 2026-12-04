using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace DeepwokenSpire.Code.Cards.OathCards;

public abstract class Oath : Card
{
    protected Oath(int cost, CardType type, TargetType target)
        : base(cost, type, CardRarity.Basic, target)
    {
    }

    public sealed override Color BackgroundColor => new("192C3E");

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeyword.Eternal,
        CardKeyword.Innate,
        CardKeyword.Retain
    ];
}
