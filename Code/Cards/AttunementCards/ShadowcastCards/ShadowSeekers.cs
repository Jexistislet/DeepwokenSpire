using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class ShadowSeekers : Shadowcast
{
    private const int BaseCost = 1;
    private const int BaseDamage = 2;
    private const int BaseHits = 3;
    private const int BaseShadowPerHit = 10;
    private const int UpgradeShadowPerHit = -5;
    private const int BaseMaxExtraHits = 3;
    private const int UpgradeMaxExtraHits = 3;

    protected ShadowSeekers() : base(BaseCost, CardType.Attack, CardRarity.Common, TargetType.RandomEnemy)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";

    protected override LocString ShadowcastDescription => new("cards", $"{Id.Entry}.shadowcast");

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BaseDamage, ValueProp.Move),
        new DynamicVar("Hits", BaseHits),
        new DynamicVar("ShadowPerHit", BaseShadowPerHit),
        new DynamicVar("MaxExtraHits", BaseMaxExtraHits),
        new DynamicVar("MaxShadow", BaseShadowPerHit * BaseMaxExtraHits)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } state)
        {
            return;
        }

        var hits = CalculateHitCount(GetShadowcast());
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingRandomOpponents(state)
            .WithHitCount(hits)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ShadowPerHit"].UpgradeValueBy(UpgradeShadowPerHit);
        DynamicVars["MaxExtraHits"].UpgradeValueBy(UpgradeMaxExtraHits);
    }

    private int CalculateHitCount(int shadow)
    {
        var extraHits = CalculateShadowcastSteps(shadow, DynamicVars["ShadowPerHit"].IntValue,
            DynamicVars["MaxExtraHits"].IntValue);
        return DynamicVars["Hits"].IntValue + extraHits;
    }
}
