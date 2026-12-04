using DeepwokenSpire.Code.Cards.OathCards.Contractor;
using DeepwokenSpire.Code.Cards.WeaponCards;
using DeepwokenSpire.Code.Pools;
using DeepwokenSpire.Code.Powers;
using DeepwokenSpire.Code.Powers.OathPowers;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Relics;

[RegisterRelic(typeof(RelicPools))]
public sealed class ContractorRelic : Relics
{
    private const int ProgressPerTrigger = 1;
    private const int ProgressPerFatal = 5;

    private readonly List<PlayState> _plays = [];

    private sealed class PlayState(CardPlay play, HashSet<Creature> fatalTargets)
    {
        internal CardPlay Play { get; } = play;
        internal HashSet<Creature> Pending { get; } = [];
        internal HashSet<Creature> FatalTargets { get; } = fatalTargets;

        internal bool Applied { get; set; }
    }

    [SavedProperty]
    public int OathProgress { get; private set; }
    public override bool ShowCounter => true;
    public override int DisplayAmount => OathProgress;
    public override RelicRarity Rarity => RelicRarity.Starter;
    public override bool IsAllowedInShops => false;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<HiddenTendrilPower>()
    ];

    protected override bool IsAllowedInternal(IRunState runState) => false;

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner == Owner)
        {
            var fatalTargets = cardPlay.Card is DeepwokenJudgement or PalaceTachi
                ? Owner.Creature.CombatState!.GetOpponentsOf(Owner.Creature)
                    .Where(target => target.IsAlive && target.Powers.All(power => power.ShouldOwnerDeathTriggerFatal()))
                    .ToHashSet()
                : [];

            _plays.Add(new PlayState(cardPlay, fatalTargets));
        }
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await ResolveTendrils(choiceContext, cardPlay.Card);
        _plays.RemoveAll(play => ReferenceEquals(play.Play, cardPlay));
    }

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.ModelSource is CardModel card)
        {
            await ResolveTendrils(choiceContext, card);
        }
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _plays.Clear();
        return Task.CompletedTask;
    }

    public override Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != Owner.Creature || cardSource?.Owner != Owner ||
            cardSource is not (Contractor or Weapon) || result.TotalDamage <= 0)
        {
            return Task.CompletedTask;
        }

        var play = _plays.LastOrDefault(play => ReferenceEquals(play.Play.Card, cardSource));
        if (play is null)
        {
            return Task.CompletedTask;
        }

        if (result.WasTargetKilled && play.FatalTargets.Contains(target))
        {
            GainProgress(ProgressPerFatal);
        }

        if (play.Applied)
        {
            return Task.CompletedTask;
        }

        if (target.IsAlive && !result.WasTargetKilled)
        {
            play.Pending.Add(target);
        }

        return Task.CompletedTask;
    }

    private void GainProgress(int amount)
    {
        OathProgress += amount;
        InvokeDisplayAmountChanged();
    }

    private async Task ResolveTendrils(PlayerChoiceContext context, CardModel card)
    {
        var play = _plays.LastOrDefault(play => ReferenceEquals(play.Play.Card, card));
        if (play is null || play.Applied || play.Pending.Count == 0)
        {
            return;
        }

        play.Applied = true;
        foreach (var target in play.Pending)
        {
            await HiddenTendrilPower.Give(context, target, Owner.Creature, card);
        }

        play.Pending.Clear();
        if (await HiddenTendrilPower.TriggerAll(context, Owner.Creature, card))
        {
            GainProgress(ProgressPerTrigger);
        }
    }
}
