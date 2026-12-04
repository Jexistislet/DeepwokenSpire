using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.UI;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Screens.CardLibrary;
using ModCard = DeepwokenSpire.Code.Cards.Card;

namespace DeepwokenSpire.Code.Patchs;

//卡牌图鉴排序。

[HarmonyPatch(typeof(NCardGrid), nameof(NCardGrid.SetCards), new[]
{
    typeof(IReadOnlyList<CardModel>), typeof(PileType),
    typeof(List<SortingOrders>), typeof(Task)
})]
internal static class CardLibrarySortPatch
{
    private static readonly string[] SortOrder =
    [
        "TestCard",
        "Strike",
        "Defend",
        "OathCards/Contractor",
        "WeaponCards",
        "AttunementCards/ShadowcastCards",
        "TalentCards"
    ];

    private static readonly string CardNamespace = typeof(ModCard).Namespace!;
    private static readonly Lazy<Dictionary<Type, (int Priority, string Series)>> SortKeys = new(() =>
        typeof(ModCard).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && typeof(ModCard).IsAssignableFrom(type))
            .ToDictionary(type => type, type => ResolveOrder(type, SortOrder)));
    private static readonly SortingOrders[] DefaultOrder =
        [SortingOrders.RarityAscending, SortingOrders.TypeAscending, SortingOrders.CostAscending, SortingOrders.AlphabetAscending];
    private static readonly Func<NCardGrid, Dictionary<SortingOrders, Func<CardModel, CardModel, int>>> GetSortingAlgorithms =
        AccessTools.MethodDelegate<Func<NCardGrid, Dictionary<SortingOrders, Func<CardModel, CardModel, int>>>>(
            AccessTools.PropertyGetter(typeof(NCardGrid), "SortingAlgorithms"));

    [HarmonyPrefix]
    private static void Sort(NCardGrid __instance, ref IReadOnlyList<CardModel> cardsToDisplay,
        ref List<SortingOrders> sortingPriority)
    {
        if (__instance is not NCardLibraryGrid || !sortingPriority.SequenceEqual(DefaultOrder)) return;
        if (!cardsToDisplay.Any(card => card is ModCard)) return;

        var cards = cardsToDisplay.ToArray();
        var algorithms = GetSortingAlgorithms(__instance);
        Array.Sort(cards, (a, b) =>
        {
            foreach (var order in DefaultOrder)
            {
                var comparison = algorithms[order](a, b);
                if (comparison != 0) return comparison;
            }
            return a.Id.CompareTo(b.Id);
        });
        using var grouped = cards.OfType<ModCard>()
            .OrderBy(card => GetKey(card).Priority)
            .ThenBy(card => GetKey(card).Series, StringComparer.Ordinal)
            .GetEnumerator();
        for (var i = 0; i < cards.Length; i++)
        {
            if (cards[i] is not ModCard) continue;
            grouped.MoveNext();
            cards[i] = grouped.Current;
        }
        cardsToDisplay = cards;
        sortingPriority = [SortingOrders.Ascending];
    }

    private static string NormalizePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "";
        path = string.Join('/', path.Replace('\\', '/').Split('/',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        if (path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)) path = path[..^3];
        if (path.StartsWith("Cards/", StringComparison.OrdinalIgnoreCase)) path = path[6..];
        return path;
    }

    private static (int Priority, string Series) ResolveOrder(Type cardType, IReadOnlyList<string> order)
    {
        var paths = new List<string>();
        for (var type = cardType; type != null && type != typeof(ModCard); type = type.BaseType)
        {
            if (type.Namespace == CardNamespace)
                paths.Add(type.Name);
            else if (type.Namespace?.StartsWith(CardNamespace + ".", StringComparison.Ordinal) == true)
                paths.Add(type.Namespace[(CardNamespace.Length + 1)..].Replace('.', '/') + "/" + type.Name);
        }
        for (var i = 0; i < order.Count; i++)
        {
            var rule = NormalizePath(order[i]);
            if (rule.Length == 0) continue;
            foreach (var path in paths)
            {
                if (path.Equals(rule, StringComparison.OrdinalIgnoreCase)) return (i, "");
                if (!path.StartsWith(rule + "/", StringComparison.OrdinalIgnoreCase)) continue;
                var relative = path[(rule.Length + 1)..];
                var separator = relative.LastIndexOf('/');
                return (i, separator < 0 ? "" : relative[..separator]);
            }
        }
        return (order.Count, "");
    }

    private static (int Priority, string Series) GetKey(ModCard card) =>
        SortKeys.Value.TryGetValue(card.GetType(), out var key) ? key : (SortOrder.Length, "");
}
