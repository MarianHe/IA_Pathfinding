using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("References")]
    public Patrol patrolState;
    public Hunt huntState;
    public BackToPatrol backState;
    public Chase chaseState;
    public FSM fsm;
    public EnemyMovement enemyMovement;
    public Pf_Node lastSeenNode;

    [Header("Consts")]
    public const string Input_NearPlayer = "NearPlayer";
    public const string Input_ReturnP = "ReturnPatrol";
    public const string Input_NothingClose = "NothingClose";
    public const string Input_PursuitPlayer = "PursuitPlayer";

    [Header("Transforms")]
    public Pf_Node[] nodes;
    public Transform player;
    public List<Pf_Node> path = new();

    [Header("Layer")]
    public LayerMask obstacleMask;

    public EnemiesObs observer;

    private void Start()
    {
        enemyMovement = new EnemyMovement(fsm, player, nodes, transform, observer, this, obstacleMask);
        Debug.Log(enemyMovement);
        patrolState = new Patrol(this, enemyMovement);
        huntState = new Hunt(this, enemyMovement);
        backState = new BackToPatrol(this, enemyMovement);
        chaseState = new Chase(this, enemyMovement);

        patrolState.AddTransition(Input_NearPlayer, huntState);
        patrolState.AddTransition(Input_PursuitPlayer, chaseState);
        huntState.AddTransition(Input_ReturnP, backState);
        huntState.AddTransition(Input_NothingClose, patrolState);
        huntState.AddTransition(Input_PursuitPlayer, huntState);
        chaseState.AddTransition(Input_ReturnP, backState);
        chaseState.AddTransition(Input_NearPlayer, huntState);
        backState.AddTransition(Input_NothingClose, patrolState);
        backState.AddTransition(Input_NearPlayer, huntState);
        backState.AddTransition(Input_PursuitPlayer, chaseState);
        
        fsm = new FSM(patrolState);
        enemyMovement.EnemyStart();
    }

    private void Update()
    {
        fsm.Update(Time.deltaTime);
        enemyMovement.CheckPlayerVisibility();

        path = enemyMovement.path;
        lastSeenNode = enemyMovement.lastSeenNode;
    }

    public void OnDrawGizmos()
    {
        if (enemyMovement != null)
        {
            if (enemyMovement.nodes.Length > 0)
            {
                Gizmos.color = Color.green;
                Vector3 forward = transform.forward * enemyMovement.visionRange;
                Vector3 leftBoundary = Quaternion.Euler(0, -enemyMovement.fieldOfView / 2, 0) * forward;
                Vector3 rightBoundary = Quaternion.Euler(0, enemyMovement.fieldOfView / 2, 0) * forward;

                Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
                Gizmos.DrawLine(transform.position, transform.position + rightBoundary);
                Gizmos.DrawWireSphere(transform.position, enemyMovement.visionRange);
            }

            if (enemyMovement.nodes != null)
            {
                Gizmos.color = Color.red;
            }
        }
      
    }

}