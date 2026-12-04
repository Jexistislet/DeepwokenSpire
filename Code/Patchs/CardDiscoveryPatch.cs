using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CardLibrary;
using MegaCrit.Sts2.Core.Saves;

namespace DeepwokenSpire.Code.Patchs;

//卡牌图鉴全解锁，用于测试。

[HarmonyPatch(typeof(NCardLibrary), nameof(NCardLibrary.OnSubmenuOpened))]
internal static class CardDiscoveryPatch
{
    [HarmonyPrefix]
    private static void DiscoverCards()
    {
        var progress = SaveManager.Instance.Progress;
        var changed = false;
        foreach (var card in ModelDb.AllCards.OfType<DeepwokenSpire.Code.Cards.Card>())
            changed |= progress.MarkCardAsSeen(card.Id);
        if (changed)
            SaveManager.Instance.SaveProgressFile();
    }
}
