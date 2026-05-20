using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaneController : MonoBehaviour
{

    public GameObject ui;



    public float TimeToWait = 1f;


    public Player player;
    public Rigidbody rb;
    public Renderer rend;

    public GameObject playerCam;

    
    public GameObject combatLookAt;

    public GameObject cannonCam;

    public Transform firePoint;


    public bool hasPlayer;


    public float speed;
    public float turnSpeed;


    public float lookSpeed = 3;
    private Vector3 rotation = Vector2.zero;

    // store desired rotation calculated in Update/Look and applied in FixedUpdate
    private Quaternion desiredRotation = Quaternion.identity;

    public Rigidbody planeRB;

    public GameObject propeller;
    public float rotSpeed;

    public Transform playerPoint;

    public Transform originPoint;

    private Quaternion initialRotation;


    public List<GameObject> cameras;


    public GameObject mainCam;

    public GameControl gameControl;

    // Start is called before the first frame update
    void Start()
    {
        //player = FindObjectOfType<Player>();

        rb = player.gameObject.GetComponent<Rigidbody>();

        ui.SetActive(false);

        //playerCam = FindObjectOfType<Camera>().gameObject;

        cannonCam.SetActive(false);

        originPoint.transform.position = transform.position;


        initialRotation = transform.rotation;

        gameControl = FindObjectOfType<GameControl>();

    }

    // Update is called once per frame
    void Update()
    {
        //move forward automatically

        //rotate up and down with mouse vertical

        //turn left and right with mouse horizontal



        //poss change speed to accel?
        if (ui != null)
        {
            ui.transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));
        }

        if (hasPlayer)
        {
          //  transform.position += -transform.right * speed * Time.deltaTime;

            Look();

            planeRB.isKinematic = false;

            propeller.transform.Rotate(new Vector3(rotSpeed, 0, 0));
        }

        else
        {
            planeRB.isKinematic = true;
        }


        //movement controls - using mouse


       // Look();

        if (ui.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                UI_ButtonPressed();
            }
        }
    }

    void FixedUpdate()
    {
        if (hasPlayer && planeRB != null)
        {
            // move using Rigidbody.MovePosition instead of changing transform.position
            Vector3 delta = -transform.right * speed * Time.fixedDeltaTime;
            planeRB.MovePosition(planeRB.position + delta);

            // apply rotation computed in Update via MoveRotation
            planeRB.MoveRotation(desiredRotation);
        }
    }

    public void Look() // Look rotation (UP down is Camera) (Left right is Transform rotation)
    {
        rotation.y += Input.GetAxis("Mouse X");
        rotation.z += -Input.GetAxis("Mouse Y");
        rotation.z = Mathf.Clamp(rotation.z, -15f, 15f);
        transform.eulerAngles = new Vector3(0, rotation.y, rotation.z) * lookSpeed;


        desiredRotation = Quaternion.Euler(0, rotation.y * lookSpeed, rotation.z * lookSpeed);
        transform.eulerAngles = new Vector3(0, rotation.y, rotation.z) * lookSpeed;


        if (mainCam != null)
        {
            mainCam.transform.localRotation = Quaternion.Euler(rotation.x * lookSpeed, 0, 0);
            // cannonCam.transform.localRotation = Quaternion.Euler(rotation.x * lookSpeed, 0, 0);
        }

    }

    public void UI_ButtonPressed()
    {
        //player enters plane 

        transform.eulerAngles = new Vector3(0, 0, 0);

        //^remove player model + control, cam snap to plane

        // reset rotation to original
        transform.rotation = initialRotation;
        desiredRotation = initialRotation;
        rotation = Vector3.zero; // reset input rotation state so it doesn't jump back to old values

        planeRB.isKinematic = false;
        hasPlayer = true;
        // stop any angular/linear motion
        if (planeRB != null)
        {
            planeRB.velocity = Vector3.zero;
            planeRB.angularVelocity = Vector3.zero;
            planeRB.rotation = initialRotation;
        }

     //  planeRB.velocity = Vector3.zero;

        player.inPlane = true;
        player.gameObject.SetActive(false);

        //  cam.LookAt = gameObject.transform;

        playerCam.SetActive(false);
        cannonCam.SetActive(true);
       
        ui.SetActive(false);

        hasPlayer = true;

        //transform.rotation = new Quaternion(0, 0, 0, 0);

       // transform.eulerAngles = new Vector3(0, 0, 0);
    }


    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (ui != null)
            {
                ui.SetActive(true);
            }
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (ui != null)
            {
                ui.SetActive(false);
            }
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (hasPlayer)
        {

            for (int i = 0; i < cameras.Count; i++)
            {
                cameras[i].SetActive(false);
            }


            //eject player

            Debug.Log(collision.gameObject.name);

            transform.eulerAngles = new Vector3(0, 0, 0);


            player.gameObject.SetActive(true);


            if (gameControl.Lvl == 3)
            {
                player.transform.position = gameControl.planeRingStartPos.transform.position;
            }

            else
            {
                player.transform.position = playerPoint.position;
            }

          

            playerCam.SetActive(true);
          //  cannonCam.SetActive(false);

            player.inPlane = false;
           // player.inGlide = true;
            hasPlayer = false;

            transform.position = originPoint.transform.position;

            //  transform.rotation = originPoint.transform.rotation;

            //  transform.rotation = new Quaternion(0, 0, 0, 0);

            StartCoroutine(CamReset());

        }
    }

    public IEnumerator CamReset()
    {
        yield return new WaitForSeconds(0.2f);

        for (int i = 0; i < cameras.Count; i++)
        {
            //cameras[i].SetActive(true);
        }

    }
}
