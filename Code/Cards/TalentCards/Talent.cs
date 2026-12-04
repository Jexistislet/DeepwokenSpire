using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace DeepwokenSpire.Code.Cards.TalentCards;

public abstract class Talent : Card
{
    protected Talent(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target)
    {
    }

    public sealed override Color BackgroundColor => Rarity switch
    {
        CardRarity.Rare => new Color("3A7581"),
        CardRarity.Uncommon => new Color("915E5F"),
        _ => new Color("62615A")
    };
}
