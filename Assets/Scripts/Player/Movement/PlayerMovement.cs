using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;
using UnityEngine.Experimental.AI;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private AudioClip walkSoundClip;

    private AudioSource audioSource;

    [Header("Movement")]
    private float MoveSpeed;
    public float walkSpeed;
    public float sprintSpeed;
    public float slideSpeed;

    private float desiredMoveSpeed;
    private float lastDesiredMoveSpeed;

    [Header("Jumping")]
    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    private bool readyToJump;

    [Header("Crouching")]
    public float crouchSpeed;
    public float crouchYScale;
    private float startYScale;

    public float GroundDrag;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode sprintKey = KeyCode.LeftShift;
    public KeyCode crouchKey = KeyCode.LeftControl;

    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask WhatIsGround;
    public bool grounded;

    [Header("Slope Handling")]
    public float maxSlopeAngle;
    private RaycastHit slopeHit;
    private bool exitingSlope;

    [Header("Debug")]

    public Text moveStateText;
    public bool DisplayDebugText;

    public Transform Orientation;
    private PlayerSlide playerSlide;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    Rigidbody rb;

    public bool Freeze = false;

    public MovementState State;
    public enum MovementState
    {
        walking,
        sprinting,
        slide,
        crouching,
        air
    }

    public bool sliding;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        playerSlide = GetComponent<PlayerSlide>();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        readyToJump = true;

        startYScale = transform.localScale.y;
    }

    private void FixedUpdate()
    {
        //ground Check
        grounded = Physics.Raycast(new Vector3(transform.position.x, transform.position.y + 1.8f, transform.position.z), Vector3.down, playerHeight * 0.5f, WhatIsGround);
        MovePlayer();
    }

    private void Update()
    {
        if(Freeze == false){
            MyInput();
        }
        
        SpeedControl();
        StateHandler();

        //handle drag
        if (grounded)
            rb.linearDamping = GroundDrag;
        else
            rb.linearDamping = 0;
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        // Activate Jump
        if (Input.GetKey(jumpKey) && readyToJump && grounded)
        {
            readyToJump = false;

            Jump();

            Invoke(nameof(resetJump), jumpCooldown);
        }

        // Crouch
        if (Input.GetKeyDown(crouchKey))
        {
            transform.localScale = new Vector3(transform.localScale.x, crouchYScale, transform.localScale.z);
            rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
        }

        // Stop Crouch
        if (Input.GetKeyUp(crouchKey))
        {
            transform.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);
        }
    }

    private void StateHandler()
    {
        // Mode - Sliding
        if (sliding)
        {
            State = MovementState.slide;

            if (OnSlope() && rb.linearVelocity.y < 0.1f)
                desiredMoveSpeed = slideSpeed;
            else
                desiredMoveSpeed = sprintSpeed;
        }

        // Mode - Crouching
        else if (Input.GetKey(crouchKey))
        {
            State = MovementState.crouching;
            desiredMoveSpeed = crouchSpeed;
        }

        // Mode - Sprinting
        else if (grounded && Input.GetKey(sprintKey))
        {
            State = MovementState.sprinting;
            desiredMoveSpeed = sprintSpeed;
        }

        // Mode - Walking
        else if (grounded)
        {
            State = MovementState.walking;
            desiredMoveSpeed = walkSpeed;
        }

        // Mode - Air
        else if (!grounded)
        {
            State = MovementState.air;
        }

        // Check if desiredMoveSpeed has changed drastically
        if (Mathf.Abs(desiredMoveSpeed - lastDesiredMoveSpeed) > 8f && MoveSpeed != 0)
        {
            StopAllCoroutines();
            StartCoroutine(SmoothlyLerpMoveSpeed());
        }
        else
        {
            MoveSpeed = desiredMoveSpeed;
        }

        lastDesiredMoveSpeed = desiredMoveSpeed;

    }

    private IEnumerator SmoothlyLerpMoveSpeed()
    {
        // smoothly lerp movement speed to desired value
        float time = 0;
        float difference = Mathf.Abs(desiredMoveSpeed - MoveSpeed);
        float startValue = MoveSpeed;

        while ((time < difference) && OnSlope())
        {
            MoveSpeed = Mathf.Lerp(startValue, desiredMoveSpeed, (time / difference) * 20);
            time += Time.deltaTime;
            yield return null;
        }
        while (time < difference)
        {
            MoveSpeed = Mathf.Lerp(startValue, desiredMoveSpeed, time / difference);
            time += Time.deltaTime;
            yield return null;
        }

        MoveSpeed = desiredMoveSpeed;
    }

    private void MovePlayer()
    {
        // Calculate Mov Direction
        moveDirection = Orientation.forward * verticalInput + Orientation.right * horizontalInput;

        // On Slope
        if (OnSlope() && !exitingSlope)
        {
            rb.AddForce(GetSlopeMoveDirection(moveDirection) * MoveSpeed * 20f, ForceMode.Force);

            if (rb.linearVelocity.y > 0)
            {
                rb.AddForce(Vector3.down * 80f, ForceMode.Force);
            }
        }

        // On Ground
        else if (grounded)
        {
            rb.AddForce(moveDirection.normalized * MoveSpeed * 10f, ForceMode.Force);
        }
        else if (!grounded)
        {
            rb.AddForce(moveDirection.normalized * MoveSpeed * 10f * airMultiplier, ForceMode.Force);
        }

        // Turn Gravity off while On Slope
            rb.useGravity = !OnSlope();
    }
    private void SpeedControl()
    {
        // Limiting Speed on Slope
        if (OnSlope())
        {
            if (rb.linearVelocity.magnitude > MoveSpeed)
                rb.linearVelocity = rb.linearVelocity.normalized * MoveSpeed;
        }

        else
        {
            Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            // limit velocity if needed
            if (flatVel.magnitude > MoveSpeed)
            {
                Vector3 limitedflatVel = flatVel.normalized * MoveSpeed;
                rb.linearVelocity = new Vector3(limitedflatVel.x, rb.linearVelocity.y, limitedflatVel.z);
            }
        }
    }

    private void Jump()
    {
        exitingSlope = true;

        // reset y velocity
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    private void resetJump()
    {
        readyToJump = true;
        exitingSlope = false;
    }

    public bool OnSlope()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight * 0.5f + 0.4f))
        {
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < maxSlopeAngle && angle != 0;
        }

        return false;
    }

    public Vector3 GetSlopeMoveDirection(Vector3 direction)
    {
        return Vector3.ProjectOnPlane(direction, slopeHit.normal).normalized;
    }
}
