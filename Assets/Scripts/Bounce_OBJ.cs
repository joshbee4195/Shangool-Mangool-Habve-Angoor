using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bounce_OBJ : MonoBehaviour
{

    public float bounceSpeed = 20f;           // Dash speed
    public float bounceDuration = 0.2f;       // How long the dash lasts

    // Start is called before the first frame update
    void Start()
    {
        if (bounceSpeed == 0)
        {
            bounceSpeed = 20;
        }

        if (bounceDuration == 0)
        {
            bounceDuration = 0.2f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
