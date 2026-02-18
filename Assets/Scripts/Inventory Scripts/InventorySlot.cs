using System;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    public ItemData item;
    public int quantity;

    public InventorySlot(ItemData newItem, int amount)
    {
        item = newItem;
        quantity = amount;
    }
}