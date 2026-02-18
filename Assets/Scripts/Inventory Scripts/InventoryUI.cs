using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public PlayerInventory inventory;
    public ItemDatabase database;

    [Header("UI Text")]
    public TMP_Text selectedItemText;
    public TMP_Text inventoryText;

    int selectedDatabaseIndex = 0;
    int selectedInventoryIndex = 0;

    void Start()
    {
        RefreshUI();
    }

    //catalogue
    public void NextItem()
    {
        Debug.Log("NextItem pressed. Count = " + database.items.Count);

        selectedDatabaseIndex = (selectedDatabaseIndex + 1) % database.items.Count;
        RefreshUI();
    }


    //generate item
    public void AddSelectedItem()
    {
        inventory.AddItem(database.items[selectedDatabaseIndex]);
        RefreshUI();
    }

    //delete item
    public void RemoveSelectedItem()
    {
        if (inventory.inventory.Count == 0) return;

        inventory.RemoveItem(inventory.inventory[selectedInventoryIndex].item);
        selectedInventoryIndex = Mathf.Clamp(selectedInventoryIndex, 0, inventory.inventory.Count - 1);

        RefreshUI();
    }

    //inventory slot
    public void NextInventorySlot()
    {
        if (inventory.inventory.Count == 0) return;

        selectedInventoryIndex = (selectedInventoryIndex + 1) % inventory.inventory.Count;
        RefreshUI();
    }

    //please update
    void RefreshUI()
    {
        if (selectedItemText == null || inventoryText == null || database == null || inventory == null)
        {
            Debug.LogWarning("InventoryUI not wired.");
            return;
        }

        if (database.items.Count == 0)
        {
            selectedItemText.text = "Selected Item: NONE";
            inventoryText.text = "INVENTORY:\n(empty)";
            return;
        }

        selectedDatabaseIndex = Mathf.Clamp(selectedDatabaseIndex, 0, database.items.Count - 1);

        ItemData currentItem = database.items[selectedDatabaseIndex];

    
        if (currentItem == null)
        {
            selectedItemText.text = "Selected Item: INVALID";
        }
        else
        {
            selectedItemText.text = "Selected Item: " + currentItem.itemName;
        }

        //display
        inventoryText.text = "INVENTORY:\n";

        if (inventory.inventory.Count == 0)
        {
            inventoryText.text += "(empty)";
            return;
        }

        for (int i = 0; i < inventory.inventory.Count; i++)
        {
            var slot = inventory.inventory[i];
            if (slot.item == null) continue;

            string marker = (i == selectedInventoryIndex) ? "> " : "  ";
            inventoryText.text += marker + slot.item.itemName + " x" + slot.quantity + "\n";
        }
    }
    void OnEnable()
    {
        ItemEvents.OnItemsChanged += RefreshUI;
    }

    void OnDisable()
    {
        ItemEvents.OnItemsChanged -= RefreshUI;
    }


}