using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Switch : MonoBehaviour
{

    public GameObject targetDoor;

    public bool moving;
    public float moveSpeed;


    public bool targetOpen;

    public GameObject switchOBJ;

    public int type;

    public bool pc;

    public Collider col;

    public int door;    //1 is main entrance

    public GameControl gameControl;

    // Start is called before the first frame update
    void Start()
    {
        if (type == 0)
        {
            type = 1;
        }

        gameControl = FindObjectOfType<GameControl>();
    }

    // Update is called once per frame
    void Update()
    {
        if (moving)
        {
            //rotate target door y axis

            //0 is closed, -110 is open 

            Debug.Log(targetDoor.transform.eulerAngles.y);

            //type 1

            if (type == 1)
            {
                if (targetOpen)
                {
                    //close door, rotate to 0

                    if (targetDoor.transform.eulerAngles.y > 90.2f || targetDoor.transform.eulerAngles.y < 89.8f)
                    {
                        // targetDoor.transform.rotation += transform.eulerAngles(new Vector3 (0, 0, 0));

                        targetDoor.transform.eulerAngles += new Vector3(0, moveSpeed, 0) * Time.deltaTime;
                        //Debug.Log(targetDoor.transform.eulerAngles.y);
                    }

                    else
                    {
                        moving = false;
                        targetOpen = false;

                        if (data.lvlNum == 2)
                        {
                            if (gameObject.name == "DoorMain")
                            {
                                Debug.Log("End");
                              //  data.endFirst = true;
                            }
                        }
                    }
                }

                else if (!targetOpen)
                {
                    //open door, rotate to -110

                    if (targetDoor.transform.eulerAngles.y > 340 || targetDoor.transform.eulerAngles.y < 338)
                    {
                        // targetDoor.transform.rotation += transform.eulerAngles(new Vector3 (0, 0, 0));

                        //Debug.Log(targetDoor.transform.eulerAngles.y);
                        targetDoor.transform.eulerAngles += new Vector3(0, -moveSpeed, 0) * Time.deltaTime;
                    }

                    else
                    {
                        moving = false;
                        targetOpen = true;
                    }
                }
            }

            else if (type == 2)
            {
                if (targetOpen)
                {
                    //close door, rotate to 0

                    if (targetDoor.transform.eulerAngles.y > 0.2f || targetDoor.transform.eulerAngles.y < -0.8f)
                    {
                        // targetDoor.transform.rotation += transform.eulerAngles(new Vector3 (0, 0, 0));

                        targetDoor.transform.eulerAngles += new Vector3(0, moveSpeed, 0) * Time.deltaTime;
                        //Debug.Log(targetDoor.transform.eulerAngles.y);
                    }

                    else
                    {


                        if (door == 1)
                        {
                            if (gameControl.Lvl == 2)
                            {
                                gameControl.Lvl = 1;

                                gameControl.canEnterHouse = true;

                                Debug.Log("End");
                                data.endFirst = true;
                            }
                        }

                        moving = false;
                        targetOpen = false;

                    }
                }

                else if (!targetOpen)
                {
                    //open door, rotate to -110

                    if (targetDoor.transform.eulerAngles.y > 250 || targetDoor.transform.eulerAngles.y < 228)
                    {
                        // targetDoor.transform.rotation += transform.eulerAngles(new Vector3 (0, 0, 0));

                        //Debug.Log(targetDoor.transform.eulerAngles.y);
                        targetDoor.transform.eulerAngles += new Vector3(0, -moveSpeed, 0) * Time.deltaTime;
                    }

                    else
                    {
                        moving = false;
                        targetOpen = true;

                        if (pc)
                        {

                            //remove collider

                            if (col != null)
                            {
                                col.enabled = false;
                            }
                        }
                    }
                }
            }


           
        

        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" || other.gameObject.tag == "Plane")
        {
            moving = true;
        }

        if (other.gameObject.tag == "PlayerBig")
        {
           // moving = true;
           // type = 2;
        }
    }
}
