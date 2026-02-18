using TMPro;
using UnityEngine;

public class ItemEditorUI : MonoBehaviour
{
    public ItemDatabase database;

    [Header("Display")]
    public TMP_Text itemNameText;

    [Header("Input Fields")]
    public TMP_InputField valueField;
    public TMP_InputField weightField;
    public TMP_InputField stackField;
    public TMP_InputField descriptionField;

    [Header("Dropdown")]
    public TMP_Dropdown rarityDropdown;

    int index = 0;
    void Start()
    {
        SetupDropdown();
        Refresh();
    }

    //rarity dropdown
    void SetupDropdown()
    {
        if (rarityDropdown == null) return;

        rarityDropdown.ClearOptions();

        var names = System.Enum.GetNames(typeof(ItemRarity));
        rarityDropdown.AddOptions(new System.Collections.Generic.List<string>(names));
    }

    //catalogue
    public void NextItem()
    {
        if (database == null || database.items.Count == 0) return;

        index = (index + 1) % database.items.Count;
        Refresh();
    }

    //hey it worked last time, do it again
    void Refresh()
    {
        if (database == null || database.items.Count == 0) return;

        var item = database.items[index];
        if (item == null) return;

        itemNameText.text = item.itemName;

        valueField.text = item.value.ToString();
        weightField.text = item.weight.ToString();
        stackField.text = item.maxStack.ToString();
        descriptionField.text = item.description;

        rarityDropdown.value = (int)item.rarity;
    }

    //apply
    public void ApplyChanges()
    {
        if (database == null || database.items.Count == 0) return;

        var item = database.items[index];
        if (item == null) return;

        int.TryParse(valueField.text, out item.value);
        float.TryParse(weightField.text, out item.weight);
        int.TryParse(stackField.text, out item.maxStack);

        item.description = descriptionField.text;
        item.rarity = (ItemRarity)rarityDropdown.value;

        //DO NOT STACK UNLESS I WANT YOU TO.
        item.stackable = item.maxStack > 1;

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(item);
#endif

        Debug.Log("Item updated: " + item.itemName);
        ItemEvents.OnItemsChanged?.Invoke();
    }

    //save
    public void SaveAllItems()
    {
#if UNITY_EDITOR
        if (database == null) return;

        foreach (var item in database.items)
        {
            if (item == null) continue;
            UnityEditor.EditorUtility.SetDirty(item);
        }

        UnityEditor.AssetDatabase.SaveAssets();
        Debug.Log("All item changes saved to disk.");
#endif

        ItemEvents.OnItemsChanged?.Invoke();
    }

    //refresh *functions like a load
    public void ReloadCurrentItem()
    {
#if UNITY_EDITOR
        if (database == null || database.items.Count == 0) return;

        var item = database.items[index];
        if (item == null) return;

        string path = UnityEditor.AssetDatabase.GetAssetPath(item);
        UnityEditor.AssetDatabase.ImportAsset(path);
#endif

        Refresh();
        Debug.Log("Item reloaded from disk.");
    }
}
