using DeepwokenSpire.Code.Powers.ShadowcastPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class SightlessStill : Shadowcast
{
    private const int BaseCost = 1;
    private const int UpgradeCost = -1;

    protected SightlessStill() : base(BaseCost, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<ShadowcastVulnerablePower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } state)
        {
            return;
        }

        var conversions = state.Creatures.Where(creature => creature.IsAlive)
            .Select(creature => (Creature: creature, Weak: creature.GetPower<WeakPower>()))
            .Where(entry => entry.Weak is { Amount: > 0 })
            .Select(entry => (entry.Creature, Weak: entry.Weak!, Amount: entry.Weak!.Amount))
            .ToArray();

        foreach (var entry in conversions)
        {
            await PowerCmd.Remove(entry.Weak);
        }

        foreach (var entry in conversions)
        {
            if (entry.Creature.IsAlive)
            {
                await PowerCmd.Apply<ShadowcastVulnerablePower>(choiceContext, entry.Creature,
                    entry.Amount, Owner.Creature, this);
            }
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(UpgradeCost);
    }
}
