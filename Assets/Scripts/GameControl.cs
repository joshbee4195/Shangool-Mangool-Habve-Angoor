using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameControl : MonoBehaviour
{

    public string motherName;

    public Collider[] outsideOBJs;

    public Collider roof;


    public GameObject player;
    public Player playerS;

    public GameObject playerParent;
    public GameObject detective;


    public int Lvl; //1 is detective, 2 is closing door, 3 is plane rings, 4 is transport box, 5 is collect mushrooms, 6 is wolf enters //7 is confrontation?

    public GameObject planeRingParent;
    public GameObject transportParent;
    public GameObject collectParent;

    public List<Rigidbody> rbOBJs;
    public List<MeshCollider> colliderOBJs;


    public GameObject bumperParent;


    //objects

    public string VoiceOBJ;
    public string handsOBJ;
    public string feetOBJ;


    public bool canEnterHouse; //set to true after first level

    public GameObject closeDoorStartPos;
    public bool startCloseDoor;


    public GameObject planeRingStartPos;
    public bool StartPlaneRing;

    public GameObject TransportStartPos;
    public bool startTransport;

    public GameObject CollectStartPos;
    public bool startCollect;


    public GameObject EscapeStartPos;
    public bool escapeCollect;


    public GameObject mainDoor;
    public GameObject kitchenDoor;
    public GameObject bedroomDoor;


    public GameObject wolf;

    public GameObject doorBlock;

    public GameObject plane;


    public GameObject cutsceneBars;
    public GameObject textarea;

    public string[] cutsceneTexts;
    public TextMeshProUGUI cutsceneText;

    public GameObject motherGoat;

    public GameObject playerCam;
    public GameObject motherLeaveCam;
    public GameObject wolfVoiceCam;


    public int timer;
    public int camSwitch = 200;

    public Transform motherGoatPos;

    public string chosenVoice;
    public string chosenHands;
    public string chosenFeet;

    public int finalType;
    public Player motherFinal;
    public WolfFinal wolfFinal;


    public string[] missionTexts;
    public TextMeshProUGUI curMission;

    public bool goneToDoor;

    public GameObject interactable;

    public GameObject habveNPC;

    public GameObject startScreen;

    public int startTime;
    public int startTimeThresh;

    public bool started;

    public bool setStart;
    public GameObject shangool;
    public GameObject mangool;

    public bool closedDoor;

    public GameObject outside;

    public bool setGoat;

    // Start is called before the first frame update
    void Start()
    {
        motherName = "Mother";

        motherGoat.SetActive(false);

        for (int i = 0; i < rbOBJs.Count; i++)
        {

            colliderOBJs.Add(rbOBJs[i].gameObject.GetComponent<MeshCollider>());

            rbOBJs[i].isKinematic = true;
        }


        if (data.lvlNum != 0)
        {
            Lvl = 6;
        }

        if (!data.started)
        {
            //startScreen.SetActive(true);

           // data.started = true;
           // started = true;
        }
       // data.isPaused = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!data.started)
        {
          //  startTime += 1;
        }

        if (startTime > startTimeThresh)
        {
           // if (!started)
            {
              //  startScreen.SetActive(false);
              //  data.isPaused = false;

             //   started = true;

            //    startTime = 0;
            //    data.started = true;
            }
        }


        if (Lvl == 1)
        {
            shangool.SetActive(false);
            mangool.SetActive(false);

            bedroomDoor.transform.eulerAngles = new Vector3(0, 0, 0);
            kitchenDoor.transform.eulerAngles = new Vector3(0, 0, 0);

            outside.SetActive(true);

        }

        else //if (Lvl !=  1 && Lvl != 6)
        {

            if (Lvl == 6)
            {
                if (!setGoat)
                {
                    shangool.SetActive(true);
                    mangool.SetActive(true);

                    setGoat = true;
                }
            }

            else
            {


                shangool.SetActive(true);
                mangool.SetActive(true);
            }
            outside.SetActive(false);
        }


        if (Lvl == 2)
        {
            if (!closedDoor)
            {
                bedroomDoor.transform.eulerAngles = new Vector3(0, 90, 0);

                closedDoor = true;
            }
        }


        //clipping through roof

        if (player.transform.position.y > roof.gameObject.transform.position.y)
        {
            roof.enabled = false;
        }

        else
        {
            roof.enabled = true;
        }


        //detective level

        if (Lvl == 1)
        {
            playerParent.SetActive(false);

            detective.SetActive(true);

            if (canEnterHouse)
            {
                //door is open
                mainDoor.transform.eulerAngles = new Vector3(0, -110, 0);
            }

            habveNPC.SetActive(false);
        }


        //closing door level
        if (Lvl == 2)
        {
            //start enter lvl

            if (!startCloseDoor)
            {
                player.transform.position = closeDoorStartPos.transform.position;

                mainDoor.transform.eulerAngles = new Vector3(0, -110, 0);

                startCloseDoor = true;


                //make main door open

            }

            if (!setStart)
            {
                if (!data.isPaused)
                {
                    playerS.canWalkRun = true;

                    setStart = true;
                }
            }

            motherGoat.SetActive(true);
            //when for real, need to start cutscene and only enable player after cutscene / mission objective

            playerParent.SetActive(true);

            detective.SetActive(false);


            if (!data.isPaused && data.endFirst) //mainDoor.transform.rotation.y > -4 && 
            {

                Lvl = 1;
            }
        }


        //flying level
        if (Lvl == 3)
        {
            planeRingParent.SetActive(true);

            transportParent.SetActive(false);
            collectParent.SetActive(false);

            mainDoor.transform.eulerAngles = new Vector3(0, 0, 0);


            playerParent.SetActive(true);

            detective.SetActive(false);

            if (!StartPlaneRing)
            {
                player.transform.position = planeRingStartPos.transform.position;

                StartPlaneRing = true;

            }
        }


        //transporting object level
        else if (Lvl == 4)
        {
            transportParent.SetActive(true);


            planeRingParent.SetActive(false);
            collectParent.SetActive(false);

            mainDoor.transform.eulerAngles = new Vector3(0, 0, 0);


            playerParent.SetActive(true);

            detective.SetActive(false);



            if (!startTransport)
            {
                player.transform.position = TransportStartPos.transform.position;

                startTransport = true;

            }
        }


        //collecting shrooms level
        else if (Lvl == 5)
        {
            collectParent.SetActive(true);

            planeRingParent.SetActive(false);
            transportParent.SetActive(false);

            mainDoor.transform.eulerAngles = new Vector3(0, 0, 0);


            playerParent.SetActive(true);

            detective.SetActive(false);

            if (!startCollect)
            {
                player.transform.position = CollectStartPos.transform.position;

                startCollect = true;

            }
        }

        else
        {
            planeRingParent.SetActive(false);
            transportParent.SetActive(false);
            collectParent.SetActive(false);
        }


        //wolf chase level
        if (Lvl == 6)
        {
            for (int i = 0; i < colliderOBJs.Count; i++)
            {
                colliderOBJs[i].convex = true;

                //rbOBJs[i].isKinematic = false;

                //if tag is object on top, set rb kinematic to false

                if (colliderOBJs[i].tag == "onTop")
                {
                    //rbOBJs[i].isKinematic = false;
                }
            }

            bumperParent.SetActive(false);


            mainDoor.transform.eulerAngles = new Vector3(0, 0, 0);
            bedroomDoor.transform.eulerAngles = new Vector3(0, 0, 0);
            kitchenDoor.transform.eulerAngles = new Vector3(0, 0, 0);


            playerParent.SetActive(true);

            playerCam.SetActive(true);

            player.SetActive(true);

            detective.SetActive(false);


            if (!escapeCollect)
            {
                player.transform.position = EscapeStartPos.transform.position;

                escapeCollect = true;

            }


            wolf.SetActive(true);

            plane.SetActive(false);


        }

        else
        {
            for (int i = 0; i < colliderOBJs.Count; i++)
            {
                // colliderOBJs[i].convex = false;

                // rbOBJs[i].isKinematic = false;
            }

            wolf.SetActive(false);
        }


        if (Lvl == 7)
        {
            for (int i = 0; i < colliderOBJs.Count; i++)
            {
                // colliderOBJs[i].convex = false;

                rbOBJs[i].isKinematic = false;
            }



        }


        if (detective.activeSelf)
        {
            doorBlock.SetActive(false);
        }

        else
        {
            doorBlock.SetActive(true);
        }



        // if (Time.timeScale == 0)
        if (data.isPaused)
        {
            if (Lvl == 2) //close door level
            {
                motherGoat.SetActive(true);
                motherLeaveCam.SetActive(true);

                playerCam.SetActive(false);

                cutsceneText.SetText(cutsceneTexts[0]);

                cutsceneBars.SetActive(true);
                textarea.SetActive(true);
            }

            if (Lvl == 3) //plane level - voice
            {
              
                wolfVoiceCam.SetActive(true);

                playerCam.SetActive(false);

                cutsceneText.SetText(cutsceneTexts[1]); //change

                cutsceneBars.SetActive(true);
                textarea.SetActive(true);
            }

            if (Lvl == 4) //transport level - hand
            {
                // motherGoat.SetActive(true);
                wolfVoiceCam.SetActive(true);

                playerCam.SetActive(false);

                cutsceneText.SetText(cutsceneTexts[3]); //change

                cutsceneBars.SetActive(true);
                textarea.SetActive(true);
            }

            if (Lvl == 5) //collect level - feet
            {
                // motherGoat.SetActive(true);
                wolfVoiceCam.SetActive(true);

                playerCam.SetActive(false);

                cutsceneText.SetText(cutsceneTexts[5]); //change

                cutsceneBars.SetActive(true);
                textarea.SetActive(true);
            }

            if (Lvl == 7)
            {
                //mother goat cutscene

                //adjust these
                motherGoat.SetActive(true);
                motherLeaveCam.SetActive(true);
                motherGoat.transform.position = motherGoatPos.transform.position;
                playerCam.SetActive(false);

                //cutsceneText.SetText(cutsceneTexts[7]); //change

                cutsceneBars.SetActive(true);
                textarea.SetActive(true);
            }
        }

        else if (!data.isPaused)
        {
            motherGoat.SetActive(false);
            timer = 0;
        }

        if (data.endCollect && data.endPlane && data.endTransport)
        {
            if (!data.startedHide)
            {
                Lvl = 6;
                data.startedHide = true;
            }
        }

        if (Lvl == 3)
        {
            timer += 1;

            if (timer > camSwitch/2 && timer < camSwitch)
            {
                cutsceneText.SetText(cutsceneTexts[2]); 
            }

            if (timer > camSwitch)
            {
                data.isPaused = false;

                PlayLevel();
            }
        }

        else if (Lvl == 4)
        {
            timer += 1;

            if (timer > camSwitch / 2 && timer < camSwitch)
            {
                cutsceneText.SetText(cutsceneTexts[4]); //change
            }

            if (timer > camSwitch)
            {
                data.isPaused = false;

                PlayLevel();
            }
        }



        else if (Lvl == 5)
        {
            timer += 1;

            if (timer > camSwitch / 2 && timer < camSwitch)
            {
                cutsceneText.SetText(cutsceneTexts[6]); //
            }

            if (timer > camSwitch)
            {
                data.isPaused = false;

                PlayLevel();
            }
        }


        if (data.endCollect && data.endPlane && data.endTransport)
        {
            if (!data.startedHide)
            {
                Lvl = 6;
                data.startedHide = true;

                playerCam.SetActive(true);
                player.SetActive(true);
            }
        }

        if (finalType != 0)
        {
            if (motherFinal != null)
            {
                motherFinal.finalType = finalType;
            }

            if (wolfFinal != null)
            {
                wolfFinal.finalType = finalType;
            }

            data.finalType = finalType;
        }


        //missions

        if (Lvl == 1) //detective
        {
            curMission.SetText("Search for clues");

            interactable.SetActive(true);
        }

        else
        {
            interactable.SetActive(false);
        }

        if (Lvl == 2)
        {
            if (!goneToDoor)
            {
                curMission.SetText(missionTexts[0]);
            }

            else
            {
                curMission.SetText(missionTexts[1]);
            }
        }

        if (Lvl == 3)
        {
            curMission.SetText(missionTexts[2]);
        }

        if (Lvl == 4)
        {
            curMission.SetText(missionTexts[3]);
        }

        if (Lvl == 5)
        {
            curMission.SetText(missionTexts[4]);
        }

        if (Lvl == 6)
        {
            curMission.SetText(missionTexts[5]);
        }
    }


    public void PlayLevel()
    {
        motherLeaveCam.SetActive(false);
        wolfVoiceCam.SetActive(false);

        playerCam.SetActive(true);

        cutsceneText.SetText("");

        cutsceneBars.SetActive(false);
        textarea.SetActive(false);

        motherGoat.SetActive(false);

        timer = 0;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (Lvl == 2)
        {
            if (other.gameObject.tag == "Player")
            {
                goneToDoor = true;
                curMission.SetText(missionTexts[1]);
            }
        }
    }

}

public static class data
{
    public static int lvlNum = 0;

    public static bool isPaused;
    public static bool endFirst;


    public static bool endPlane;
    public static bool endTransport;
    public static bool endCollect;

    public static bool startedHide;
    public static bool endHide;


    public static int finalType;

    public static bool started;


    public static string chosenVoice;
    public static string chosenHands;
    public static string chosenFeet;

}