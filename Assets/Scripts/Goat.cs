using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Goat : MonoBehaviour
{

    public int ID;

    public GameControl control;

    public float speed;


    public Transform[] runawayPoints;
    public Transform targetPoint;

    public bool chosen;

    public float minDist = 0.5f;


    public int timer;

    public int MotherLeaveThresh = 200;

    public Animator anim;

    public Transform toHousePoint;
    public Transform runInHousePoint;
    public Transform habvePoint;

    public GameObject habveNPC;

    public bool movedToHouse;

    public float habveSpeed;
    public float habveThresh = 0.5f;

    public Transform lvl2Pos; //door
    public Transform lvl3Pos; //plane
    public Transform lvl4Pos; //transport
    public Transform lvl5Pos; //collect

    public Player player;

    // Start is called before the first frame update
    void Start()
    {
        if (ID != 3)
        {
            targetPoint = runawayPoints[Random.Range(0, runawayPoints.Length - 1)];
            chosen = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (control.Lvl == 6) //wolf enter level
        {
            //run away

            //choose random point, run to it

            if (!chosen)
            {
                newRunawayPoint();
            }

            anim.SetInteger("action", 3);
            //if (transform.position != targetPoint.transform.position)
            if (Vector3.Distance(transform.position, targetPoint.position) > minDist)
            {
                transform.LookAt(targetPoint.transform.position);
                transform.position += transform.forward * speed * Time.deltaTime;
            }

            else
            {
                chosen = false;
            }
        }

        if (control.Lvl != 6)
        {
            if (ID != 3)
            {
                transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));
            }
        }

        if (control.Lvl == 2)
        {
            if (ID != 3) //shangool + mangool
            {
                anim.SetInteger("action", 1);

                transform.position = lvl2Pos.transform.position;
            }
        }

        if (control.Lvl == 3)
        {
            if (ID != 3) //shangool + mangool
            {
                anim.SetInteger("action", 1);

                transform.position = lvl3Pos.transform.position;
            }
        }

        if (control.Lvl == 4)
        {
            if (ID != 3) //shangool + mangool
            {
                anim.SetInteger("action", 1);

                transform.position = lvl4Pos.transform.position;
            }
        }

        if (control.Lvl == 5)
        {
            if (ID != 3) //shangool + mangool
            {
                anim.SetInteger("action", 1);

                transform.position = lvl5Pos.transform.position;
            }
        }

        if (control.Lvl == 2)
        {
            if (ID == 3) //mother goat
            {
                timer += 1;

                if (timer > MotherLeaveThresh)
                {
                    //turns + leaves
                    anim.SetInteger("action", 3); //run

                    transform.LookAt(targetPoint.transform.position);
                    transform.position += transform.forward * speed * Time.deltaTime;

                    if (Vector3.Distance(transform.position, targetPoint.position) < minDist)
                    {

                        timer = 0;

                        data.isPaused = false;

                        control.PlayLevel();
                    }

                  
                }

                else
                {
                    anim.SetInteger("action", 1);


                }
            }
        }

        if (control.Lvl == 7)
        {
            if (ID == 3)
            {
                timer += 1;

                if (!movedToHouse)
                {
                    transform.position = toHousePoint.transform.position;

                    movedToHouse = true;
                }

                transform.LookAt(runInHousePoint.transform.position);
                transform.position += transform.forward * speed * Time.deltaTime;

                anim.SetInteger("action", 3); //run

                if (timer < MotherLeaveThresh)
                {
                    control.cutsceneText.SetText(control.cutsceneTexts[7]); //
                }

                if (timer > MotherLeaveThresh && timer < MotherLeaveThresh * 2)
                {
                    control.cutsceneText.SetText(control.cutsceneTexts[8]); //
                }

                if (timer > MotherLeaveThresh * 2 && timer < MotherLeaveThresh * 3)
                {
                    anim.SetInteger("action", 1);

                    //move in 'player'

                    control.cutsceneText.SetText(control.cutsceneTexts[9]); //

                    habveNPC.SetActive(true);

                    if (Vector3.Distance(habveNPC.transform.position, habvePoint.transform.position) > habveThresh)
                    {
                        habveNPC.transform.position += habveNPC.transform.forward * habveSpeed;
                    }
                  

                }


                if (timer > MotherLeaveThresh * 3 && timer < MotherLeaveThresh * 4)
                {


                    //adapt to what happened in game
                   // string newText = "The wolf tricked us with " + control.chosenVoice + ", " + control.chosenHands + " and used " + control.chosenFeet;
                    string newText = "The wolf tricked us with " + data.chosenVoice + ", " + data.chosenHands + " and used " + data.chosenFeet;

                    control.cutsceneText.SetText(newText); //


                }

                if (timer > MotherLeaveThresh * 4 && timer < MotherLeaveThresh * 5)
                {
                    control.cutsceneText.SetText(control.cutsceneTexts[11]); //
                }

                if (timer > MotherLeaveThresh * 5 && timer < MotherLeaveThresh * 6)
                {
                    control.cutsceneText.SetText(control.cutsceneTexts[12]); //
                }


                if (timer > MotherLeaveThresh * 6)
                { 
                    data.endHide = true;

                    control.PlayLevel();

                    data.isPaused = false;
                    control.Lvl = 1;


                }
            }
        }
    }

    public void playLevel()
    {

    }

    public void newRunawayPoint()
    {
        targetPoint = runawayPoints[Random.Range(0, runawayPoints.Length - 1)];
        chosen = true;
    }


}
