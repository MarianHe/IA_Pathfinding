using UnityEngine;

public class BackToPatrol : State
{
    [Header("Values")]
    private float enemyPosition;

    [Header("References")]
    private Enemy _enemy;
    private EnemyMovement _enemyMov;


    public BackToPatrol(Enemy enemy, EnemyMovement enemyMov)
    {
        _enemy = enemy;
        _enemyMov = enemyMov;
    }

    protected override void OnEnter()
    {
        Debug.Log("ENTER BackToPatrol.");
        GameManager.instance.ClearPath(_enemy);
        GameManager.instance.ReturnPatrol(_enemy);
        GameManager.instance.empty = false;
    }

    protected override void OnExit() 
    {
        Debug.Log("EXIT BackToPatrol.");
    }

    protected override void OnUpdate(float deltaTime)
    {
        _enemyMov.CheckPlayerVisibility();
        _enemyMov.FollowPath();


        if (!_enemyMov.seesPlayer)
        {
            enemyPosition = Vector3.Distance(_enemy.transform.position, _enemyMov.nodes[0].transform.position);

            if (enemyPosition < 200)
            {
                _enemy.fsm.SendInput(Enemy.Input_NothingClose);
            }
        }
        else
        {
            _enemy.fsm.SendInput(Enemy.Input_NearPlayer);
        }
            
    }
}