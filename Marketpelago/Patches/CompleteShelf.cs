using HarmonyLib;
using Marketpelago.Archipelago;
using Marketpelago.CopyPastas;

namespace Marketpelago.Patches;

[PatchAll]
public static class CompleteShelf
{
    [HarmonyPatch(typeof(ShelfSlot), "CompletePlacement"), HarmonyPostfix]
    public static void ShelfComplete(ShelfSlot __instance, PropObject propObject, ShelfSlotLayoutEntryData entry,
        bool refreshGameInfoOnComplete)
    { 
        if (!ItemPatch.RanInit) return;
        var complete = __instance.CallPrivateMethod<bool>("IsCorrectSectionPlacement", [propObject, entry]);
        if (!complete) return;
        var state = global::Core.DATA.CallPrivateMethod<object>("CreateShelfSlotGameInfoState", __instance);
        if (!state.GetPublicProperty<bool>("IsFilled")) return;
        Core.Log.Msg($"Send Complete [{MarketClient.ItemIdToNameMap[propObject.LayoutId]}]");
        MarketClient.SendLocation(MarketClient.ItemIdToNameMap[propObject.LayoutId]);
    }
}