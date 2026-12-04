using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Powers.ShadowcastPowers;

[RegisterPower]
public sealed class EnergySiphonPower : Powers
{
    private const int BaseWeakPerEnergy = 15;
    private const int BaseEnergy = 1;

    public override LocString Description
    {
        get
        {
            var description = base.Description;
            DynamicVars.AddTo(description);
            return description;
        }
    }

    public override LocString Title
    {
        get
        {
            var title = base.Title;
            title.Add(DynamicVars["WeakPerEnergy"]);
            return title;
        }
    }
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    public override int DisplayAmount => Math.Max(0,
        DynamicVars["WeakPerEnergy"].IntValue - DynamicVars["WeakApplied"].IntValue);

    protected override bool IncludeEnergyHoverTip => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("WeakPerEnergy", BaseWeakPerEnergy),
        new DynamicVar("WeakApplied", 0),
        new DynamicVar("Remaining", BaseWeakPerEnergy),
        new EnergyVar(BaseEnergy)
    ];

    public static async Task Give(PlayerChoiceContext choiceContext, Creature target, int amount,
        int weakPerEnergy, CardModel source)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weakPerEnergy);
        var existing = FindForThreshold(target, weakPerEnergy);
        if (existing is not null)
        {
            await PowerCmd.ModifyAmount(choiceContext, existing, amount, target, source);
            return;
        }

        var power = ModelDb.Power<EnergySiphonPower>().ToMutable();
        power.DynamicVars["WeakPerEnergy"].BaseValue = weakPerEnergy;
        await PowerCmd.Apply(choiceContext, power, target, amount, target, source);
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        RefreshDisplay();
        return Task.CompletedTask;
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (ReferenceEquals(power, this))
        {
            RefreshDisplay();
            return;
        }

        if (power is not WeakPower || applier != Owner || power.Owner.Side == Owner.Side ||
            amount < 1 || !Owner.IsAlive || Owner.Player is null)
        {
            return;
        }

        var energy = RecordWeak((int)amount);
        if (energy > 0)
        {
            await PlayerCmd.GainEnergy(energy, Owner.Player);
        }
    }

    private static EnergySiphonPower? FindForThreshold(Creature target, int weakPerEnergy)
    {
        return target.GetPowerInstances<EnergySiphonPower>()
            .FirstOrDefault(power => power.DynamicVars["WeakPerEnergy"].IntValue == weakPerEnergy);
    }

    private int RecordWeak(int amount)
    {
        var total = DynamicVars["WeakApplied"].IntValue + amount;
        var threshold = DynamicVars["WeakPerEnergy"].IntValue;
        DynamicVars["WeakApplied"].BaseValue = total % threshold;
        RefreshDisplay();
        return total / threshold * Amount;
    }

    private void RefreshDisplay()
    {
        DynamicVars.Energy.BaseValue = Amount;
        DynamicVars["Remaining"].BaseValue = DisplayAmount;
        InvokeDisplayAmountChanged();
    }
}
