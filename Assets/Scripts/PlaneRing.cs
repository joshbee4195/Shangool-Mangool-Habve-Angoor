using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaneRing : MonoBehaviour
{

    public PlaneRingManager manager;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Plane")
        {
            manager.currentRing += 1;
            manager.NewRing();

            Destroy(gameObject);
        }
    }
}
