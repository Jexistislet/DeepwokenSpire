using DeepwokenSpire.Code.Powers.ShadowcastPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class DarkHours : Shadowcast
{
    private const int BaseCost = 0;
    private const int BaseVulnerable = 1;
    private const int UpgradeVulnerable = 1;
    private const int BaseShadowPerStack = 15;
    private const int UpgradeShadowPerStack = -5;
    private const int BaseMaxExtraStacks = 2;
    private const int UpgradeMaxExtraStacks = 1;
    private const int MaxShadow = 30;

    protected DarkHours() : base(BaseCost, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";

    protected override LocString ShadowcastDescription => new("cards", $"{Id.Entry}.shadowcast");

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ShadowcastVulnerablePower>(BaseVulnerable),
        new DynamicVar("ShadowPerStack", BaseShadowPerStack),
        new DynamicVar("MaxExtraStacks", BaseMaxExtraStacks),
        new DynamicVar("MaxShadow", MaxShadow)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<ShadowcastVulnerablePower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await PowerCmd.Apply<ShadowcastVulnerablePower>(choiceContext, cardPlay.Target,
            CalculateVulnerable(GetShadowcast()), Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ShadowcastVulnerablePower"].UpgradeValueBy(UpgradeVulnerable);
        DynamicVars["ShadowPerStack"].UpgradeValueBy(UpgradeShadowPerStack);
        DynamicVars["MaxExtraStacks"].UpgradeValueBy(UpgradeMaxExtraStacks);
    }

    private int CalculateVulnerable(int shadow)
    {
        return DynamicVars["ShadowcastVulnerablePower"].IntValue + CalculateShadowcastSteps(
            shadow, DynamicVars["ShadowPerStack"].IntValue,
            DynamicVars["MaxExtraStacks"].IntValue);
    }
}
