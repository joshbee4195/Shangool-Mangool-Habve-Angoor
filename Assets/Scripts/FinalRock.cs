using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinalRock : MonoBehaviour
{

    public WolfFinal wolf;
    public float force;
    public Rigidbody rb;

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
        if (other.gameObject.tag == "Mother")
        {
            //launch at wolf

            //find dir to wolf

            Vector3 directionVector = (wolf.transform.position - transform.position);  //.normalized;


            rb.AddForce(directionVector * force, ForceMode.Impulse);


        }
    }
}
