using System.Reflection;
using DeepwokenSpire.Code.Cards.OathCards;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace DeepwokenSpire.Code.Patchs;

// 隐藏誓言卡牌的永恒、固有、保留。

internal static class OathCardDisplayPatch
{
    private static readonly CardKeyword[] HiddenKeywords =
        [CardKeyword.Eternal, CardKeyword.Innate, CardKeyword.Retain];
    private static readonly Lazy<HashSet<string>> HiddenTipIds = new(() =>
        HiddenKeywords.Select(keyword => HoverTipFactory.FromKeyword(keyword).Id).ToHashSet());
    private static readonly Func<CardKeyword, string> KeywordText = AccessTools.MethodDelegate<Func<CardKeyword, string>>(
        AccessTools.Method("MegaCrit.Sts2.Core.Entities.Cards.CardKeywordExtensions:GetCardText"));

    [HarmonyPatch]
    private static class DescriptionPatch
    {
        [HarmonyPostfix]
        private static void HideOathRules(CardModel __instance, ref string __result)
        {
            if (__instance is not Oath) return;
            var hidden = HiddenKeywords.Select(KeywordText).ToHashSet();
            __result = string.Join('\n', __result.Split('\n').Where(line => !hidden.Contains(line)));
        }

        private static MethodBase TargetMethod() => AccessTools.GetDeclaredMethods(typeof(CardModel))
            .Single(method => method.Name == "GetDescriptionForPile" && method.GetParameters().Length == 3);
    }

    [HarmonyPatch(typeof(CardModel), nameof(CardModel.HoverTips), MethodType.Getter)]
    private static class HoverTipsPatch
    {
        [HarmonyPostfix]
        private static void HideOathRuleTips(CardModel __instance, ref IEnumerable<IHoverTip> __result)
        {
            if (__instance is not Oath) return;
            var hiddenIds = HiddenTipIds.Value;
            __result = __result.Where(tip => !hiddenIds.Contains(tip.Id)).ToArray();
        }
    }
}
