using HarmonyLib;
using Marketpelago.Archipelago;
using Marketpelago.CopyPastas;

namespace Marketpelago.Patches;

[PatchAll]
public static class CompleteShelf
{
    [HarmonyPatch(typeof(DataManager), "RefreshShelfSlotGameInfoPresentation"), HarmonyPostfix]
    public static void Complete(DataManager __instance, ShelfSlot shelfSlot, object state)
    {
        if (!ItemPatch.RanInit) return;
        object[] args = [shelfSlot, null];
        var vis = __instance.CallPrivateMethod<bool>("TryGetShelfSlotDisplayPropId", args);
        var id = (string)args[1];
        if (!vis) return;
        var complete = state.GetPublicProperty<bool>("IsFilled");
        if (!complete) return;
        MarketClient.SendLocation(MarketClient.ItemIdToNameMap[id]);
    }
}