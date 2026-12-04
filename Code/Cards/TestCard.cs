using DeepwokenSpire.Code.Pools;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DeepwokenSpire.Code.Cards;

[RegisterCard(typeof(ContractorCardPool))]
public sealed class TestCard : Card
{
    private const int EnergyGain = 10;
    private const int BaseCost = 0;
    private const int BaseHeal = 80;

    public TestCard() : base(BaseCost, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    public override Color BackgroundColor => new("535249");
    public override string ArtworkPath => "Symbols/question.png";

    public override int MaxUpgradeLevel => 0;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeyword.Innate,
        CardKeyword.Retain
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(BaseHeal)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainEnergy(EnergyGain, Owner);
        await CreatureCmd.Heal(Owner.Creature, DynamicVars["Heal"].BaseValue);
        if (CombatState is not { } combatState)
            return;

        var cardsToRemove = new[] { PileType.Hand, PileType.Draw, PileType.Discard, PileType.Exhaust, PileType.Play }
            .SelectMany(pile => pile.GetPile(Owner).Cards)
            .Where(card => card != this)
            .ToArray();
        await CardPileCmd.RemoveFromCombat(cardsToRemove);

        var options = Owner.Character.CardPool.AllCards
            .OrderBy(card => card.Id.Entry, StringComparer.Ordinal)
            .ToArray();
        if (options.Length == 0)
            return;

        var selected = await CardSelectCmd.FromSimpleGrid(
            choiceContext, options, Owner, new CardSelectorPrefs(SelectionScreenPrompt, 1));
        foreach (var card in selected)
        {
            var generated = combatState.CreateCard(card, Owner);
            await CardPileCmd.AddGeneratedCardToCombat(generated, PileType.Hand, Owner);
        }
    }

    protected override CardLocation GetResultLocationForCardPlay() => new(Owner, PileType.Hand, CardPilePosition.Bottom);
}
