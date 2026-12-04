using DeepwokenSpire.Code.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Cards.WeaponCards;

[RegisterCard(typeof(ContractorCardPool))]
public sealed class PalaceTachi : Weapon
{
    private const int BaseCost = 2;
    private const int BaseDamage = 9;
    private const int BaseKillGrowth = 1;
    private const int UpgradeKillGrowth = 1;

    private int _killCount;

    public PalaceTachi() : base(BaseCost, TargetType.AllEnemies)
    {
    }

    public override string ArtworkPath => "Weapons/question.png";

    [SavedProperty]
    public int KillCount
    {
        get => _killCount;
        set
        {
            AssertMutable();
            _killCount = value;
            RecalculateDamage();
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BaseDamage, ValueProp.Move),
        new DynamicVar("KillGrowth", BaseKillGrowth)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.Static(StaticHoverTip.Fatal)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var fatalTargets = CombatState!.GetOpponentsOf(Owner.Creature)
            .Where(target => target.IsAlive && target.Powers.All(power => power.ShouldOwnerDeathTriggerFatal()))
            .ToHashSet();

        var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        var kills = attack.Results
            .SelectMany(results => results)
            .Where(result => result.WasTargetKilled && fatalTargets.Contains(result.Receiver))
            .Select(result => result.Receiver)
            .Distinct()
            .Count();

        if (kills > 0)
        {
            KillCount += kills;

            if (!IsDupe && DeckVersion is PalaceTachi deckCard && !ReferenceEquals(deckCard, this))
            {
                deckCard.KillCount += kills;
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["KillGrowth"].UpgradeValueBy(UpgradeKillGrowth);
        if (KillCount > 0)
        {
            DynamicVars.Damage.UpgradeValueBy(KillCount * UpgradeKillGrowth);
        }
    }

    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        RecalculateDamage();
    }

    private void RecalculateDamage()
    {
        DynamicVars.Damage.BaseValue = BaseDamage + KillCount * DynamicVars["KillGrowth"].IntValue;
    }
}
