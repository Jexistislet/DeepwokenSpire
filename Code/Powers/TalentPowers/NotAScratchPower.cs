using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Powers.TalentPowers;

[RegisterPower]
public sealed class NotAScratchPower : Powers
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        foreach (var power in Owner.Powers.Where(power => power.TypeForCurrentAmount == PowerType.Debuff).ToArray())
        {
            await PowerCmd.Remove(power);
        }
    }

    public override bool TryModifyPowerAmountReceived(PowerModel canonicalPower, Creature target,
        decimal amount, Creature? applier, out decimal modifiedAmount)
    {
        if (target == Owner && canonicalPower.GetTypeForAmount(amount) == PowerType.Debuff)
        {
            modifiedAmount = 0;
            return true;
        }

        modifiedAmount = amount;
        return false;
    }
}
