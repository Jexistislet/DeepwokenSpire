using DeepwokenSpire.Code.Pools;
using DeepwokenSpire.Code.Powers.OathPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Cards.OathCards.Contractor;

[RegisterCard(typeof(ContractorCardPool))]
public sealed class Equalizer : Contractor
{
    private const int BaseCost = 1;
    private const int BaseDamage = 6;
    private const int UpgradeDamage = 3;
    private const int AuraAmount = 1;

    public Equalizer() : base(BaseCost, CardType.Attack, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BaseDamage, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        PowerHoverTip
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (Owner.Creature.IsAlive)
        {
            var aura = await PowerCmd.Apply<BlueAuraPower>(choiceContext, Owner.Creature, AuraAmount, Owner.Creature, this);
            if (aura is not null)
            {
                aura.PreserveOnCardPlay |= CurrentUpgradeLevel > 0;
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
    }

    private IHoverTip PowerHoverTip
    {
        get
        {
            var power = (BlueAuraPower)ModelDb.Power<BlueAuraPower>().ToMutable();
            power.PreserveOnCardPlay = CurrentUpgradeLevel > 0;
            return new HoverTip(power, power.Description.GetFormattedText(), isSmart: false);
        }
    }
}
