using DeepwokenSpire.Code.Patchs;
using DeepwokenSpire.Code.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Cards.WeaponCards;

[RegisterCard(typeof(ContractorCardPool))]
public sealed class Deepspindle : Weapon
{
    private const int BaseCost = 1;
    private const int BaseDamage = 6;
    private const int FollowUpDamage = 2;
    private const int FollowUpHits = 2;
    private const int UpgradeHits = 1;

    public Deepspindle() : base(BaseCost, TargetType.AnyEnemy)
    {
    }

    public override string ArtworkPath => "Weapons/deepspindle.png";

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeywordsPatch.Get("Shadowcast")
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BaseDamage, ValueProp.Move),
        new DamageVar(nameof(FollowUpDamage), FollowUpDamage, ValueProp.Move),
        new DynamicVar("Hits", FollowUpHits)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        for (var hit = 0; hit < DynamicVars["Hits"].IntValue && cardPlay.Target.IsAlive && Owner.Creature.IsAlive; hit++)
        {
            await DamageCmd.Attack(DynamicVars[nameof(FollowUpDamage)].BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithNoAttackerAnim()
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(UpgradeHits);
    }
}
