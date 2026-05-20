using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cannon : MonoBehaviour
{

    public GameObject ui;


    public float TimeToWait = 1f;


    public Player player;
    public Rigidbody rb;
    public Renderer rend;

    public float launchForce;

    public float launchForceUp;
    public float launchForceAlong;


    public Vector3 launchDir;

    public GameObject playerCam;

    public CinemachineFreeLook cam;
    public GameObject combatLookAt;

    public GameObject cannonCam;

    public Transform firePoint;

    public GameObject movable;
    public Rigidbody rbMove;


    public float launchForceOBJ_Forward;
    public float launchForceOBJ_Up;

    public float newPlayerSpeed;
    public float origPlayerSpeed;

    public PhysicMaterial objMat;
    public float highFriction = 1;

    // Start is called before the first frame update
    void Start()
    {
       // player = FindObjectOfType<Player>();

        rb = player.gameObject.GetComponent<Rigidbody>();

        ui.SetActive(false);

        // playerCam = FindObjectOfType<Camera>().gameObject;

        cannonCam.SetActive(false);

        origPlayerSpeed = player.moveSpeed;


        if (launchForceAlong == 0)
        {
            launchForceAlong = newPlayerSpeed;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (ui != null)
        {
            ui.transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));
        }


        if (ui.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                UI_ButtonPressed();
            }
        }
    }

    public void UI_ButtonPressed()
    {
        //player enters cannon 

        //^remove player model + control, cam snap to cannon

        //after x time, launch player

        //  rend.enabled = false;

        rb.velocity = Vector3.zero;
        player.gameObject.SetActive(false);

      //  cam.LookAt = gameObject.transform;

        playerCam.SetActive(false);
        cannonCam.SetActive(true);
        StartCoroutine(LaunchDelay());

        ui.SetActive(false);
    }

    public IEnumerator LaunchDelay()
    {
        yield return new WaitForSeconds(TimeToWait);

        //rb.AddForce(launchDir * launchForce, ForceMode.Impulse);

        player.transform.position = firePoint.position; 

        player.gameObject.SetActive(true);
        //   cam.LookAt = combatLookAt.transform;
        //   player.fromCannon = true;

        playerCam.SetActive(true);
        cannonCam.SetActive(false);

        //rb.AddForce(transform.forward * launchForce, ForceMode.Impulse);

        //rb.AddForce(transform.up * launchForce, ForceMode.Impulse);



        // yield return new WaitForSeconds(0.1f);

        player.moveSpeed = newPlayerSpeed;

        rb.AddForce(transform.up * launchForceUp, ForceMode.Impulse);

       // yield return new WaitForSeconds(0.1f);

        rb.AddForce(transform.forward * launchForceAlong, ForceMode.Impulse);

        Debug.Log("launched");

        //  rend.enabled = true;
        //  player.gameObject.SetActive(true);

        yield return new WaitForSeconds(0.2f);

        player.fromCannon = true;

      //  player.moveSpeed = origPlayerSpeed;
    }


    public void LaunchOBJ()
    {

        rbMove.velocity = Vector3.zero;

        movable.transform.position = firePoint.position;

        rbMove.AddForce(transform.forward * launchForceOBJ_Forward, ForceMode.Impulse);
        rbMove.AddForce(transform.up * launchForceOBJ_Up, ForceMode.Impulse);

        Debug.Log("launched obj");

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

        if (other.gameObject.tag == "movable")
        {
            //launch obj

            LaunchOBJ();

            objMat.dynamicFriction = highFriction;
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
}
