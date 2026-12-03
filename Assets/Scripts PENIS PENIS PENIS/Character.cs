using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Character : MonoBehaviour
{


    [Header("Sound")]
    [SerializeField] private AudioSource JumpSoundSource;
    [SerializeField] private AudioSource GloveOnSoundSource;
    [SerializeField] private AudioSource LandingSoundSource;//Doesn't play right now
    //Adam done with sounds
    public static event Action CanBreakWalls;
    private void OnTriggerEnter(Collider other){
        if (other.gameObject.name == "WallBreakPowerUp"){
            CanBreakWalls?.Invoke();
        }
    }
    //Adam done
    [Header("Movement")]
    private float moveSpeed;
    public float walkSpeed;
    public float sprintSpeed;
    public float slideSpeed;

    private float desiredMoveSpeed;
    private float lastDesiredMoveSpeed;

    [SerializeField] public GameObject hand;
    public bool hahoohooagagagaga;
    public float handbwove = 0;


    public float groundDrag;

    public float jumpForce;
    public float airMultiplier;
    private bool readyToJump;

    [Header("Size")]
    public float crouchSpeed;
    public float crouchYScale;
    private float startYScale;

    public bool youSmallNow = false;
    public float smallFactor = 10;
    [SerializeField] public GameObject Pod;




    [Header("Keybinds")]


    
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode sprintKey = KeyCode.LeftShift;
    public KeyCode crouchKey = KeyCode.LeftControl;



    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    public bool grounded;
    private int zeroCounter = 0;

    [Header("Slope Handling")]
    public float maxSlopeAngle;
    private RaycastHit slopeHit;

    public bool PlayerFrozen;
    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    Rigidbody rb;
    [SerializeField] GameObject pod;

    public MovementState state;

    public enum MovementState
    {
        walking,
        sprinting,
        crouching,
        sliding,
        air
    }

    public bool sliding;




    private void Start()
    {

        PlayerFrozen = true;
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    
        readyToJump = true;

        startYScale = transform.localScale.y;


    }

    private void Update()
    {

        


            grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.7f * transform.localScale.y, whatIsGround);

        MyInput();
        SpeedControl();
        StateHandler();
        
        if (grounded)
        {
            
            rb.linearDamping = groundDrag;
            ResetJump();


        }
        else
        {
            rb.linearDamping = 0;
            readyToJump = false;
        }


    }


    private void FixedUpdate()
    {
        MovePlayer();
        if (Mathf.Approximately(rb.linearVelocity.y, 0f))
        {
            if(zeroCounter < 3)
            {
                zeroCounter++;
            }

            if(zeroCounter >= 3) {

                readyToJump = true;
            }

        }
        else
        {
            zeroCounter = 0;
        }


        if (Input.GetKey(sprintKey))
        {
            if(handbwove > 4)
            {
                hahoohooagagagaga = true;
            }
            if(handbwove < -4)
            {
                hahoohooagagagaga = false;
            }

            if(hahoohooagagagaga)
            {
                handbwove--;
            }

            else //if (!hahoohooagagagaga)
            {
                handbwove++;
            }
            


        }
        else
        {
            handbwove = 0;

        }
        Vector3 currentRotation = hand.transform.eulerAngles;
        currentRotation.z = handbwove;
        hand.transform.eulerAngles = currentRotation;




        if(Pod.activeInHierarchy && youSmallNow)
        {
            ShrinkPlayer();
        }

    }

    private void MyInput()
    {

        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");



        // jump stuff

        
        if(Input.GetKeyDown(jumpKey) && readyToJump)
        {
            // if (grounded){
            //     Debug.Log("Should jump");
            // }
            readyToJump = false;
            JumpSoundSource.Play();
            Jump();



            //Invoke(nameof(ResetJump), jumpCooldown);
        }


        //crouching
        if(Input.GetKeyDown(crouchKey))
        {
            transform.localScale = new Vector3(transform.localScale.x, crouchYScale, transform.localScale.z);
            rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
        }

        //uncrouching
        if (Input.GetKeyUp(crouchKey))
        {
            transform.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);

        }

        // debug shrink

        if( Input.GetKeyDown(KeyCode.G))
        {

            ShrinkPlayer();
        }

    }
    
    public void ShrinkPlayer()
    {

        if (youSmallNow)
        {
            youSmallNow = false;
            crouchYScale *= smallFactor;
            startYScale *= smallFactor;
            transform.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);

        }

        else
        {
            youSmallNow = true;
            crouchYScale /= smallFactor;
            startYScale /= smallFactor;
            transform.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);

        }
    }


    private void StateHandler()
    {


        // Mode - Sliding
        if(sliding)
        {
            state = MovementState.sliding;

            if(onSlope())
            {
                desiredMoveSpeed = slideSpeed;
            }

            else
            {
                desiredMoveSpeed = sprintSpeed;
            }

        }




        // Mode - Crouching
        else if(Input.GetKey(crouchKey))
        {
            state = MovementState.crouching;
            desiredMoveSpeed = crouchSpeed;
        }




        // Mode - sprinting
        else if(grounded && Input.GetKey(sprintKey))
        {
            state = MovementState.sprinting;
            desiredMoveSpeed = sprintSpeed;

            


        }
        // Mode - Walking

        else if(grounded)
        {
            state = MovementState.walking;
            desiredMoveSpeed = walkSpeed;
        }

        // Mode - Air
        else
        {
            state = MovementState.air;
        }

        // check if desiredMoveSpeed has changed drastically

        if (MathF.Abs(desiredMoveSpeed - lastDesiredMoveSpeed) > 4 && moveSpeed != 0)
        {
            StopAllCoroutines();
            StartCoroutine(SmoothlyLerpMoveSpeed());
        }

        else
        {
            moveSpeed = desiredMoveSpeed;
        }


            lastDesiredMoveSpeed = desiredMoveSpeed;

    }

    private IEnumerator SmoothlyLerpMoveSpeed()
    {
        // smoothly lerp movementSpeed to desired value
        float time = 0;
        float difference = MathF.Abs(desiredMoveSpeed - moveSpeed);
        float startValue = moveSpeed;

        while (time < difference)
        {
            moveSpeed = Mathf.Lerp(startValue, desiredMoveSpeed, time / difference);
            time += Time.deltaTime;
            yield return null;
        }

        moveSpeed = desiredMoveSpeed;



    }


    private void MovePlayer()
    {
        // Calc movement direction
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
    
        if (onSlope())
        {
            rb.AddForce(GetSlopeMoveDirection(moveDirection) * desiredMoveSpeed * 10f, ForceMode.Force);
        }



        // Apply force
        else if(grounded)
        {
            rb.AddForce(moveDirection.normalized * desiredMoveSpeed * 10f, ForceMode.Force);
        }

        // in air
        else if(!grounded)
        {
            rb.AddForce(moveDirection.normalized * desiredMoveSpeed * 10f * airMultiplier, ForceMode.Force);

        }


    }


    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if(flatVel.magnitude > desiredMoveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * desiredMoveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }


    }

    private void Jump()
    {
        // Reset Y velocity

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }


    private void ResetJump()
    {
        if (grounded)
        {
            readyToJump = true;
        }
    }


    public bool onSlope()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight * 0.7f * transform.localScale.y))
        {
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < maxSlopeAngle && angle != 0;
        }

        return false;

    }


    public Vector3 GetSlopeMoveDirection(Vector3 direction)
    {
        return Vector3.ProjectOnPlane(moveDirection, slopeHit.normal).normalized;
    }












}