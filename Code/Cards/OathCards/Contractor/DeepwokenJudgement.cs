using DeepwokenSpire.Code.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Cards.OathCards.Contractor;

[RegisterCard(typeof(ContractorCardPool), FullPublicEntry = "DEEPWOKEN_SPIRE_CARD_JUDGEMENT")]
public sealed class DeepwokenJudgement : Contractor
{
    private const int BaseCost = 1;
    private const int BaseDamage = 6;
    private const int UpgradeDamage = 3;
    private const int DamagePerGrowth = 1;
    private const int BaseProgressPerPoint = 2;
    private const int UpgradeProgressPerPoint = -1;

    public DeepwokenJudgement() : base(BaseCost, CardType.Attack, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(BaseDamage),
        new ExtraDamageVar(DamagePerGrowth),
        new DynamicVar("ProgressPerPoint", BaseProgressPerPoint),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(ProgressBonus)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await DamageCmd.Attack(DynamicVars.CalculatedDamage)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(UpgradeDamage);
        DynamicVars["ProgressPerPoint"].UpgradeValueBy(UpgradeProgressPerPoint);
    }
}
