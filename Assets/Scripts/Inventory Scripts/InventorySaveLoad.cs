using System.IO;
using UnityEngine;

public class InventorySaveLoad : MonoBehaviour
{
    public PlayerInventory inventory;
    public ItemDatabase database;
    public InventoryUI ui;

    string SavePath => Path.Combine(Application.persistentDataPath, "inventory.json");

    // ================= SAVE =================
    public void Save()
    {
        if (inventory == null)
        {
            Debug.LogError("Save failed: PlayerInventory not assigned.");
            return;
        }

        InventorySaveData data = new InventorySaveData();

        foreach (var slot in inventory.inventory)
        {
            if (slot.item == null) continue;

            data.itemNames.Add(slot.item.itemName);
            data.quantities.Add(slot.quantity);
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);

        Debug.Log("Inventory Saved Å® " + SavePath);
    }

    // ================= LOAD =================
    public void Load()
    {
        if (inventory == null || database == null)
        {
            Debug.LogError("Load failed: Missing references.");
            return;
        }

        if (!File.Exists(SavePath))
        {
            Debug.LogWarning("No save file found.");
            return;
        }

        string json = File.ReadAllText(SavePath);
        InventorySaveData data = JsonUtility.FromJson<InventorySaveData>(json);

        inventory.inventory.Clear();

        for (int i = 0; i < data.itemNames.Count; i++)
        {
            ItemData item = database.GetItemByName(data.itemNames[i]);

            if (item != null)
            {
                inventory.inventory.Add(new InventorySlot(item, data.quantities[i]));
            }
            else
            {
                Debug.LogWarning("Item missing in database: " + data.itemNames[i]);
            }
        }

        Debug.Log("Inventory Loaded");
        // After Debug.Log("Inventory Loaded");
        FindObjectOfType<InventoryUI>()?.SendMessage("RefreshUI");
        ui?.SendMessage("RefreshUI");

    }
}
