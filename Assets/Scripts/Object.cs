using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Object : MonoBehaviour
{

    public int ID;
    public int type;    //1 is outside/mother names, 2 is

    public string names;

    public GameObject obj_Canvas;

    public Player player;

    public GameControl gameControl;


    public bool interactable;

    public bool canGet;

    public GameObject particle;

    // Start is called before the first frame update
    void Start()
    {

        player = FindObjectOfType<Player>();

        if (obj_Canvas != null)
        {
            obj_Canvas.SetActive(false);
        }

        gameControl = FindObjectOfType<GameControl>();
    }

    // Update is called once per frame
    void Update()
    {
        //rotate text to face player

        //obj_Canvas.transform.LookAt(player.transform.position);

        if (obj_Canvas != null)
        {
            //obj_Canvas.transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));
        }

        if (interactable)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                InspectButton();
            }
        }

        if (canGet)
        {
            particle.SetActive(true);
        }

        else
        {
            particle.SetActive(false);
        }


        if (type == 1)
        {
            if (data.endFirst)
            {
                canGet = false;
            }
        }


        if (type == 2)
        {
            if (data.endFirst && !data.endPlane)
            {
                canGet = true;
            }

            else if (data.endFirst && data.endPlane)
            {
                canGet = false;
            }
        }

        if (type == 3)
        {
            if (data.endFirst && !data.endTransport)
            {
                canGet = true;
            }

            else if (data.endFirst && data.endTransport)
            {
                canGet = false;
            }
        }

        if (type == 4)
        {
            if (data.endFirst && !data.endCollect)
            {
                canGet = true;
            }

            else if (data.endFirst && data.endCollect)
            {
                canGet = false;
            }


        }

        if (type == 5)
        {
            if (data.endHide)
            {
                canGet = true;
            }

            else
            {
                canGet = false;
            }
        }
    }


    public void InspectButton()
    {
        //activate flashback gameplay based on which obj

        Debug.Log("player inspected");

        if (type == 1)
        {
            if (ID == 1)
            {
                gameControl.motherName = "Bellfoot";
            }

            else if (ID == 2)
            {
               // gameControl.motherName = "Bozee";
            }

            else if (ID == 3)
            {
                gameControl.motherName = "Boz Boz Khandy";
            }

            //start first level - close front door

            gameControl.Lvl = 2;

            // Time.timeScale = 0;

            data.isPaused = true;


        }

        if (type == 2)
        {
            //voice 

            //start plane level


            if (ID == 1)
            {
                gameControl.chosenVoice = "egg to change his voice";
                data.chosenVoice = "egg to change his voice";
            }

            else if (ID == 2)
            {
                gameControl.chosenVoice = "making his voice higher";
                data.chosenVoice = "making his voice higher";
            }

            else if (ID == 3)
            {
                gameControl.chosenVoice = "honey to smooth his voice";
                data.chosenVoice = "honey to smooth his voice";
            }


            gameControl.Lvl = 3;

            data.isPaused = true;
        }


        if (type == 3)
        {
            //hands

            //start transport level

            if (ID == 1)
            {
                gameControl.chosenHands = "painted his hands";
                data.chosenHands = "painted his hands";
            }

            else if (ID == 2)
            {
                gameControl.chosenHands = "covered his hands in flour";
                data.chosenHands = "covered his hands in flour";
            }

           
            gameControl.Lvl = 4;

            data.isPaused = true;
        }

        if (type == 4)
        {
            //feet

            //start collectible level



            if (ID == 1)
            {
                gameControl.chosenFeet = "hoof shoes";
                data.chosenFeet = "hoof shoes";
            }

            else if (ID == 2)
            {
                gameControl.chosenFeet = "covered his feet with henna";
                data.chosenFeet = "covered his feet with henna";
            }



            gameControl.Lvl = 5;

            data.isPaused = true;
        }

        if (type == 5)
        {
            //confrontation

            if (ID == 1)
            {
                gameControl.finalType = 1;

                data.finalType = 1;
            }

            if (ID == 2)
            {
                gameControl.finalType = 2;

                data.finalType = 2;
            }

            //lvl = 8? or maybe 7

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);



        }

        if (type == 6)
        {
            gameControl.Lvl = 6;
        }



        if (type == 20)
        {
            //player hides

            gameControl.Lvl = 7;

            data.isPaused = true;
        }


        interactable = false;
        obj_Canvas.SetActive(false);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "PlayerBig")
        {
            if (canGet)
            {
                Debug.Log("player entered");

                if (obj_Canvas != null)
                {
                    obj_Canvas.SetActive(true);
                }

                // InspectButton();

                interactable = true;
            }
        }

        if (type == 20)
        {
            if (gameControl.Lvl == 6)
            {
                if (other.gameObject.tag == "Player")
                {

                    Debug.Log("player entered");

                    if (obj_Canvas != null)
                    {
                        obj_Canvas.SetActive(true);
                    }

                    // InspectButton();

                    interactable = true;
                }
            }
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "PlayerBig")
        {
            //activate flashback gameplay based on which obj

            Debug.Log("player left");

            if (obj_Canvas != null)
            {
                obj_Canvas.SetActive(false);
            }

            interactable = false;
        }

        if (type == 20)
        {
            if (other.gameObject.tag == "Player")
            {
                //activate flashback gameplay based on which obj

                Debug.Log("player left");

                if (obj_Canvas != null)
                {
                    obj_Canvas.SetActive(false);
                }

                interactable = false;
            }
        }
    }


}
