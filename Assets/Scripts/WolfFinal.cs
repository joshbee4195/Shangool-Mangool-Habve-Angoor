using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WolfFinal : MonoBehaviour
{

    public int finalType;

    public Player player;

    public Animator anim;

    public float speed;

    public float minDist = 5f;

    public int attackInterval = 800;

    public int hp;

    public bool dead;

    public bool spawnedGoats;


    public GameObject shangool;
    public GameObject mangool;

    public Transform spawn;
    public Transform spawn2;

    public bool rockPhase;

    public float resetTime = 1f;

    public GameObject objCanvas;

    public bool motherIn;

    public int rocks;
    public int rockThresh;

    public GameObject endScreen;


    public int timer;
    public int endThresh = 500;

    // Start is called before the first frame update
    void Start()
    {
        finalType = data.finalType;
    }

    // Update is called once per frame
    void Update()
    {
        //type 1 is fight, type 2 is sleep and cut open

        if (finalType == 1)
        {
            if (hp > 0)
            {

                //transform.LookAt(player.transform.position);

                transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));

                /*
                if (Time.frameCount % attackInterval == 0)
                {
                    anim.SetInteger("action", 3);

                    StartCoroutine(resetAttack());
                }


                //transform.LookAt(player.transform.position);

                transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));
                */
            }

            if (hp <= 0)
            {
                anim.SetInteger("action", 5);

                dead = true;
            }


            if (dead)
            {
                if (!spawnedGoats)
                {

                    //Instantiate(shangool, spawn.transform.position, Quaternion.identity);
                   // Instantiate(mangool, spawn.transform.position, Quaternion.identity);

                    mangool.SetActive(true);
                    shangool.SetActive(true);
                  //  player.curMission.SetText(player.missionTexts[2]);

                    spawnedGoats = true;
                }
            }


            if (spawnedGoats)
            {
                timer += 1;

                if (timer > endThresh)
                {
                    endScreen.SetActive(true);
                    data.isPaused = true;
                }
            }
        }

        else //sleep
        {
            anim.SetInteger("action", 4);

            if (dead)
            {
                if (!spawnedGoats)
                {

                    // Instantiate(shangool, spawn.transform.position, Quaternion.identity);
                    //  Instantiate(mangool, spawn2.transform.position, Quaternion.identity);

                    mangool.SetActive(true);
                    shangool.SetActive(true);
                    player.curMission.SetText(player.missionTexts[2]);
                    spawnedGoats = true;
                }
            }

            if (spawnedGoats)
            {
                rockPhase = true;
            }
        }


        if (motherIn)
        {
            if (finalType == 1)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {


                    hp -= 1;  // = true;
                }
            }

            else
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    anim.SetInteger("action", 4);

                    StartCoroutine(player.resetAnim());

                    dead = true;
                }
            }
        }

        if (rocks >= rockThresh)
        {
            //end game
            endScreen.SetActive(true);
            data.isPaused = true;
        }

        if (spawnedGoats)
        {
            objCanvas.SetActive(false);
        }
        
    }

    public IEnumerator resetAttack()
    {
        yield return new WaitForSeconds(resetTime);

        anim.SetInteger("action", 1);
    }

    public void OnTriggerEnter(Collider other)
    {

        //need to change


        if (other.gameObject.tag == "Mother")
        {
            if (finalType == 1 && hp > 0)
            {
                anim.SetInteger("action", 3);

                StartCoroutine(resetAttack());
                // hp -= 1;
            }
        }

        //

        if (finalType == 2) //if wolf sleeping
        {
            if (other.gameObject.tag == "Mother")
            {


                motherIn = true;

                if (!spawnedGoats)
                {
                    objCanvas.SetActive(true);
                }
               
            }
        }

        if (finalType == 1)
        {
            if (other.gameObject.tag == "Mother")
            {
                motherIn = true;


                if (Input.GetKeyDown(KeyCode.E))
                {


                  //  hp -= 1;  // = true;
                }
            }
        }


        if (other.gameObject.tag == "finalRock")
        {
            rocks += 1;
            Destroy(other.gameObject);
        }

    }


    public void OnTriggerExit(Collider other)
    {
        if (finalType == 2)
        {
            if (other.gameObject.tag == "Mother")
            {
                objCanvas.SetActive(false);

                motherIn = false;
            }
        }

        if (finalType == 1)
        {
            if (other.gameObject.tag == "Mother")
            {
               
                motherIn = false;
            }

        }
    }


}
