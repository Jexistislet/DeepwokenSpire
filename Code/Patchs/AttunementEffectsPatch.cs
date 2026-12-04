using DeepwokenSpire.Code.Cards.AttunementCards;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;

namespace DeepwokenSpire.Code.Patchs;

//混合属性。

[HarmonyPatch]
internal static class AttunementEffectsPatch
{
    private static readonly (string Keyword, DamageEffect Apply)[] AfterDamageEffects =
    [
        ("Shadowcast", Shadowcast.ApplyAfterDamage)
    ];

    private delegate Task DamageEffect(PlayerChoiceContext context, Creature? dealer,
        Creature target, CardModel card);

    [HarmonyPostfix, HarmonyPatch(typeof(Hook), nameof(Hook.AfterDamageGiven))]
    private static void AfterDamage(PlayerChoiceContext choiceContext, Creature? dealer,
        DamageResult results, Creature target, CardModel? cardSource, ref Task __result)
    {
        if (results.TotalDamage > 0 && cardSource is not null)
            __result = CompleteDamage(__result, choiceContext, dealer, target, cardSource);
    }

    private static async Task CompleteDamage(Task original, PlayerChoiceContext context,
        Creature? dealer, Creature target, CardModel card)
    {
        await original;
        var keywords = card.Keywords;
        foreach (var effect in AfterDamageEffects)
        {
            if (keywords.Contains(CardKeywordsPatch.Get(effect.Keyword)))
                await effect.Apply(context, dealer, target, card);
        }
    }
}
