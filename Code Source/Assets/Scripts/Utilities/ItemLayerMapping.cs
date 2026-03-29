using System.Collections.Generic;
using UnityEngine;

public static class ItemLayerMapping
{
    private static Dictionary<int, ItemType> _layerToItem;
    private static Dictionary<ItemType, int> _itemToLayer;
    private static bool _initialized;

    private static void Initialize()
    {
        if (_initialized) return;

        _layerToItem = new Dictionary<int, ItemType>
        {
            { LayerMask.NameToLayer("GoldBar"), ItemType.GoldBar },
            { LayerMask.NameToLayer("Ores"), ItemType.GoldenOres },
            { LayerMask.NameToLayer("Bottle"), ItemType.GlassBottle }
        };

        _itemToLayer = new Dictionary<ItemType, int>();
        foreach (var kvp in _layerToItem)
        {
            _itemToLayer[kvp.Value] = kvp.Key;
        }

        _initialized = true;
    }

    public static bool TryGetItemType(int layer, out ItemType itemType)
    {
        Initialize();
        return _layerToItem.TryGetValue(layer, out itemType);
    }

    public static bool TryGetItemType(GameObject obj, out ItemType itemType)
    {
        return TryGetItemType(obj.layer, out itemType);
    }

    public static bool TryGetLayer(ItemType itemType, out int layer)
    {
        Initialize();
        return _itemToLayer.TryGetValue(itemType, out layer);
    }

    public static bool IsPickupableItem(int layer)
    {
        Initialize();
        return _layerToItem.ContainsKey(layer);
    }

    public static bool IsPickupableItem(GameObject obj)
    {
        return IsPickupableItem(obj.layer);
    }
}
