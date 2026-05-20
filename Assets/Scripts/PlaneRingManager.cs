using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaneRingManager : MonoBehaviour
{

    public List<GameObject> planeRingRoute1;

    public int currentRing;
    public int lastRing;

    public GameControl control;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < planeRingRoute1.Count; i++)
        {
            planeRingRoute1[i].SetActive(false);
        }

        planeRingRoute1[0].SetActive(true);
        lastRing = planeRingRoute1.Count;

    }

    // Update is called once per frame
    void Update()
    {

    }


    public void NewRing()
    {

     //   if (planeRingRoute1[currentRing] != null)
        if (currentRing != lastRing)
        {
            planeRingRoute1[currentRing].SetActive(true);
        }

        else //last ring
        {
            //make sure player ends on platform

            //trigger next thing?

            data.endPlane = true;
            //control.Lvl = 1;

            if (data.endCollect && data.endPlane && data.endTransport)
            {
                control.Lvl = 6;
            }

            else
            {

                control.Lvl = 1;
            }

        }
    }
}
