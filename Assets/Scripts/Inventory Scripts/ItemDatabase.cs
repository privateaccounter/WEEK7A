using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public List<ItemData> items = new();

    public ItemData GetItemByName(string name)
    {
        return items.Find(i => i.itemName == name);
    }
}