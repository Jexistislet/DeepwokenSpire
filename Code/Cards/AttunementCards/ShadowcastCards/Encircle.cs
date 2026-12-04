using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class Encircle : Shadowcast
{
    private const int BaseCost = 3;
    private const int BaseDamage = 10;
    private const int UpgradeDamage = 5;
    private const int ShadowCost = 40;
    private const int BaseCostReduction = 1;
    private const int UpgradeCostReduction = 1;

    protected Encircle() : base(BaseCost, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";
    protected override LocString ShadowcastDescription => new("cards", $"{Id.Entry}.shadowcast");

    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BaseDamage, ValueProp.Move),
        new DynamicVar("ShadowCost", ShadowCost),
        new DynamicVar("CostReduction", BaseCostReduction)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } state) return;
        await TryConsumeShadowcast(choiceContext, DynamicVars["ShadowCost"].IntValue);

        var stolenBlock = 0;
        foreach (var enemy in state.GetOpponentsOf(Owner.Creature).Where(enemy => enemy.IsAlive).ToArray())
        {
            var originalBlock = enemy.Block;
            await CreatureCmd.LoseBlock(choiceContext, enemy, originalBlock, Owner.Creature);
            stolenBlock += Math.Max(0, originalBlock - enemy.Block);
        }

        if (stolenBlock > 0)
        {
            await CreatureCmd.GainBlock(Owner.Creature, stolenBlock, ValueProp.Unpowered, cardPlay);
        }

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(state)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
        DynamicVars["CostReduction"].UpgradeValueBy(UpgradeCostReduction);
    }

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (!ReferenceEquals(card, this) || GetShadowcast() < DynamicVars["ShadowCost"].IntValue) return false;
        modifiedCost = Math.Max(0, originalCost - DynamicVars["CostReduction"].IntValue);
        return modifiedCost != originalCost;
    }
}
