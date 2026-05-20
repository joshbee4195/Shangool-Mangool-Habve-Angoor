using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectableOBJ : MonoBehaviour
{

    public Player player;


    // Start is called before the first frame update
    void Start()
    {
        //player = FindObjectOfType<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {

            //add to player collection

            player.collectNum += 1;

            Destroy(gameObject);    
            //remove obj
        }
    }
}
