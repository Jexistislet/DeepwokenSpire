using DeepwokenSpire.Code.Patchs;
using DeepwokenSpire.Code.Powers.ShadowcastPowers;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace DeepwokenSpire.Code.Cards.AttunementCards;

public abstract class Shadowcast : Card
{
    protected Shadowcast(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target)
    {
    }

    public override Color BackgroundColor => new("504B76");

    protected virtual LocString? ShadowcastDescription => null;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        .. base.CanonicalKeywords,
        CardKeywordsPatch.Get("Shadowcast")
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get
        {
            foreach (var tip in base.AdditionalHoverTips)
            {
                yield return tip;
            }

            if (ShadowcastDescription is not { } description)
            {
                yield break;
            }

            yield return CreatePowerTip<ShadowcastPower>(description);
        }
    }

    internal static Task ApplyAfterDamage(PlayerChoiceContext context, Creature? dealer,
        Creature target, CardModel card)
    {
        if (card.Owner?.Creature is not { IsAlive: true } owner || dealer != owner)
            return Task.CompletedTask;

        var amount = target.GetPowerAmount<WeakPower>();
        return amount > 0
            ? PowerCmd.Apply<ShadowcastPower>(context, owner, amount, owner, card)
            : Task.CompletedTask;
    }

    protected int GetShadowcast() => Owner.Creature.GetPowerAmount<ShadowcastPower>();

    protected async Task<bool> TryConsumeShadowcast(PlayerChoiceContext choiceContext, int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        var shadow = Owner.Creature.GetPower<ShadowcastPower>();
        if (shadow is null || shadow.Amount < amount)
            return false;

        await PowerCmd.ModifyAmount(choiceContext, shadow, -amount, null, this);
        return true;
    }

    protected static int CalculateShadowcastSteps(int shadow, int shadowPerStep, int maxSteps) =>
        Math.Min(Math.Max(0, shadow) / shadowPerStep, maxSteps);
}
