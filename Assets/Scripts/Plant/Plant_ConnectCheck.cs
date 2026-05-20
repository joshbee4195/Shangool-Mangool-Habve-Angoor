using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class Plant_ConnectCheck : MonoBehaviour
{

    public List<GameObject> blobs;
    public List<Plant_blob> blobsScript;
    public List<Plant_Node> nodes;


    public int occCount;

    public List<GameObject> blobTypes;

    public int typeChecking = 1;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CheckConnections()
    {
        //for every blob

        //check connectors

        //if enough, merge
       
        for (int i = 0; i < blobs.Count; i++)
        {
            //get list of children nodes

            //see which occupied

            List<Plant_Node> childNodes = new List<Plant_Node>();
            
            childNodes.AddRange(blobs[i].GetComponentsInChildren<Plant_Node>());

            //check each occupied

           

            for (int j = 0; j < childNodes.Count; j++)
            {
                if (childNodes[j].occupied)
                {
                    //check object connected to that node

                    occCount += 1;
                }
            }

            if (occCount >= 2)
            {
                //2 connectors, means 3 together at least

                //spawn new obj

                Debug.Log("Spawn new");



                Destroy(blobs[i]);


                //remove blobs connected


                //for each node
                //if occupied
                //if same type
                //destroy

                for (int j = 0; j < childNodes.Count; j++)
                {
                    if (childNodes[j].occupied)
                    {
                        //if same type

                        GameObject blob1 = childNodes[j].occupiedBlob;

                        int curType = childNodes[j].type;   //blob1.GetComponent<Plant_blob>().type;

                        if (curType == typeChecking)
                        {
                            Destroy(blob1);
                        }
                    }
                }

                //remove destroyed blobs from list

                for (int k = 0; k < blobs.Count; k++)
                {
                    if (blobs[i] == null)
                    {
                        blobs.RemoveAt(k);
                    }
                }

                


                Instantiate(blobTypes[1], blobs[i].transform.position, Quaternion.identity);
            }

            occCount = 0;
        }
    }
}
