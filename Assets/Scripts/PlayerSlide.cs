using UnityEngine;

public class PlayerSlide : MonoBehaviour
{
    [Header("References")]
    public Transform Orientation;
    public Transform Player;
    private Rigidbody rb;
    private PlayerMovement playerMovement;

    [Header("Sliding")]
    public float slideForce;

    public float slideYScale;
    private float startYScale;


    [Header("Input")]
    public KeyCode slideKey = KeyCode.LeftControl;
    public float horizontalInput;
    public float verticalInput;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerMovement = GetComponent<PlayerMovement>();

        startYScale = Player.localScale.y;
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");


        if (Input.GetKeyDown(slideKey) && (horizontalInput != 0 || verticalInput != 0))
            StartSlide();

        if (Input.GetKeyUp(slideKey) && playerMovement.sliding)
            StopSlide();


    }

    private void FixedUpdate()
    {
        if (playerMovement.sliding)
            SlidingMovement();
    }

    public void StartSlide()
    {
        playerMovement.sliding = true;

        Player.localScale = new Vector3(Player.localScale.x, slideYScale, Player.localScale.z);
        rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
    }

    public void StopSlide()
    {
        playerMovement.sliding = false;

        Player.localScale = new Vector3(Player.localScale.x, startYScale, Player.localScale.z);

    }

    private void SlidingMovement()
    {
        Vector3 inputDirection = Orientation.forward * verticalInput + Orientation.right * horizontalInput;

        // sliding normal

        if (!playerMovement.OnSlope() || rb.linearVelocity.y > -0.1f)
        {

            rb.AddForce(inputDirection.normalized * slideForce, ForceMode.Force);

        }

        // sliding down a slope
        else
        {
            rb.AddForce(playerMovement.GetSlopeMoveDirection(inputDirection) * slideForce, ForceMode.Force);
        }
    }
}
