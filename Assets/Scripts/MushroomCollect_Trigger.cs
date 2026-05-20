using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MushroomCollect_Trigger : MonoBehaviour
{
    public GameControl control;
    public Player player;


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
        if (other.gameObject.tag == "Player")
        {
            if (player.collectNum >= 5)
            {
                Debug.Log("collect done");

              

                data.endCollect = true;


                if (data.endCollect && data.endPlane && data.endTransport)
                {
                    control.Lvl = 6;
                }

                else
                {

                    control.Lvl = 1;
                }
                    //start next phase
            }
        }
    
    }
}
