using Marketpelago.Archipelago;
using Marketpelago.CopyPastas;
using Marketpelago.Patches;
using MelonLoader;
using UnityEngine;
using UnityEngine.SceneManagement;

[assembly: MelonInfo(typeof(Marketpelago.Core), "Marketpelago", "0.1.0", "SW_CreeperKing", null)]
[assembly: MelonGame("BunnyHopHome", "Supermarket Chaos")]

namespace Marketpelago;

public class Core : MelonMod
{
    // player data: CommonData -> UserData
    // money grant from userdata ->TryGrantCorrectPlacementGold
    public const string DataFolder = "Mods/SW_CreeperKing.Marketpelago/Data";
    public static APGui APGui = new();
    public static MelonLogger.Instance Log;
    public static string Scene;

    public override void OnInitializeMelon()
    {
        Log = LoggerInstance;

        HarmonySetup.Init(MelonAssembly.Assembly, HarmonyInstance);

        MarketClient.ItemIdToNameMap = File.ReadAllLines($"{DataFolder}/itemmap.txt").Select(line => line.Split('|'))
                                           .ToDictionary(arr => arr[1], arr => arr[0]);

        MarketClient.ContainerItemMap = File.ReadAllLines($"{DataFolder}/containerData.txt").SelectMany(line =>
            {
                var split = line.Split('|');
                return split[1].Split(',').Select(s => (string[])[s, split[0]]);
            }
        ).ToDictionary(arr => arr[0], arr => arr[1]);

        MarketClient.Init();

        Log.Msg("Initialized.");
    }

    public override void OnGUI()
    {
        if (Scene is not "Lobby") return;
        APGui.Render();
    }

    private GameObject MenuObj4k;
    private GameObject MenuObj2k;
    private GameObject MenuObj9k;

    public override void OnUpdate()
    {
        KeyRegistry.Update();
        MarketClient.Update();

        try
        {
            GameObject.Find("Canvas/PauseView/Content/GameObject/System View/Scroll View/Viewport/Content/Delete/")
                      .SetActive(false);
        }
        catch { }
        try
        {
            GameObject.Find("Canvas/PauseView/Content/GameObject/System View/Scroll View/Viewport/Content/ReScratter/")
                      .SetActive(false);
        }
        catch { }

        if (Scene is not "Lobby" || !MarketClient.Client.IsConnected) return;
        if (MenuObj4k is not null) return;
        try
        {
            MenuObj4k = GameObject.Find("Canvas/Data View/Content/Content/DataSlot");
            if (MenuObj4k is null) return;

            MenuObj2k = GameObject.Find("Canvas/Data View/Content/Content/DataSlot (1)");
            MenuObj9k = GameObject.Find("Canvas/Data View/Content/Content/DataSlot (2)");

            MenuObj4k.SetActive(MarketClient.UseMap4k);
            MenuObj2k.SetActive(MarketClient.UseMap2k);
            MenuObj9k.SetActive(MarketClient.UseMap9k);
        }
        catch { Log.Error("Failed to hide objs"); }
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        Scene = sceneName;
        ItemPatch.RanInit = false;
        MenuObj4k = null;
        MenuObj2k = null;
        MenuObj9k = null;
    }

    public static void OverrideSaveFile(string path = "")
    {
        SavePatch.NewPath = path;
        SceneManager.LoadScene("Lobby");
    }
}