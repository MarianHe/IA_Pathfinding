using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Patrol : State
{
    [Header("References")]
    Enemy _enemy;
    EnemyMovement _enemyMov;
    public Patrol(Enemy enemy, EnemyMovement enemyMov)
    {
        _enemy = enemy;
        _enemyMov = enemyMov;
    }

    protected override void OnEnter()
    {
        Debug.Log("ENTER PATROL");
        _enemyMov.lastSeenNode = null;
        _enemyMov.currentNode = null;
        _enemyMov.currentNodeIndex = 0;
        GameManager.instance.ClearPath(_enemy);
    }

    protected override void OnExit()
    {
        Debug.Log("EXIT PATROL");
    }

    protected override void OnUpdate(float deltaTime)
    {
        _enemyMov.CheckPlayerVisibility();

        if (_enemyMov.seesPlayer)
        {
            _enemy.fsm.SendInput(Enemy.Input_NearPlayer);
        }
        else
        {
            _enemyMov.MoveAlongNodes();
        }
    }
}
