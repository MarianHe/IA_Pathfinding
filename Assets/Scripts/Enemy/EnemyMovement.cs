using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement 
{
    [Header("Values")]
    public float speed = 400f;
    public float visionRange = 1000f;
    public float fieldOfView = 100f;
    [SerializeField] private float obstacleDetectionRange = 150f;
    [SerializeField] private float avoidanceStrength = 50f;

    [Header("Bools")]
    public bool seesPlayer = false;

    public int currentNodeIndex = 0;
    public float angleToPlayer;
    public float rotationSpeed = 400;
    public Vector3 directionToPlayer;

    [Header("Transforms")]
    public Pf_Node[] nodes;
    private Transform _player;
    private Transform _enemyT;
    public Pf_Node currentNode;

    [Header("Layer")]
    public LayerMask _obstacleMask;

    public Pf_Node lastSeenNode;
    public Pf_Node lastPatrolNode;
    private EnemiesObs _observer;
    private Enemy _enemyScript;

    public List<Pf_Node> path = new();
    
    public EnemyMovement (FSM fsm, Transform player, Pf_Node[] nodes, Transform enemyT, EnemiesObs observer, Enemy enemy, LayerMask obstacleMask)
    {
        _enemyScript = enemy;
        _player = player;
        this.nodes = nodes;
        _enemyT = enemyT;
        _observer = observer;
        _obstacleMask = obstacleMask;
    }

    public void EnemyStart()
    {
        _observer.RegisterEnemy(this);
    }

    public void EnemyUpdate()
    {
        CheckPlayerVisibility();

        if (seesPlayer)
        {
            MoveToPlayer();
        }
        else
        {
            MoveAlongNodes();
        }

        FollowPath();

        SetLastSeenNode();

    }

    public void SetLastSeenNode()
    {
        _enemyScript.lastSeenNode = lastSeenNode;
    }

    public void MoveAlongNodes()
    {
        if (nodes.Length == 0)
            return;

        if (path.Count > 0)
        {
            path.Clear();
            return;
        }

        Transform targetNode = nodes[currentNodeIndex].transform;

        Vector3 direction = (targetNode.position - _enemyT.position).normalized;

        if (Physics.Raycast(_enemyT.position, direction, out RaycastHit hit, obstacleDetectionRange, _obstacleMask))
        {
            Vector3 obstacleAvoidanceDirection = Vector3.Reflect(direction, hit.normal);
            direction = Vector3.Lerp(direction, obstacleAvoidanceDirection, avoidanceStrength).normalized;
        }

        RotateTowards(direction);

        _enemyT.position = Vector3.MoveTowards(_enemyT.position, targetNode.position, speed * Time.deltaTime);

        if (Vector3.Distance(_enemyT.position, targetNode.position) < 0.1f)
        {
            currentNodeIndex = (currentNodeIndex + 1) % nodes.Length;
        }
    }

    public void MoveToPlayer()
    {
        Vector3 direction = (_player.position - _enemyT.position).normalized;

        if (Physics.Raycast(_enemyT.position, direction, out RaycastHit hit, obstacleDetectionRange, _obstacleMask))
        {
            Vector3 obstacleAvoidanceDirection = Vector3.Reflect(direction, hit.normal);
            direction = Vector3.Lerp(direction, obstacleAvoidanceDirection, avoidanceStrength).normalized;
        }

        RotateTowards(direction);

        _enemyT.position += direction * speed * Time.deltaTime;

        if (Vector3.Distance(_enemyT.position, _player.transform.position) < 50f)
        {
            SceneReset.instance.ResetScene();
        }
    }

    private void RotateTowards(Vector3 direction)
    {
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            _enemyT.rotation = Quaternion.Slerp(_enemyT.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    public void CheckPlayerVisibility()
    {
        directionToPlayer = _player.position - _enemyT.position;
        angleToPlayer = Vector3.Angle(_enemyT.forward, directionToPlayer);

        if (angleToPlayer < fieldOfView / 2 && directionToPlayer.magnitude <= visionRange)
        {
            if (!Physics.Raycast(_enemyT.position, directionToPlayer.normalized, directionToPlayer.magnitude, _obstacleMask))
            {
                    seesPlayer = true;
                    lastSeenNode = GetClosestNodeToPlayer();
                    _observer.NotifyEnemies(this, lastSeenNode);    
            }
        }
        else
        {
            seesPlayer = false;
        }
    }

    Pf_Node GetClosestNodeToPlayer()
    {
        Pf_Node closestNode = null;
        float closestDistance = Mathf.Infinity;

        foreach (var nodeTransform in GameManager.instance.nodesList)
        {
            Pf_Node node = nodeTransform.GetComponent<Pf_Node>();
            if (node == null) continue;

            float distanceToPlayer = Vector3.Distance(_player.position, nodeTransform.transform.position);
            if (distanceToPlayer < closestDistance)
            {
                closestDistance = distanceToPlayer;
                closestNode = node;
            }
        }

        return closestNode;
    }

    public Pf_Node GetClosestNodeToMe()
    {
        Pf_Node closestNode = null;
        float closestDistance = Mathf.Infinity;

        foreach (var nodeTransform in GameManager.instance.nodesList)
        {
            Pf_Node node = nodeTransform.GetComponent<Pf_Node>();
            if (node == null) continue;

            float distanceToPlayer = Vector3.Distance(_enemyT.position, nodeTransform.transform.position);
            if (distanceToPlayer < closestDistance)
            {
                closestDistance = distanceToPlayer;
                closestNode = node;
            }
        }
        return closestNode;
    }

    private Pf_Node FindClosestNode()
    {
        Pf_Node closestNode = null;
        float closestDistance = float.MaxValue;
        List<Pf_Node> equallyCloseNodes = new List<Pf_Node>();

        foreach (Pf_Node node in nodes)
        {
            float distance = Vector3.Distance(_enemyT.position, node.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestNode = node.GetComponent<Pf_Node>();
                equallyCloseNodes.Clear();
                equallyCloseNodes.Add(closestNode);
            }

            else if (Mathf.Approximately(distance, closestDistance))
            {
                equallyCloseNodes.Add(node.GetComponent<Pf_Node>());
            }
        }

        if (equallyCloseNodes.Count > 1 && lastSeenNode != null)
        {
            float closestToLastSeenDistance = float.MaxValue;
            Pf_Node closestToLastSeen = null;

            foreach (Pf_Node node in equallyCloseNodes)
            {
                float distanceToLastSeen = Vector3.Distance(node.transform.position, lastSeenNode.transform.position);
                if (distanceToLastSeen < closestToLastSeenDistance)
                {
                    closestToLastSeenDistance = distanceToLastSeen;
                    closestToLastSeen = node;
                }
            }

            closestNode = closestToLastSeen;
        }

        return closestNode;
    }

    public void EnterChaseMode(Pf_Node targetNode)
    {
        lastSeenNode = targetNode;

        Pf_Node closestNode = FindClosestNode();
        if (closestNode != null)
        {
            currentNode = closestNode;

            Renderer nodeRenderer = closestNode.GetComponent<Renderer>();
            if (nodeRenderer != null)
            {
                nodeRenderer.material.color = Color.red;
            }
        }

        lastPatrolNode = currentNode;

        if (_enemyScript.fsm.currentState != _enemyScript.chaseState)
        {
            _enemyScript.fsm.SendInput(Enemy.Input_PursuitPlayer);
        }
    }

    public void SetPos(Vector3 pos)
    {
        _enemyT.position = pos;
    }

    public void SetPath(List<Pf_Node> path)
    {
        if (path.Count <= 0) return;
        this.path = path;
    }

    public void ReturnToPatrol()
    {
        FollowPath();
    }

    public void FollowPath()
    {
        if (path.Count <= 0) return;

        Vector3 dir = path[0].transform.position - _enemyT.position;
        dir.y = 0;

        if (dir != Vector3.zero)
        {
            Quaternion goalRotation = Quaternion.LookRotation(dir);
            _enemyT.rotation = Quaternion.Slerp(_enemyT.rotation, goalRotation, Time.deltaTime * rotationSpeed);
        }

        if (dir.magnitude < 0.25f)
            path.RemoveAt(0);

        _enemyT.position += dir.normalized * speed * Time.deltaTime;
    }

}