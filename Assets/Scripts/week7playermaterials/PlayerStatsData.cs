using UnityEngine;

[CreateAssetMenu(menuName = "Stats/Player Stats Data")]
public class PlayerStatsData : ScriptableObject
{
    [Header("Maximum Values")]
    public float maxHealth = 100f;
    public float maxMana = 50f;

    [Header("Core Stats")]
    public float speed = 5f;
    public float attackPower = 10f;
}
