using DeepwokenSpire.Code.Cards.OathCards;
using DeepwokenSpire.Code.Patchs;
using DeepwokenSpire.Code.Relics;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;

namespace DeepwokenSpire.Code.Cards.OathCards.Contractor;

public abstract class Contractor : Oath
{
    protected Contractor(int cost, CardType type, TargetType target) : base(cost, type, target)
    {
    }

    public sealed override string ArtworkPath => "Symbols/contractor.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeywordsPatch.Get("Contractor")
    ];

    protected static decimal ProgressBonus(CardModel card, Creature? target) =>
        (card.IsMutable ? card.Owner?.Relics.OfType<ContractorRelic>().FirstOrDefault()?.OathProgress ?? 0 : 0)
        / card.DynamicVars["ProgressPerPoint"].IntValue;
}
