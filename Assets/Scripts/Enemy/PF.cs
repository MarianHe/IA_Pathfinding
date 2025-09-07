using System.Collections.Generic;
using UnityEngine;

public class PF
{
    public List<Pf_Node> ConstructBFS(Pf_Node startingNode, Pf_Node goalNode)
    {
        if (!startingNode || !goalNode) return null;

        Queue<Pf_Node> frontier = new();
        frontier.Enqueue(startingNode);

        Dictionary<Pf_Node, Pf_Node> cameFrom = new();
        cameFrom.Add(startingNode, null);

        while (frontier.Count > 0)
        {
            Pf_Node current = frontier.Dequeue();

            if (current == goalNode)
            {
                List<Pf_Node> path = new();
                Pf_Node nodeToAdd = current;

                while (nodeToAdd != null)
                {
                    path.Add(nodeToAdd);
                    nodeToAdd = cameFrom[nodeToAdd];
                }
                path.Reverse();
                return path;
            }

            foreach (Pf_Node next in current.GetNeighbors())
            {
                if (!cameFrom.ContainsKey(next))
                {
                    frontier.Enqueue(next);
                    cameFrom.Add(next, current);
                }
            }
        }

        return null;
    }

    public List<Pf_Node> GreedyBFS(Pf_Node startingNode, Pf_Node goalNode)
    {
        if (!startingNode || !goalNode) return null;

        PriorityQueue frontier = new();
        frontier.Put(startingNode, startingNode.cost);

        Dictionary<Pf_Node, Pf_Node> cameFrom = new();
        cameFrom.Add(startingNode, null);



        while (frontier.Count > 0)
        {
            Pf_Node current = frontier.Get();

            if (current == goalNode)
            {
                List<Pf_Node> path = new();
                Pf_Node nodeToAdd = current;

                while (nodeToAdd != null)
                {
                    path.Add(nodeToAdd);
                    nodeToAdd = cameFrom[nodeToAdd];
                }
                path.Reverse();
                return path;
            }

            foreach (Pf_Node next in current.GetNeighbors())
            {
                if (!cameFrom.ContainsKey(next))
                {
                    frontier.Put(next, next.cost);
                    cameFrom.Add(next, current);
                }
            }
        }

        return null;
    }

    public List<Pf_Node> ConstructDijkstra(Pf_Node startingNode, Pf_Node goalNode)
    {
        if (!startingNode || !goalNode) return null;

        PriorityQueue frontier = new();
        frontier.Put(startingNode, startingNode.cost);

        Dictionary<Pf_Node, Pf_Node> cameFrom = new();
        cameFrom.Add(startingNode, null);

        Dictionary<Pf_Node, float> costSoFar = new();
        costSoFar.Add(startingNode, startingNode.cost);

        while (frontier.Count > 0)
        {
            Pf_Node current = frontier.Get();

            if (current == goalNode)
            {
                List<Pf_Node> path = new();
                Pf_Node nodeToAdd = current;

                while (nodeToAdd != null)
                {
                    path.Add(nodeToAdd);
                    nodeToAdd = cameFrom[nodeToAdd];
                }
                path.Reverse();
                return path;
            }

            foreach (Pf_Node next in current.GetNeighbors())
            {
                float newCost = costSoFar[current] + next.cost;

                if (!cameFrom.ContainsKey(next))
                {
                    frontier.Put(next, next.cost);
                    cameFrom.Add(next, current);
                    costSoFar.Add(next, newCost);
                }
            }
        }

        return null;
    }

    public List<Pf_Node> ConstructPathAStar(Pf_Node currentNode, Pf_Node lastSeenNode)
    {
        if (currentNode == null || lastSeenNode == null)
            return null;


        PriorityQueue frontier = new();
        frontier.Put(currentNode, currentNode.cost);

        Dictionary<Pf_Node, Pf_Node> cameFrom = new();
        cameFrom.Add(currentNode, null);

        Dictionary<Pf_Node, float> costSoFar = new();
        costSoFar.Add(currentNode, currentNode.cost);

        while (frontier.Count > 0)
        {
            Pf_Node current = frontier.Get();

            if (current == lastSeenNode)
            {
                List<Pf_Node> path = new();
                Pf_Node nodeToAdd = current;

                while (nodeToAdd != null)
                {
                    path.Add(nodeToAdd);
                    nodeToAdd = cameFrom[nodeToAdd];
                }
                path.Reverse(); 
                return path;
            }

            foreach (Pf_Node next in current.GetNeighbors())
            {
                float dist = Vector3.Distance(lastSeenNode.transform.position, next.transform.position);
                float newCost = costSoFar[current] + dist;
                float priority = newCost + dist;

                if (!costSoFar.ContainsKey(next) || newCost < costSoFar[next])
                {
                    frontier.Put(next, priority);
                    cameFrom[next] = current;
                    costSoFar[next] = newCost;
                }
            }
        }

        Debug.LogError("No path was found.");
        return null;
    }

    private float ManhattanHeuristic(Vector3 a, Vector3 b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }
}