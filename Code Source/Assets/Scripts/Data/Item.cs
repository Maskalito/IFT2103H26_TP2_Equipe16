using System.Collections.Generic;
using UnityEngine;

public enum ItemType
{
    GoldBar,
    GoldenOres,
    GlassBottle
}

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class Item : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public int amount;
    public ItemType itemType;
    public int value;

    private static readonly Dictionary<ItemType, int> ItemValues = new()
    {
        { ItemType.GoldBar, 1250 },
        { ItemType.GoldenOres, 100 },
        { ItemType.GlassBottle, 0 }
    };

    private static readonly Dictionary<ItemType, ThrowableProperties> ThrowableData = new()
    {
        { ItemType.GoldBar, new ThrowableProperties(3f, false, 0.6f) },
        { ItemType.GoldenOres, new ThrowableProperties(2f, false, 0.5f) },
        { ItemType.GlassBottle, new ThrowableProperties(0.5f, true, 1.2f) }
    };

    public static int GetValue(ItemType type)
    {
        if (GameManager.Instance?.gameConfig != null)
            return GameManager.Instance.gameConfig.GetItemValue(type);
        return ItemValues.TryGetValue(type, out int val) ? val : 0;
    }

    public static ThrowableProperties GetThrowableProperties(ItemType type)
    {
        if (GameManager.Instance?.gameConfig != null)
            return GameManager.Instance.gameConfig.GetThrowableProperties(type);
        return ThrowableData.TryGetValue(type, out var props) ? props : new ThrowableProperties(1f, false, 0.3f);
    }
}

public class ThrowableProperties
{
    public float Weight { get; }
    public float ForceMultiplier => 1f / Weight;
    public bool BreaksOnImpact { get; }
    public float ImpactNoiseLevel { get; }

    public ThrowableProperties(float weight, bool breaks, float noiseLevel)
    {
        Weight = weight;
        BreaksOnImpact = breaks;
        ImpactNoiseLevel = noiseLevel;
    }
}
