using Archipelago.MultiClient.Net.Enums;
using CreepyUtil.Archipelago;
using CreepyUtil.Archipelago.ApClient;
using JetBrains.Annotations;
using Marketpelago.CopyPastas;
using Marketpelago.Patches;
using Newtonsoft.Json;
using UnityEngine;
using static Marketpelago.Archipelago.ItemHandler;
namespace Marketpelago.Archipelago;

public static class MarketClient
{
    public static Dictionary<string, string> ContainerItemMap = [];
    public static Dictionary<string, string> ItemIdToNameMap = [];
    public static ApClient Client = new(new TimeSpan(0, 1, 0));
    public static ApData Data = new();
    public static string GameUUID = "";

    public static bool UseMap2k = false;
    public static bool UseMap4k = false;
    public static bool UseMap9k = false;

    public static void Init()
    {
        if (File.Exists("ApConnection.json"))
        {
            Data = JsonConvert.DeserializeObject<ApData>(File.ReadAllText("ApConnection.json").Replace("\r", ""));
        }

        Client.OnConnectionLost += () => Core.Log.Error("Lost Connection to Ap");

        Client.OnConnectionEvent += _ =>
        {
            try
            {
                ItemsUnlocked.Clear();
                UseMap4k = (bool)Client.SlotData["map_4k"];
                UseMap2k = (bool)Client.SlotData["map_2k"];
                UseMap9k = (bool)Client.SlotData["map_9k"];
                
                GameUUID = (string)Client.SlotData["uuid"];
                Core.OverrideSaveFile($"{Directory.GetCurrentDirectory()}/Archipelago/{GameUUID}");
                CheckGoal();
            }
            catch (Exception e) { Core.Log.Error(e); }
        };

        Client.ItemHandlerInitialized += handler => { handler.OnItemReceived += (item, _) => HandleItem(item); };

        Client.OnConnectionErrorReceived += (e, _) => Core.Log.Error(e);
    }

    [CanBeNull]
    public static string[] TryConnect(string addressPort, string password, string slotName)
    {
        var addressSplit = addressPort.Split(':');

        if (addressSplit.Length != 2) return ["Address Field is incorrect"];
        if (!int.TryParse(addressSplit[1], out var port)) return ["Port is incorrect"];

        var login = new LoginInfo(port, slotName, addressSplit[0], password);

        return Client.TryConnect(login, "Supermarket Chaos", ItemsHandlingFlags.AllItems);
    }

    public static void SaveFile() => File.WriteAllText("ApConnection.json", JsonConvert.SerializeObject(Data));

    public static void Update()
    {
        try
        {
            if (Client is null) return;
            Client.UpdateConnection();

            if (!Client.IsConnected) return;
            if (!ItemPatch.RanInit) return;
            if (ItemPatch.PropObjects?.Length == 0) return;
            Client.UpdateItemHandler();

            if (!UpdateItems) return;
            Core.Log.Msg("Update Items!");
            foreach (var item in ItemPatch.PropObjects!)
            {
                try
                {
                    var id = item.LayoutId;
                    if (!ItemIdToNameMap.ContainsKey(id)) continue;
                    var container = ContainerItemMap[$"{id}-{Core.Scene}"];
                    var active = ItemsUnlocked.Contains(container);

                    foreach (var child in item.gameObject.GetChildren())
                    {
                        child.SetActive(active);
                    }
                    foreach (var renderer in item.gameObject.GetComponents<Renderer>())
                    {
                        renderer.enabled = active;
                    }
                    foreach (var collider in item.gameObject.GetComponents<Collider>())
                    {
                        collider.enabled = active;
                    }
                    
                    // item.gameObject.GetComponent<Renderer>()?.enabled = active;
                    // item.gameObject.GetComponent<MeshRenderer>()?.enabled = active;
                    // item.gameObject.GetComponent<Collider>()?.enabled = active;
                    // item.gameObject.GetComponent<MeshCollider>()?.enabled = active;
                    // item.gameObject.SetActive(active);
                }
                catch (Exception e) { Core.Log.Error(e); }
            }
            UpdateItems = false;
        }
        catch (Exception e) { Core.Log.Error(e); }
    }

    public static void SendLocation(string loc)
    {
        if (Client is null || !Client.IsConnected) return;
        if (!Client.IsMissingLocation(loc))
        {
            CheckGoal();
            return;
        }
        Client.SendLocation(loc);
        CheckGoal();
    }

    public static void CheckGoal()
    {
        if (Client is null) return;
        if (!Client.IsConnected) return;
        if (Client.MissingLocations.Any()) return;
        Client.TryGoal();
    }
}