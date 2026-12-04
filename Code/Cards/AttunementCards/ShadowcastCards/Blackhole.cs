using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class Blackhole : Shadowcast
{
    private const int BaseCost = 1;
    private const int WeakDivisor = 2;
    private const int UpgradeCost = -1;

    protected Blackhole() : base(BaseCost, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<WeakPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        if (CombatState is not { } state)
        {
            return;
        }

        // Snapshot before applying to anyone, including the selected enemy.
        var amount = (int)Math.Ceiling(cardPlay.Target.GetPowerAmount<WeakPower>() / (decimal)WeakDivisor);
        if (amount <= 0)
        {
            return;
        }

        await PowerCmd.Apply<WeakPower>(choiceContext,
            state.GetOpponentsOf(Owner.Creature).Where(enemy => enemy.IsAlive).ToArray(),
            amount, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(UpgradeCost);
    }
}
