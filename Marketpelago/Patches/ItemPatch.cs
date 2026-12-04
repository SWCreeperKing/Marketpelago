using HarmonyLib;
using Marketpelago.Archipelago;
using Marketpelago.CopyPastas;
using Object = UnityEngine.Object;

namespace Marketpelago.Patches;

[PatchAll]
public static class ItemPatch
{
    // public static ShelfSection[] Sections = [ShelfSection.Null];
    // public static ShelfSection[] Sections = [ShelfSection.V2Snack];
    // public static string[] Sections = ["PaperTowel_b8o0yi"];
    public static bool RanInit = false;
    private static PropObject[] ActivePropObjects = [];

    public static PropObject[] PropObjects => RanInit ? ActivePropObjects : [];

    [HarmonyPatch(typeof(SuperMarketSceneManager), "AfterInit"), HarmonyPostfix]
    public static void ModItems()
    {
        // return;
        ActivePropObjects = [.. Object.FindObjectsOfType<PropObject>().Where(p => p.gameObject.activeSelf)];
        // Core.Log.Msg($"There are [{ActivePropObjects.Length}] Objects ({ActivePropObjects[0].ShelfSection})");

        // foreach (var g in ActivePropObjects.GroupBy(s => s.ShelfSection))
        // if (!Directory.Exists("GameData")) Directory.CreateDirectory("GameData");
        // File.WriteAllLines(
        //     $"GameData/{Core.Scene}.txt",
        //     ActivePropObjects.GroupBy(s => s.LayoutId).Select(g => g.First())
        //                      .Select(id => $"{InventoryView.GetPropLabel(id)}\t{id.LayoutId}")
        // );
        // foreach (var g in )
        // {
        //     Core.Log.Msg($"Section: [{InventoryView.GetPropLabel(g.First())}]:[{g.Count()}]");
        // }
        // foreach (var obj in ActivePropObjects)
        // {
            // obj.gameObject.SetActive(Sections.Contains(obj.LayoutId));
            // var active = Sections.Contains(obj.ShelfSection);
            // foreach (var child in obj.gameObject.GetChildren()) { child.SetActive(active); }
            // obj.GetComponent<MeshCollider>()?.enabled = active;
        // }
        RanInit = true;
        ItemHandler.UpdateItems = true;
    }

    [HarmonyPatch(typeof(ShelfSlot), "CompletePlacement"), HarmonyPrefix]
    public static void Validate(ShelfSlot __instance, PropObject propObject,
        ShelfSlotLayoutEntryData entry,
        bool refreshGameInfoOnComplete)
    {
        // Player.layout
        // ShelfSlotLayoutData.
        // var correct1 = __instance.CallPrivateMethod<bool>("IsCorrectSectionPlacement", propObject, entry);
        // var section = typeof(DataManager).GetMethod("GetPropSection", BindingFlags.Static | BindingFlags.NonPublic)?.Invoke(null, [propObject, entry]);
        // Core.Log.Msg($"type: [{propObject.ShelfSection}] correct1: [{correct1}] section: [{section}]");
    }
}