using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "ScriptableObjects/Enemy")]
public class EnemyData : ScriptableObject
{
    public string enemyName;

    public int health;
    public int attackPower;
    public float speed;

    public EnemyWeakness weakness;
}
