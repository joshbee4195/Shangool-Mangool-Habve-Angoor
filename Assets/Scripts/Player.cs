using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("Movement")]

    public int ID;

    public float moveSpeed;

    public float groundDrag;

    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    bool readyToJump;

    [HideInInspector] public float walkSpeed;
    [HideInInspector] public float sprintSpeed;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    public bool grounded;

    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    Rigidbody rb;

    public int hp = 5;

    public int Identifier;  //1 is amaze hub, 2 - pixel invaders, 3 is home distant

    public float wallRunSpeed;

    public bool wallRunning;

    public float origSpeed;


    public float bounceSpeed = 20f;           // Dash speed
    public float bounceDuration = 0.2f;       // How long the dash lasts
    public float bounceCooldown = 1f;         // Cooldown time between dashes

    public float maxBounceCooldown;
    public bool canBounce = true;
    // private Vector3 normalVelocity;

    public float BounceCallLeft;

    private float lastBounceTime = -Mathf.Infinity;

    public int bounce_ID;

    public Vector3 dashDirection;


    public bool secondJump;


    public bool fromCannon;

    public bool inPlane;
    public bool inGlide;

    public float floatRate;


    public bool canWallJump;

    private Vector3 _wallSurfaceNormal;

    public GameObject target;


    public int collectNum;

    //public float origMoveSpeed;
    public bool flyingFromCannon;


    public PhysicMaterial objMat;
    public float lowFriction;


    public PhysicMaterial playerMat;

    public float dynamicFriction;
    public float staticFriction;


    public Animator anim;

    public bool canWalkRun;

    public int attackCooldown = 300;

    public int finalType;

    public WolfFinal WolfFinal;

    public GameObject objCanvas;

    public string[] missionTexts;
    public TextMeshProUGUI curMission;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        readyToJump = true;


        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;

        origSpeed = moveSpeed;

        if (anim != null)
        {
            anim.SetInteger("action", 1);
        }

        finalType = data.finalType;


        if (gameObject.tag == "Mother")
        {
            if (finalType == 1)
            {
                curMission.SetText(missionTexts[0]);
            }

            else
            {
                curMission.SetText(missionTexts[1]);
            }
        }
    }

    private void Update()
    {
        // ground check
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.3f, whatIsGround);

        if (!data.isPaused)
        {
            MyInput();
        }
        
        SpeedControl();

        // handle drag
        if (grounded)
        {
          //  rb.drag = groundDrag;

            if (gameObject.tag == "Player")
            {
                playerMat.dynamicFriction = 1;
            }
        }

        else
        {
          //  rb.drag = 0;

            if (gameObject.tag == "Player")
            {
                playerMat.dynamicFriction = 0;
            }
        }


        if (wallRunning)
        {
          //  moveSpeed = wallRunSpeed;
        }

        else
        {
          //  moveSpeed = origSpeed;
        }


        if (fromCannon)
        {
            airMultiplier = 0;

            if (grounded)
            {
                moveSpeed = origSpeed;
                fromCannon = false;
            }
        }

        else
        {
            airMultiplier = 1;
        }

        if (inGlide)
        {
            //fall slower

            rb.useGravity = false;

            transform.position -= new Vector3(0, floatRate * Time.deltaTime, 0);

            if (grounded)
            {
                inGlide = false;
            }
        }

        else
        {
            rb.useGravity = true;
        }

        if (grounded)
        {
            canWallJump = false;
        }


        if (canWallJump)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {

                //wall jump

                //direction from player to wall?
                //push opposite components to move forward but away

                var heading = target.transform.position - transform.position;

                //rb.AddForce(new Vector3(0, 0, 0), ForceMode.Impulse);
                rb.AddForce(heading * jumpForce, ForceMode.Impulse);

                if (anim != null)
                {
                    anim.SetInteger("action", 2);
                }

                StartCoroutine(jumpResetAnim());

                canWallJump = false;
            }
        }


        if (gameObject.tag == "Mother")
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                //attack

                if (finalType == 1)
                {

                    anim.SetInteger("action", 4);

                    StartCoroutine(resetAnim());
                }
            }
        }
    }

    public IEnumerator resetAnim()
    {
        yield return new WaitForSeconds(0.05f);

        anim.SetInteger("action", 3);
    }


    public void OnCollisionEnter(Collision collision)
    {
        if (!grounded)
        {
            if (collision.gameObject.tag == "Wall")
            {
                //wall jump available

                // _wallSurfaceNormal = collision.collider.normal;

               // target = collision.gameObject;
              //  canWallJump = true;
            }
        }

        if (collision.gameObject.tag == "movable")
        {
            objMat.dynamicFriction = lowFriction;
        }
    }

    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            //wall jump available

            canWallJump = false;
        }

    }




    private void FixedUpdate()
    {
        MovePlayer();
    }



    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // when to jump

        if (gameObject.tag == "Player")
        {
            if ((Input.GetKeyDown(jumpKey) && readyToJump && grounded) || (Input.GetKeyDown(jumpKey) && readyToJump && secondJump))
            {
                readyToJump = false;

                Jump();

                Invoke(nameof(ResetJump), jumpCooldown);
            }
        }
        //if no movement

        if (horizontalInput == 0 && verticalInput == 0)
        {
            if (anim != null)
            {
                if (canWalkRun)
                {
                    anim.SetInteger("action", 1);
                }
            }
        }
    }

    private void MovePlayer()
    {
        // calculate movement direction
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        // moveDirection = orientation.right * horizontalInput;

        if (moveDirection.magnitude != 0)
        {
            if (anim != null)
            {
                if (canWalkRun)
                {
                    anim.SetInteger("action", 3);
                }
            }
        }

        // on ground
        if (grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);

            secondJump = true;
        }

        // in air
        else if (!grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);

            //  Debug.Log("in air");
        }

    }



    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        // limit velocity if needed
        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
    }

    private void Jump()
    {
        // reset y velocity
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);

        secondJump = false;
        if (anim != null)
        {
            anim.SetInteger("action", 2);

            canWalkRun = false;
        }

        StartCoroutine(jumpResetAnim());
    }

    public IEnumerator jumpResetAnim()
    {
        yield return new WaitForSeconds(0.2f);

        if (gameObject.tag == "Player")
        {
            anim.SetInteger("action", 3);

            canWalkRun = true;
        }
    }

    private void ResetJump()
    {
        readyToJump = true;
    }


    IEnumerator BouncePad()
    {
        lastBounceTime = Time.time;  // Record when bounce starts
        canBounce = false;

       

        if (bounce_ID == 1)
        {
             dashDirection = transform.up;
        }
        else if (bounce_ID == 2)
        {
             dashDirection = transform.forward;
        }
            float startTime = Time.time;

        // During bounce, move upward at full speed
        while (Time.time < startTime + bounceDuration)
        {
           // controller.Move(dashDirection * bounceSpeed * Time.deltaTime);

            transform.position += dashDirection * bounceSpeed * Time.deltaTime;
            yield return null;
        }

        // Deceleration phase: gradually reduce upward speed for a smoother transition
        float decelerationDuration = 0.3f; // Adjust for smoother/faster slowdown
        float decelStartTime = Time.time;
        while (Time.time < decelStartTime + decelerationDuration)
        {
            float t = (Time.time - decelStartTime) / decelerationDuration;
            float currentSpeed = Mathf.Lerp(bounceSpeed, 0, t);
            //controller.Move(dashDirection * currentSpeed * Time.deltaTime);

            transform.position += dashDirection * currentSpeed * Time.deltaTime;
            yield return null;
        }

        // Wait for cooldown before allowing next bounce
        yield return new WaitForSeconds(bounceCooldown);
        canBounce = true;
        bounce_ID = 0;
    }



    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "distant")
        {
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                //play that game
            }
        }


        if (other.gameObject.tag == "bounce")
        {
            if (gameObject.tag == "Player")
            {
                Debug.Log("bouncing");

                bounce_ID = 1;


                Bounce_OBJ b = other.gameObject.GetComponent<Bounce_OBJ>();

                bounceDuration = b.bounceDuration;
                bounceSpeed = b.bounceSpeed;

                //can get bounce object script to change bounce amounts

                StartCoroutine(BouncePad());
            }
        }

        if (other.gameObject.tag == "bounceSide")
        {
            Debug.Log("bouncing");

            bounce_ID = 2;
            StartCoroutine(BouncePad());
        }

        /*
        if (finalType == 2) //if wolf sleeping
        {
            if (other.gameObject.tag == "wolfFinal")
            {
                objCanvas.SetActive(true);

                if (Input.GetKeyDown(KeyCode.Mouse0))
                {
                    anim.SetInteger("action", 4);

                    StartCoroutine(resetAnim());

                    WolfFinal.dead = true;
                }
            }
        }

        if (finalType == 1)
        {
            if (other.gameObject.tag == "wolfFinal")
            {
             

                if (Input.GetKeyDown(KeyCode.Mouse0))
                {
                  

                    WolfFinal.hp -= 1;  // = true;
                }
            }
        }

        */
    }

    /*
    public void OnTriggerExit(Collider other)
    {
        if (finalType == 2)
        {
            if (other.gameObject.tag == "wolfFinal")
            {
                objCanvas.SetActive(false);

               
            }
        }
    }

    */

}



