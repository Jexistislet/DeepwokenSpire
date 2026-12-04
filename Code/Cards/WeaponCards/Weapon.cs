using DeepwokenSpire.Code.Patchs;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace DeepwokenSpire.Code.Cards.WeaponCards;

public abstract class Weapon : Card
{
    protected Weapon(int cost, TargetType target)
        : base(cost, CardType.Attack, CardRarity.Basic, target)
    {
    }

    public sealed override Color BackgroundColor => new("535249");
    
    protected sealed override int TalentFrameUpgradeLevel => 5;
    public override int MaxUpgradeLevel => int.MaxValue;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeywordsPatch.Get("Weapon")
    ];
}
