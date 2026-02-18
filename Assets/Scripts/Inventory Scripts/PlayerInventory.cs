using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<InventorySlot> inventory = new();

    public void AddItem(ItemData item, int amount = 1)
    {
        if (item == null) return;

        // ===== Handle stackable items =====
        if (item.stackable)
        {
            // First pass: fill existing stacks
            foreach (var slot in inventory)
            {
                if (slot.item == item && slot.quantity < item.maxStack)
                {
                    int spaceLeft = item.maxStack - slot.quantity;
                    int toAdd = Mathf.Min(spaceLeft, amount);

                    slot.quantity += toAdd;
                    amount -= toAdd;

                    if (amount <= 0)
                        return;
                }
            }

            // Second pass: create new stacks for remaining amount
            while (amount > 0)
            {
                int toAdd = Mathf.Min(item.maxStack, amount);
                inventory.Add(new InventorySlot(item, toAdd));
                amount -= toAdd;
            }

            return;
        }

        // ===== Non-stackable items =====
        for (int i = 0; i < amount; i++)
        {
            inventory.Add(new InventorySlot(item, 1));
        }
    }


    public void RemoveItem(ItemData item, int amount = 1)
    {
        for (int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i].item == item)
            {
                inventory[i].quantity -= amount;

                if (inventory[i].quantity <= 0)
                    inventory.RemoveAt(i);

                return;
            }
        }
    }
}