using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Pf_Node : MonoBehaviour
{
    [Header("Values")]
    public float cost = 0;
    [SerializeField] private float _nodeDistance = 2000;
    public float neighborRadius = 1.5f;

    [Header("Lists")]
    [SerializeField] private List<Pf_Node> _neighbors = new();

    [Header("Layers")]
    public LayerMask detectionMask;

    private void Start()
    {
        AddNeighbors(this);
    }

    public void AddNeighbors(Pf_Node vecino)
    {
        if (Physics.Raycast(transform.position, transform.right, out RaycastHit node, _nodeDistance, detectionMask))
            if (node.transform.GetComponent<Pf_Node>() != null) _neighbors.Add(node.transform.GetComponent<Pf_Node>());
        if (Physics.Raycast(transform.position, -transform.forward, out RaycastHit node2, _nodeDistance, detectionMask))
            if (node2.transform.GetComponent<Pf_Node>() != null) _neighbors.Add(node2.transform.GetComponent<Pf_Node>());
        if (Physics.Raycast(transform.position, -transform.right, out RaycastHit node3, _nodeDistance, detectionMask))
            if (node3.transform.GetComponent<Pf_Node>() != null) _neighbors.Add(node3.transform.GetComponent<Pf_Node>());
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit node4, _nodeDistance, detectionMask))
            if (node4.transform.GetComponent<Pf_Node>() != null) _neighbors.Add(node4.transform.GetComponent<Pf_Node>());
    }

    public List<Pf_Node> GetNeighbors()
    {   
        return _neighbors;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + transform.right * _nodeDistance);
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * _nodeDistance);
        Gizmos.DrawLine(transform.position, transform.position - transform.right * _nodeDistance);
        Gizmos.DrawLine(transform.position, transform.position - transform.forward * _nodeDistance);
    }
}