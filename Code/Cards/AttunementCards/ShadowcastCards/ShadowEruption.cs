using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class ShadowEruption : Shadowcast
{
    private const int BaseCost = 2;
    private const int BaseDamage = 5;
    private const int UpgradeDamage = 3;
    private const int BaseHits = 2;
    private const int ShadowCost = 20;
    private const int BaseBonusDamage = 5;
    private const int UpgradeBonusDamage = 3;

    protected ShadowEruption() : base(BaseCost, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";

    protected override LocString ShadowcastDescription => new("cards", $"{Id.Entry}.shadowcast");

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BaseDamage, ValueProp.Move),
        new DynamicVar("Hits", BaseHits),
        new DynamicVar("ShadowCost", ShadowCost),
        new DynamicVar("BonusDamage", BaseBonusDamage)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } state)
        {
            return;
        }
        var enhanced = await TryConsumeShadowcast(choiceContext, DynamicVars["ShadowCost"].IntValue);
        var damage = DynamicVars.Damage.BaseValue + (enhanced ? DynamicVars["BonusDamage"].BaseValue : 0);
        await DamageCmd.Attack(damage)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(state)
            .WithHitCount(DynamicVars["Hits"].IntValue)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
        DynamicVars["BonusDamage"].UpgradeValueBy(UpgradeBonusDamage);
    }
}
