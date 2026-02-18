using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "ScriptableObjects/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    [TextArea] public string description;

    public ItemType type;

    public int value;
    public float weight;

    public ItemRarity rarity;

    public bool stackable = true;
    public int maxStack = 99;

    void OnValidate()
    {
        if (maxStack < 1)
            maxStack = 1;

        if (maxStack > 1)
            stackable = true;
    }

}
