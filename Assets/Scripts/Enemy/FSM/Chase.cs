using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chase : State
{
    [Header("References")]
    private Enemy _enemy;
    private EnemyMovement _enemyMov;
    private Pf_Node nodeChange;
    public Chase(Enemy enemy, EnemyMovement enemyMov)
    {
        _enemy = enemy;
        _enemyMov = enemyMov;
    }

    protected override void OnEnter()
    {
        Debug.Log("ENTER PRSUIT.");
        GameManager.instance.ClearPath(_enemy);
        nodeChange = _enemyMov.lastSeenNode;
    }

    protected override void OnExit()
    {
        Debug.Log("EXIT PRSUIT.");
    }

    protected override void OnUpdate(float deltaTime)
    {
        _enemyMov.CheckPlayerVisibility();

        if (nodeChange != _enemyMov.lastSeenNode)
        {
            GameManager.instance.ClearPath(_enemy);
            nodeChange = _enemyMov.lastSeenNode;            
        }


        if (_enemyMov.seesPlayer)
        {
            _enemy.fsm.SendInput(Enemy.Input_NearPlayer);
        }
        else
        {
            if (Vector3.Distance(_enemy.transform.position, _enemyMov.lastSeenNode.transform.position) < 100f)
            {
                _enemy.fsm.SendInput(Enemy.Input_ReturnP);
            }
            else
            {
                GameManager.instance.PlayerFound(_enemy);
                _enemyMov.FollowPath();
            }

        }        
    }
}
