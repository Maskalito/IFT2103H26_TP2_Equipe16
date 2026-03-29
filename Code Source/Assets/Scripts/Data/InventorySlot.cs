using UnityEngine;

[System.Serializable]
public struct InventorySlot
{
    public ItemType itemType;
    public int amount;
    public Sprite icon;

    public bool IsEmpty => amount <= 0;
    public int Value => Item.GetValue(itemType) * amount;

    public InventorySlot(ItemType type, int count = 1)
    {
        itemType = type;
        amount = count;
        icon = Resources.Load<Sprite>("Icons/" + type.ToString());
    }

    public static InventorySlot Empty => new InventorySlot { amount = 0 };
}
