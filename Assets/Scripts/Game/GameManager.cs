using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Lists")]
    public List<Pf_Node> nodesList = new List<Pf_Node>();

    public List<Enemy> enemies = new();
    public Dictionary<string, List<Pf_Node>> calculatedPaths = new Dictionary<string, List<Pf_Node>>();

    [Header("Bools")]
    public bool empty = false;

    [Header("References")]
    private PF _pf = default;


    public static GameManager instance = default;

    private void Awake()
    {
        if (!instance) instance = this;
        else Destroy(gameObject);

        _pf = new();
    }

    public void PlayerFound(Enemy enemy)
    {
        string agentKey = enemy.name;

        if (calculatedPaths.ContainsKey(agentKey))
        {

            enemy.enemyMovement.SetPath(calculatedPaths[agentKey]);
            PaintPath(calculatedPaths[agentKey]);
        }
        else
        {
            List<Pf_Node> path = _pf.ConstructPathAStar(enemy.enemyMovement.GetClosestNodeToMe(), enemy.enemyMovement.lastSeenNode);

            if (path != null)
            {
                calculatedPaths[agentKey] = path;
                enemy.enemyMovement.SetPath(path);
                PaintPath(path);
            }
            else
            {
                Debug.LogWarning($"No way was found to {enemy.name}");
            }
        }
    }

    public void ClearPath(Enemy enemy)
    {
        string agentKey = enemy.name;

        if (calculatedPaths.ContainsKey(agentKey))
        {
            ResetPaintPath(nodesList);
            calculatedPaths.Remove(agentKey);
        }
    }

    public void ReturnPatrol(Enemy enemy)
    {
            string agentKey = enemy.name;

            if (calculatedPaths.ContainsKey(agentKey))
            {
                enemy.enemyMovement.SetPath(calculatedPaths[agentKey]);
                PaintPath(calculatedPaths[agentKey]);
            }
            else
            {
                List<Pf_Node> path = _pf.ConstructPathAStar(enemy.enemyMovement.lastSeenNode, enemy.enemyMovement.nodes[0]);

                if (path != null)
                {
                    calculatedPaths[agentKey] = path;
                    enemy.enemyMovement.SetPath(path);
                }
                else
                {
                    Debug.LogWarning($"No way was found to {agentKey}.");
                }
            }
    }

    public void ReturnPatrolFromHuntEnemy(Enemy enemy)
    {
        string agentKey = enemy.name;

        if (calculatedPaths.ContainsKey(agentKey))
        {
            enemy.enemyMovement.SetPath(calculatedPaths[agentKey]);
            PaintPath(calculatedPaths[agentKey]);
        }
        else
        {
            List<Pf_Node> path = _pf.ConstructPathAStar(enemy.enemyMovement.GetClosestNodeToMe(), enemy.enemyMovement.nodes[0]);

            if (path != null)
            {
                calculatedPaths[agentKey] = path;
                enemy.enemyMovement.SetPath(path);
            }
            else
            {
                Debug.LogWarning($"No way was found to {agentKey}.");
            }
        }
    }

    public void PaintPath(List<Pf_Node> path)
    {
        int index = 1;
        foreach (var item in path)
        {
            PaintGameObject(item.gameObject, Color.Lerp(Color.red, Color.yellow, index / path.Count));
            index++;
        }
    }

    public void ResetPaintPath(List<Pf_Node> path)
    {
        foreach (var item in path)
        {
            PaintGameObject(item.gameObject, Color.white);
        }
    }

    public void PaintGameObject(GameObject obj, Color color)
    {
        obj.GetComponent<Renderer>().material.color = color;
    }
}