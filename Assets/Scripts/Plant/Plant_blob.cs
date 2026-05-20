using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plant_blob : MonoBehaviour
{

    public int type;

    public int NumConnected;
    public int NumThresh;


    public List<GameObject> blobTypes;


    public bool fromMerge;  //true if spawned from merging blobs


    public List<Plant_Node> plantNodes;

    public Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        if (fromMerge)
        {
            //find nodes and attach to closest free node


            //GetComponents<Plant_Node>();
            plantNodes.AddRange(GetComponents<Plant_Node>());



            //check closest

            int closestValid = 0;
            float currentClosestDist = 1000f;
            //closest object in node list that isn't occupied


            for (int i = 0; i < plantNodes.Count; i++)
            {
                //check if occupied

                bool isOccupied = plantNodes[i].occupied;

                float dist = Vector3.Distance(plantNodes[i].transform.position, transform.position);

                if (!isOccupied)
                {
                    if (dist < currentClosestDist)
                    {
                        currentClosestDist = dist;
                        closestValid = i;
                    }

                }
            }

            Debug.Log(closestValid.ToString() + ", " + currentClosestDist.ToString());

            //snap


           // bpAnch_rb.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z));
            rb.position = plantNodes[closestValid].transform.position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (NumConnected > NumThresh)
        {
            //merge up

            //remove connected blobs of current type

            //spawn next type - blobTypes[type]

            //connect new blob
        }
    }

    public void ConnectedBlobs()
    {

    }
}
