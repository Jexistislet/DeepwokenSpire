using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using STS2RitsuLib.Content;
using ModCard = DeepwokenSpire.Code.Cards.Card;

namespace DeepwokenSpire.Code.Patchs;

// 卡牌共用本地化描述。

[HarmonyPatch]
internal static class CardLocalizationFallbackPatch
{
    private static readonly AccessTools.FieldRef<LocTable, string> TableName =
        AccessTools.FieldRefAccess<LocTable, string>("_name");
    private static readonly AccessTools.FieldRef<LocTable, LocTable?> Fallback =
        AccessTools.FieldRefAccess<LocTable, LocTable?>("_fallback");
    private static readonly AccessTools.FieldRef<LocTable, Dictionary<string, string>> Translations =
        AccessTools.FieldRefAccess<LocTable, Dictionary<string, string>>("_translations");
    private static readonly Lazy<Dictionary<string, string[]>> Sources = new(BuildSources);

    [HarmonyTargetMethods]
    private static IEnumerable<System.Reflection.MethodBase> TargetMethods() =>
    [
        AccessTools.Method(typeof(LocTable), nameof(LocTable.GetRawText)),
        AccessTools.Method(typeof(LocTable), nameof(LocTable.GetLocString)),
        AccessTools.Method(typeof(LocTable), nameof(LocTable.HasEntry))
    ];

    [HarmonyPrefix]
    private static void Resolve(LocTable __instance, ref string key)
    {
        if (TableName(__instance) != "cards") return;
        var separator = key.IndexOf('.');
        if (separator < 0 || !Sources.Value.TryGetValue(key[..separator], out var sources)) return;
        if (HasExactEntry(__instance, key)) return;
        var suffix = key[separator..];
        foreach (var source in sources)
        {
            var candidate = source + suffix;
            if (!HasExactEntry(__instance, candidate)) continue;
            key = candidate;
            return;
        }
    }

    private static Dictionary<string, string[]> BuildSources()
    {
        var sources = new Dictionary<string, string[]>(StringComparer.Ordinal);
        foreach (var type in typeof(ModCard).Assembly.GetTypes()
                     .Where(type => !type.IsAbstract && typeof(ModCard).IsAssignableFrom(type)))
        {
            var parents = new List<string>();
            for (var parent = type.BaseType; parent != null && parent != typeof(ModCard); parent = parent.BaseType)
            {
                parents.Add(ModContentRegistry.GetFixedPublicEntry(ModEntry.ModId, parent));
            }
            var entry = ModContentRegistry.GetFixedPublicEntry(ModEntry.ModId, type);
            sources[entry] = parents.ToArray();
            sources[ModContentRegistry.NormalizePublicStem(type.Name)] = [entry, .. parents];
        }
        return sources;
    }

    private static bool HasExactEntry(LocTable table, string key) =>
        Translations(table).ContainsKey(key) || (Fallback(table) is { } fallback && HasExactEntry(fallback, key));
}
