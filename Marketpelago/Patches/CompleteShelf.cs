using DBV2;
using HarmonyLib;
using Marketpelago.Archipelago;
using Marketpelago.CopyPastas;

namespace Marketpelago.Patches;

[PatchAll]
public static class CompleteShelf
{
    // [HarmonyPatch(typeof(ShelfSlot), "CompletePlacement"), HarmonyPostfix]
    // public static void Complete(ShelfSlot __instance, PropObject propObject, ShelfSlotLayoutEntryData entry,
    //     bool refreshGameInfoOnComplete)
    // {
    //     if (propObject is null || propObject.CurrentShelfSlot != __instance
    //                            || __instance.CallPrivateMethod<object>("FindPlacementRecord", propObject) is null
    //                            || !refreshGameInfoOnComplete) return;
    //
    //     if (!__instance.CallPrivateMethod<bool>("IsCorrectSectionPlacement", propObject, entry)) return;
    //     Core.Log.Msg(
    //         $"Complete Placement: [{MarketClient.ItemIdToNameMap[propObject.LayoutId]}] - [{propObject.LayoutId}]"
    //     );
    //     MarketClient.SendLocation(MarketClient.ItemIdToNameMap[propObject.LayoutId]);
    // }

    [HarmonyPatch(typeof(DataManager), "RefreshShelfSlotGameInfoPresentation"), HarmonyPostfix]
    public static void Complete(DataManager __instance, ShelfSlot shelfSlot, object state)
    {
        if (!ItemPatch.RanInit) return;
        // if (propObject is null || propObject.CurrentShelfSlot != __instance
        //                        || __instance.CallPrivateMethod<object>("FindPlacementRecord", propObject) is null
        //                        || !refreshGameInfoOnComplete) return;
        //
        // if (!__instance.CallPrivateMethod<bool>("IsCorrectSectionPlacement", propObject, entry)) return;
        object[] args = [shelfSlot, null];
        var vis = __instance.CallPrivateMethod<bool>("TryGetShelfSlotDisplayPropId", args);
        var id = (string)args[1];
        if (!vis) return;
        var complete = state.GetPublicProperty<bool>("IsFilled");
        if (!complete) return;
        Core.Log.Msg($"Send Complete [{MarketClient.ItemIdToNameMap[id]}]");
        MarketClient.SendLocation(MarketClient.ItemIdToNameMap[id]);
    }
}