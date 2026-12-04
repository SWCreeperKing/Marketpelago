using Archipelago.MultiClient.Net.Models;

namespace Marketpelago.Archipelago;

public static class ItemHandler
{
    public static HashSet<string> ItemsUnlocked = [];
    public static bool UpdateItems;

    public static void HandleItem(ItemInfo item)
    {
        if (item.ItemName is "Empty Price Tags") return;
        ItemsUnlocked.Add(item.ItemName);
        UpdateItems = true;
    }
}