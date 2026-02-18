using TMPro;
using UnityEngine;

public class EnemyEditorUI : MonoBehaviour
{
    public EnemyDatabase database;

    [Header("Display")]
    public TMP_Text enemyNameText;

    [Header("Input Fields")]
    public TMP_InputField healthField;
    public TMP_InputField attackField;
    public TMP_InputField speedField;

    [Header("Dropdown")]
    public TMP_Dropdown weaknessDropdown;

    int index = 0;

    void Start()
    {
        SetupDropdown();
        Refresh();
    }

    //dmg type dropdown
    void SetupDropdown()
    {
        weaknessDropdown.ClearOptions();

        var names = System.Enum.GetNames(typeof(EnemyWeakness));
        weaknessDropdown.AddOptions(new System.Collections.Generic.List<string>(names));
    }

    //next
    public void NextEnemy()
    {
        if (database.enemies.Count == 0) return;

        index = (index + 1) % database.enemies.Count;
        Refresh();
    }

    //IT JUST WORKS!!!
    void Refresh()
    {
        if (database == null || database.enemies.Count == 0) return;

        var enemy = database.enemies[index];
        if (enemy == null) return;

        enemyNameText.text = enemy.enemyName;

        healthField.text = enemy.health.ToString();
        attackField.text = enemy.attackPower.ToString();
        speedField.text = enemy.speed.ToString();

        weaknessDropdown.value = (int)enemy.weakness;
    }

    // APPLY
    public void ApplyChanges()
    {
        var enemy = database.enemies[index];
        if (enemy == null) return;

        int.TryParse(healthField.text, out enemy.health);
        int.TryParse(attackField.text, out enemy.attackPower);
        float.TryParse(speedField.text, out enemy.speed);

        enemy.weakness = (EnemyWeakness)weaknessDropdown.value;

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(enemy);
#endif

        Debug.Log("Enemy updated: " + enemy.enemyName);
    }

    // save
    public void SaveAllEnemies()
    {
#if UNITY_EDITOR
        foreach (var enemy in database.enemies)
        {
            if (enemy == null) continue;
            UnityEditor.EditorUtility.SetDirty(enemy);
        }

        UnityEditor.AssetDatabase.SaveAssets();
        Debug.Log("All enemy changes saved.");
#endif
    }

    // reload!
    public void ReloadCurrentEnemy()
    {
#if UNITY_EDITOR
        var enemy = database.enemies[index];
        if (enemy == null) return;

        string path = UnityEditor.AssetDatabase.GetAssetPath(enemy);
        UnityEditor.AssetDatabase.ImportAsset(path);
#endif

        Refresh();
        Debug.Log("Enemy reloaded from disk.");
    }
}
