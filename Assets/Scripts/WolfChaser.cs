using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WolfChaser : MonoBehaviour
{

    public GameObject Shangool;
    public GameObject Mangool;
    public GameObject player;

    public float speed;

    public Animator anim;


    public GameControl gameControl;

    public GameObject target;

    public float launchForce;

    public Transform enterMark;
    public bool reachedEnter;
    public float minDist = 0.5f;

    public GameObject doorHandle1;
    public GameObject doorHandle2;

    // Start is called before the first frame update
    void Start()
    {
        gameControl = FindObjectOfType<GameControl>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Shangool.activeSelf)
        {
            target = Shangool;
        }

        else if (Mangool.activeSelf)
        {
            target = Mangool;
        }

        else
        {
            target = player;
        }

        if (!reachedEnter)
        {
            transform.position += transform.forward * speed * Time.deltaTime;
        }

        else
        {
            Movement();
        }

        if (Vector3.Distance(transform.position, enterMark.position) < minDist)
        {
            reachedEnter = true;
        }
    }


    public void Movement()
    {

        Vector3 targetPos = new Vector3(target.transform.position.x, transform.position.y, target.transform.position.z);
        //transform.LookAt(target.transform.position);
        transform.LookAt(targetPos);

        transform.position += transform.forward * speed * Time.deltaTime;
    }


    public void OnTriggerEnter(Collider other)
    {

        if (other.GetComponent<Rigidbody>() != null)
        {
            Rigidbody otherRB = other.GetComponent<Rigidbody>();


            if (gameControl.rbOBJs.Contains(otherRB)) //tag or layer?
            {
                //change rigidbody

                otherRB.isKinematic = false;

                //add force
                otherRB.AddForce(transform.forward * launchForce, ForceMode.Impulse);

                if (doorHandle1 != null)
                {
                    Destroy(doorHandle1);
                    Destroy(doorHandle2);

                }
            }
        }


        if (other.GetComponent<OnTopParent>() != null)
        {
            OnTopParent objParent = other.GetComponent<OnTopParent>();

            objParent.pushed = true;
        }


        if (other.gameObject.tag == "goat")
        {

            Debug.Log("Caught goat");

            other.gameObject.SetActive(false);

        }


        if (other.gameObject.tag == "Player")
        {
            //reset room

            data.lvlNum = 6;
            string currentSceneName = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(currentSceneName);

            gameControl.Lvl = 6;
        }
      
    }
}
