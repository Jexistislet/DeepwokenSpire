using DeepwokenSpire.Code.Powers.ShadowcastPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class LastingSorrow : Shadowcast
{
    private const int BaseCost = 0;
    private const int BaseExtra = 0;
    private const int UpgradeExtra = 1;

    protected LastingSorrow() : base(BaseCost, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";

    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Extra", BaseExtra)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<ShadowcastVulnerablePower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var duration = ResolveEnergyXValue() + DynamicVars["Extra"].IntValue;
        await PowerCmd.Apply<LastingSorrowPower>(choiceContext, Owner.Creature, duration, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Extra"].UpgradeValueBy(UpgradeExtra);
    }
}
