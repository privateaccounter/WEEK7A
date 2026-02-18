using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Database/Enemy Database")]
public class EnemyDatabase : ScriptableObject
{
    public List<EnemyData> enemies;
}
