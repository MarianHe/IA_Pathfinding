using System.Collections.Generic;
using UnityEngine;

public class EnemiesObs : MonoBehaviour
{
    private List<EnemyMovement> enemies = new List<EnemyMovement>();
    public void RegisterEnemy(EnemyMovement enemy)
    {
        if (!enemies.Contains(enemy))
        {
            enemies.Add(enemy);
        }
    }

    public void NotifyEnemies(EnemyMovement triggeringEnemy, Pf_Node lastSeenNode)
    {  
        foreach (var enemy in enemies)
        {
            if (enemy != triggeringEnemy) 
            {
                enemy.EnterChaseMode(lastSeenNode);
            }
        }
    }
}
