using System.Text.Json;
using System.Text.RegularExpressions;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using MegaCrit.Sts2.addons.mega_text;
using STS2RitsuLib.Keywords;

namespace DeepwokenSpire.Code.Patchs;

// 自定义关键词。

[HarmonyPatch]
internal static class CardKeywordsPatch
{
    private const string Source = "res://DeepwokenSpire/localization/zhs/card_keywords.json";
    private const string KeyPrefix = "DEEPWOKEN_SPIRE_KEYWORD_";

    private static readonly Dictionary<string, ModKeywordDefinition> Registered = new(StringComparer.OrdinalIgnoreCase);
    private static Lazy<Dictionary<string, int>> TipOrder = new(BuildTipOrder);

    internal static IReadOnlyList<ModKeywordDefinition> BottomKeywords { get; private set; } = [];

    private static readonly Regex ColoredTitle = new(
        @"\A\[color=(#[0-9a-fA-F]{6}(?:[0-9a-fA-F]{2})?)\]([\s\S]*)\[/color\]\z");
    private static readonly Regex ColorReference = new(@"\[color=([A-Za-z][A-Za-z0-9_]*)\]");

    internal static CardKeyword Get(string id) => Registered[id].CardKeywordValue;

    internal static bool Has(CardModel? card, string id) => card?.Keywords.Contains(Get(id)) == true;

    internal static IEnumerable<ModKeywordDefinition> VisibleBottomKeywords(CardModel card)
    {
        var local = card.GetKeywordsWithSources(KeywordSources.Local);
        return BottomKeywords.Where(keyword => local.Contains(keyword.CardKeywordValue));
    }

    internal static void Register() => RegisterFromJson(Godot.FileAccess.GetFileAsString(Source));

    internal static void RegisterFromJson(string json)
    {
        using var document = JsonDocument.Parse(json);
        var registry = ModKeywordRegistry.For(ModEntry.ModId);
        Registered.Clear();
        var bottomKeywords = new List<ModKeywordDefinition>();
        foreach (var property in document.RootElement.EnumerateObject())
        {
            if (!property.Name.StartsWith(KeyPrefix, StringComparison.Ordinal) ||
                !property.Name.EndsWith(".title", StringComparison.Ordinal)) continue;
            var id = property.Name[KeyPrefix.Length..^".title".Length];
            var keyword = registry.RegisterCardKeywordOwnedByLocNamespace(id);
            Registered.Add(id, keyword);
            if (property.Value.ValueKind == JsonValueKind.String &&
                ColoredTitle.IsMatch(property.Value.GetString()!))
                bottomKeywords.Add(keyword);
        }
        BottomKeywords = bottomKeywords;
        TipOrder = new(BuildTipOrder);
    }

    private static Dictionary<string, int> BuildTipOrder() => BottomKeywords
        .Select((keyword, index) =>
            (Id: HoverTipFactory.FromKeyword(keyword.CardKeywordValue).Id, Index: index))
        .ToDictionary(entry => entry.Id, entry => entry.Index);

    [HarmonyPostfix, HarmonyPatch(typeof(LocTable), nameof(LocTable.GetRawText))]
    private static void ResolveColorReferences(string key, ref string __result)
    {
        if (!__result.Contains("[color=", StringComparison.Ordinal) ||
            (key.StartsWith(KeyPrefix, StringComparison.Ordinal) && key.EndsWith(".title", StringComparison.Ordinal))) return;
        __result = ColorReference.Replace(__result, reference =>
        {
            if (!Registered.TryGetValue(reference.Groups[1].Value, out var keyword)) return reference.Value;
            var title = new LocString(keyword.TitleTable, keyword.TitleKey).GetRawText();
            var color = ColoredTitle.Match(title);
            return color.Success ? $"[color={color.Groups[1].Value}]" : reference.Value;
        });
    }

    [HarmonyPostfix, HarmonyPatch(typeof(CardModel), nameof(CardModel.HoverTips), MethodType.Getter)]
    private static void SortCardTips(CardModel __instance, ref IEnumerable<IHoverTip> __result)
    {
        var local = __instance.GetKeywordsWithSources(KeywordSources.Local);
        var current = __instance.Keywords;
        var hiddenTips = BottomKeywords
            .Where(keyword => current.Contains(keyword.CardKeywordValue) && !local.Contains(keyword.CardKeywordValue))
            .Select(keyword => HoverTipFactory.FromKeyword(keyword.CardKeywordValue).Id).ToHashSet();
        if (hiddenTips.Count > 0)
            __result = __result.Where(tip => !hiddenTips.Contains(tip.Id)).ToArray();
        if (__instance is not DeepwokenSpire.Code.Cards.Card) return;
        var order = TipOrder.Value;
        __result = __result.OrderBy(tip => order.GetValueOrDefault(tip.Id, order.Count)).ToArray();
    }

    [HarmonyPostfix, HarmonyPatch(typeof(NHoverTipSet), "Init")]
    private static void ApplyTitleColors(VFlowContainer ____textHoverTipContainer)
    {
        var titles = BottomKeywords.Select(keyword =>
            new LocString(keyword.TitleTable, keyword.TitleKey).GetFormattedText()).ToHashSet();
        foreach (var node in ____textHoverTipContainer.GetChildren())
        {
            var title = node.GetNodeOrNull<MegaLabel>("%Title");
            if (title is null || !titles.Contains(title.Text)) continue;
            var match = ColoredTitle.Match(title.Text);
            if (!match.Success) continue;
            title.AddThemeColorOverride("font_color", new Color(match.Groups[1].Value));
            title.SetTextAutoSize(match.Groups[2].Value);
        }
    }
}
