using UnityEngine;

public class Hunt : State
{
    [Header("References")]
    private Enemy _enemy;
    private EnemyMovement _enemyMov;
    public Hunt(Enemy enemy, EnemyMovement enemyMov)
    {
        _enemy = enemy;
        _enemyMov = enemyMov;
    }

    protected override void OnEnter()
    {
        Debug.Log("ENTER HUNT.");
        GameManager.instance.ClearPath(_enemy);
    }

    protected override void OnExit() 
    {
        Debug.Log("EXIT HUNT.");
    }

    protected override void OnUpdate(float deltaTime)
    {
        _enemyMov.CheckPlayerVisibility();

        if (_enemyMov.seesPlayer)
        {
            _enemyMov.MoveToPlayer();
        }   
        else
        {
            _enemy.fsm.SendInput(Enemy.Input_ReturnP);
        }

    }
}