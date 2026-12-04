using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace DeepwokenSpire.Code.Cards.AttunementCards.ShadowcastCards;

public abstract class EclipseKick : Shadowcast
{
    private const int BaseCost = 3;
    private const int BaseDamage = 10;
    private const int UpgradeDamage = 5;
    private const int ShadowCost = 50;

    protected EclipseKick() : base(BaseCost, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    public override string ArtworkPath => "Symbols/shadowcast.png";
    protected override LocString ShadowcastDescription
    {
        get
        {
            var description = new LocString("cards", $"{Id.Entry}.shadowcast");
            var display = DynamicVars.Damage.WasJustUpgraded ? UpgradeDisplay.UpgradePreview
                : IsUpgraded ? UpgradeDisplay.Upgraded : UpgradeDisplay.Normal;
            description.Add(new IfUpgradedVar(display));
            return description;
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BaseDamage, ValueProp.Move),
        new DynamicVar("ShadowCost", ShadowCost)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.Static(StaticHoverTip.Stun),
        HoverTipFactory.FromCard<EclipseKickFollowUp>(IsUpgraded)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var enhanced = await TryConsumeShadowcast(choiceContext, DynamicVars["ShadowCost"].IntValue);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);

        if (cardPlay.Target.IsAlive)
        {
            await CreatureCmd.Stun(cardPlay.Target);
        }

        if (enhanced && Owner.Creature.IsAlive && !CombatManager.Instance.IsOverOrEnding)
        {
            var followUp = CombatState!.CreateCard<EclipseKickFollowUp>(Owner);
            if (IsUpgraded)
            {
                followUp.UpgradeInternal();
                followUp.FinalizeUpgradeInternal();
            }

            CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(followUp, PileType.Hand, Owner));
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
    }
}
