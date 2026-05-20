using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Plant_Control : MonoBehaviour
{

    public float timeToGive;

    public float lastTimeGiven;

    public GameObject blob;

    //public List<GameObject> givenOBJs;

    public int NumBlobs;

    public TextMeshProUGUI blobCount;

    public GameObject blueprintBlob;
    public GameObject blueprintBlobAnchor;

    public Rigidbody rb;


    public KeyCode placeKey = KeyCode.Space;


    public List<GameObject> nodes;
    public List<Plant_Node> plantNodes;

    public Rigidbody bp_rb;
    public Rigidbody bpAnch_rb;

    public Plant_ConnectCheck connectCheck;

    public List<Plant_Node> newNodes;

    // Start is called before the first frame update
    void Start()
    {
        //givenOBJs.Add(blob);
        NumBlobs += 1;

        lastTimeGiven = Time.time;

        bp_rb = blueprintBlob.GetComponent<Rigidbody>();
        bpAnch_rb = blueprintBlobAnchor.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //after every x seconds give blob

        if (lastTimeGiven + timeToGive < Time.time)
        {

            //instantiate?
           // givenOBJs.Add(blob);
            NumBlobs += 1;
            lastTimeGiven = Time.time;

        }

        blobCount.SetText("x " + NumBlobs.ToString());


        //placing blobs


        //blob merges + connecting back to branch


        for (int i = 0; i < plantNodes.Count; i++)
        {
            if (plantNodes[i] == null)
            {
                plantNodes.RemoveAt(i);
            }
        }

            //blueprint blob follow mouse

            // Rigidbody bp_rb = blueprintBlob.GetComponent<Rigidbody>();

            //bp_rb.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z));


            //need to change to snap

            //if node available, snap to node
            //if not, snap to valid connecting place on blobs

            int closestValid = 0;
        float currentClosestDist = 1000f;
        //closest object in node list that isn't occupied


        for (int i = 0; i < plantNodes.Count; i++)
        {
            //check if occupied

            if (plantNodes[i] != null)
            {
                bool isOccupied = plantNodes[i].occupied;

                float dist = Vector3.Distance(plantNodes[i].transform.position, blueprintBlobAnchor.transform.position);

                if (!isOccupied)
                {
                    if (dist < currentClosestDist)
                    {
                        currentClosestDist = dist;
                        closestValid = i;
                    }

                }
            }
        }

       // Debug.Log(closestValid.ToString() + ", " + currentClosestDist.ToString());

        //snap


        bpAnch_rb.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z));
        bp_rb.position = plantNodes[closestValid].transform.position;




        if (Input.GetKeyDown(placeKey))
        {
            //place blob

            if (NumBlobs > 0)
            {
                newNodes.Clear();

                GameObject b = Instantiate(blob, blueprintBlob.transform.position, Quaternion.identity);

                //add new blob's nodes to list

                //get blob children

                plantNodes.AddRange(b.GetComponentsInChildren<Plant_Node>());

                // List<Plant_Node> newNodes = new List<Plant_Node>();

                newNodes.AddRange(b.GetComponentsInChildren<Plant_Node>());
                //sets not occupied of blob already there

                plantNodes[closestValid].occupied = true;

                //need to set occupied node of new blob
                //when spawn, check all nodes and adjust occupied
                //poss by distance


                //get all nodes of new blob


                /*
                int closestValidNew = 0;
                float currentClosestDistNew = 1000f;

                for (int i = 0; i < newNodes.Count; i++)
                {
                    //check dist to closest valid 

                    float dist = Vector3.Distance(plantNodes[closestValid].transform.position, newNodes[i].transform.position);
                    Debug.Log(i + ", " + dist);
                    if (dist < currentClosestDistNew)
                    {
                        currentClosestDistNew = dist;
                        closestValidNew = i;
                    }
                }

                newNodes[closestValidNew].occupied = true;

                */

                NumBlobs -= 1;

                connectCheck.blobs.Add(b);

               // connectCheck.CheckConnections();
            }
        }

    }
}
