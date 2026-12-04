using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Powers.OathPowers;

[RegisterPower]
public sealed class BlueAuraPower : Powers
{
    public override LocString Title
    {
        get
        {
            var title = base.Title;
            title.Add("PreserveOnCardPlay", PreserveOnCardPlay ? 1 : 0);
            return title;
        }
    }

    public override LocString Description
    {
        get
        {
            var description = base.Description;
            description.Add("PreserveOnCardPlay", PreserveOnCardPlay ? 1 : 0);
            return description;
        }
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    internal bool PreserveOnCardPlay { get; set; }
    internal Creature? TriggeredBy { get; private set; }
    internal bool Triggered { get; private set; }

    public override decimal ModifyDamageCap(Creature? target, ValueProp props, Creature? dealer, CardModel? cardSource, MegaCrit.Sts2.Core.Entities.Cards.CardPlay? cardPlay)
    {
        return target == Owner ? 0 : base.ModifyDamageCap(target, props, dealer, cardSource, cardPlay);
    }

    public override Task BeforeDamageReceived(PlayerChoiceContext choiceContext, Creature target,
        decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target == Owner)
        {
            Triggered = true;
            TriggeredBy = dealer;
        }

        return Task.CompletedTask;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay) =>
        !PreserveOnCardPlay && cardPlay.Card.Owner == Owner.Player ? PowerCmd.Remove(this) : Task.CompletedTask;

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState state) =>
        participants.Contains(Owner) ? PowerCmd.Remove(this) : Task.CompletedTask;
}
