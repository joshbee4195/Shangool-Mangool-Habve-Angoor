using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bumper : MonoBehaviour
{

    public Player player;
    public Rigidbody rb;

    public float bounceForce;
    public float bounceForceY;

    public float Y_Thresh = 0.3f;

    // Start is called before the first frame update
    void Start()
    {

       // player = FindObjectOfType<Player>();

       // rb = player.gameObject.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")

            //calculate distance and magnitude

            //apply force in opposite direction

            //direction between player and enemy

            rb.velocity = Vector3.zero;

        Debug.Log("Knockback");

        Vector3 directionVector = (player.transform.position - transform.position);  //.normalized;


       // directionVector = directionVector.normalized;


        // directionVector = new Vector3(directionVector.x, vertKnockback, directionVector.z);
        Debug.Log(directionVector);

        //add force to reverse of direction

        if (directionVector.y < Y_Thresh)
        {
            rb.AddForce(transform.up * bounceForceY, ForceMode.Impulse);
        }

        rb.AddForce(directionVector * bounceForce, ForceMode.Impulse);

        // StartCoroutine(KnockbackSlow());
    }
}



    
