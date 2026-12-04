using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Powers.ShadowcastPowers;

[RegisterPower]
public sealed class DarkRiftPower : Powers
{
    private const int BaseShadowPerBlock = 4;
    private const int BaseMaxBlock = 15;
    private const int MaxShadow = 60;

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
            title.Add(DynamicVars["ShadowPerBlock"]);
            return title;
        }
    }
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ShadowPerBlock", BaseShadowPerBlock),
        new DynamicVar("MaxBlock", BaseMaxBlock),
        new DynamicVar("MaxShadow", MaxShadow),
        new BlockVar(0, ValueProp.Unpowered)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get
        {
            foreach (var tip in base.AdditionalHoverTips)
                yield return tip;

            var description = new LocString("cards", "DEEPWOKEN_SPIRE_CARD_DARK_RIFT.shadowcast");
            DynamicVars.AddTo(description);
            yield return new HoverTip(ModelDb.Power<ShadowcastPower>(), description.GetFormattedText(), isSmart: false);
            yield return HoverTipFactory.Static(StaticHoverTip.Block);
        }
    }

    public static async Task Give(PlayerChoiceContext context, Creature target, int amount,
        int shadowPerBlock, int maxBlock, CardModel source)
    {
        var existing = target.GetPowerInstances<DarkRiftPower>().FirstOrDefault(power =>
            power.DynamicVars["ShadowPerBlock"].IntValue == shadowPerBlock &&
            power.DynamicVars["MaxBlock"].IntValue == maxBlock);
        if (existing is not null)
        {
            await PowerCmd.ModifyAmount(context, existing, amount, target, source);
            return;
        }

        var power = ModelDb.Power<DarkRiftPower>().ToMutable();
        power.DynamicVars["ShadowPerBlock"].BaseValue = shadowPerBlock;
        power.DynamicVars["MaxBlock"].BaseValue = maxBlock;
        await PowerCmd.Apply(context, power, target, amount, target, source);
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        RefreshBlock();
        return Task.CompletedTask;
    }

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (ReferenceEquals(power, this) || (power is ShadowcastPower && power.Owner == Owner))
        {
            RefreshBlock();
        }

        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnEndEarly(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || !Owner.IsAlive ||
            !ReferenceEquals(Owner.GetPower<DarkRiftPower>(), this))
        {
            return;
        }

        var block = CalculateTotalBlock();
        if (block > 0)
        {
            await CreatureCmd.GainBlock(Owner, block, ValueProp.Unpowered, null);
        }
    }

    private void RefreshBlock()
    {
        DynamicVars.Block.BaseValue = CalculateBlock(Owner.GetPowerAmount<ShadowcastPower>());
        InvokeDisplayAmountChanged();
    }

    private int CalculateBlock(int shadow)
    {
        return Math.Min(Math.Max(0, shadow) / DynamicVars["ShadowPerBlock"].IntValue,
            DynamicVars["MaxBlock"].IntValue) * Amount;
    }

    private int CalculateTotalBlock()
    {
        var shadow = Owner.GetPowerAmount<ShadowcastPower>();
        return Owner.GetPowerInstances<DarkRiftPower>().Sum(power => power.CalculateBlock(shadow));
    }
}
