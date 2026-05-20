using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnTopParent : MonoBehaviour
{

    public GameObject[] objsOnTop;

    public bool pushed;
    public bool changed;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {


        if (pushed)
        {
            if (!changed)
            {
                for (int i = 0; i < objsOnTop.Length; i++)
                {
                    objsOnTop[i].GetComponent<Rigidbody>().isKinematic = false;
                }
                
                changed = true;
            }
        }
    }
}
