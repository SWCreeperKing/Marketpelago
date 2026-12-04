using System.Reflection;
using HarmonyLib;
using Marketpelago.CopyPastas;

namespace Marketpelago.Patches;

[PatchAll]
public static class SavePatch
{
    public static string NewPath = "";

    [HarmonyPatch(typeof(SaveManager), "GetMapSaveFilePath"), HarmonyPrefix]
    public static bool Redirect(string mapId, ref string __result)
    {
        if (NewPath is "") return true;
        var id = (string)typeof(SaveManager)
                        .GetMethod("GetSafeMapIdForPath", BindingFlags.NonPublic | BindingFlags.Static)!
                        .Invoke(null, [mapId]);
        __result = Path.Combine(NewPath, id, "supermarket_save.json");
        return false;
    }

    [HarmonyPatch(typeof(SaveManager), "GetMapBackupDirectoryPath"), HarmonyPrefix]
    public static bool RedirectBackup(string mapId, ref string __result)
    {
        if (NewPath is "") return true;
        var id = (string)typeof(SaveManager)
                        .GetMethod("GetSafeMapIdForPath", BindingFlags.NonPublic | BindingFlags.Static)!
                        .Invoke(null, [mapId]);
        __result = Path.Combine(NewPath, id, "Backup");
        return false;
    }
}