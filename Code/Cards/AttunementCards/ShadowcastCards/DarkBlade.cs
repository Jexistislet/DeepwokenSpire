using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class DarkBlade : Shadowcast
{
    private const int BaseCost = 1;
    private const int BaseDamage = 2;
    private const int UpgradeDamage = 1;
    private const int BaseHits = 3;
    private const int ShadowCost = 10;
    private const int BaseBonusDamage = 2;
    private const int UpgradeBonusDamage = 1;

    protected DarkBlade() : base(BaseCost, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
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
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var enhanced = await TryConsumeShadowcast(choiceContext, DynamicVars["ShadowCost"].IntValue);
        var damage = DynamicVars.Damage.BaseValue + (enhanced ? DynamicVars["BonusDamage"].BaseValue : 0);
        await DamageCmd.Attack(damage)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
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
