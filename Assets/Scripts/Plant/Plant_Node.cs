using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plant_Node : MonoBehaviour
{

    public int type;
    public bool occupied;

    public List<Plant_Node> connectedNodes;

    public GameObject occupiedBlob;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /*
    public int CountConnected(Plant_Node start)
    {
        HashSet<Plant_Node> visited = new HashSet<Plant_Node>();
        return DFS(start, start.type, visited);
    }

    private int DFS(Plant_Node current, int targetType, HashSet<Plant_Node> visited)
    {
        // Stop if already visited or wrong type
        if (visited.Contains(current) || current.type != targetType)
            return 0;

        visited.Add(current);

        int count = 1; // count this node

        foreach (Plant_Node neighbor in current.connectedNodes)
        {
            count += DFS(neighbor, targetType, visited);
        }

        return count;
    }

    */

    public void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "blob")
        {
            occupied = true;
            occupiedBlob = other.gameObject;
        }
    }
}
