using HarmonyLib;
using Marketpelago.Archipelago;
using Marketpelago.CopyPastas;
using Object = UnityEngine.Object;

namespace Marketpelago.Patches;

[PatchAll]
public static class ItemPatch
{
    public static bool RanInit = false;
    private static PropObject[] ActivePropObjects = [];

    public static PropObject[] PropObjects => RanInit ? ActivePropObjects : [];

    [HarmonyPatch(typeof(SuperMarketSceneManager), "AfterInit"), HarmonyPostfix]
    public static void ModItems()
    {
        ActivePropObjects = [.. Object.FindObjectsOfType<PropObject>().Where(p => p.gameObject.activeSelf)];
        RanInit = true;
        ItemHandler.UpdateItems = true;
    }
}