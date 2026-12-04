using DeepwokenSpire.Code.Powers.ShadowcastPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class UmbralSlash : Shadowcast
{
    private const int BaseCost = 1;
    private const int BaseDamage = 9;
    private const int UpgradeDamage = 3;
    private const int ShadowCost = 20;
    private const int BaseTemporaryStrength = 1;
    private const int UpgradeTemporaryStrength = 1;
    private const int BlockedDamageMultiplier = 2;

    protected UmbralSlash() : base(BaseCost, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";
    protected override LocString ShadowcastDescription => new("cards", $"{Id.Entry}.shadowcast");

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BaseDamage, ValueProp.Move),
        new DynamicVar("ShadowCost", ShadowCost),
        new DynamicVar("TemporaryStrength", BaseTemporaryStrength)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var enhanced = await TryConsumeShadowcast(choiceContext, DynamicVars["ShadowCost"].IntValue);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (enhanced && Owner.Creature.IsAlive)
        {
            await PowerCmd.Apply<UmbralSlashPower>(choiceContext, Owner.Creature,
                DynamicVars["TemporaryStrength"].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
        DynamicVars["TemporaryStrength"].UpgradeValueBy(UpgradeTemporaryStrength);
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount,
        ValueProp props, Creature? dealer, CardModel? cardSource, MegaCrit.Sts2.Core.Entities.Cards.CardPlay? cardPlay) =>
        ReferenceEquals(cardSource, this) && props.IsPoweredAttack() && target?.Block > 0
            ? BlockedDamageMultiplier
            : 1m;
}
