using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]

public class movement : MonoBehaviour
{
    // Movement variables
    public Vector3 targetVelocity = new Vector3();
    public float speed = 10.0f;
    public float gravity = 9.8f;
    public float maxVelocityChange = 10.0f;

    // Anti sticking variables
    public Vector3 collisionPos = new Vector3();
    public Vector3 collisionDir = new Vector3();
    public float collisionAngle = 0;

    // Stamina variables
    public float staminaRechargeTimer = 0f;
    public float rechargeTime = 3.0f;
    public float stamina = 100;
    private bool outOfStamina;

    // Jump variables
    public float jumpForce = 150.0f;
    public bool jumping = false;

    // Jump timer variables
    private bool startTimer = false;
    public float jumpTimer = 0.1f;
    float jumpTimerInit;

    // Stomp variables
    private bool stompNow;
    public float stompForce = 30.0f;
    public bool airborne = false;
    public int stompCount = 0;

    // Dash variables
    private bool dashNow;
    public float dashForce = 3.5f;

    // Boost variables
    private bool boostNow;
    public float boostForce = 3f;

    // Force Variables
    public float frequency = 10.0f;
    public float damping = 1.0f;
    private float kp;
    private float kd;
    private float dt;
    private float g;
    private float ksg;
    private float kdg;
    private Vector3 Pt0;
    private Vector3 Vt0;
    public Vector3 F;

    public GameObject tracker;
    Rigidbody rbDes;

    public Rigidbody rb;
    public GameObject projector;
    public Camera playerCam;
    private Vector3 temp = new Vector3(0f, 3.0f, 0f);
    public PauseMenu pm;
    public mouseLook ml;

    public float test;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        jumpTimerInit = jumpTimer;
    }

    void Start()
    {
        rbDes = tracker.GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!pm.isPaused)
        {
            // Jump Input
            if (Input.GetButtonDown("Jump"))
            {
                jumping = true;
                startTimer = true;
            }

            if (Input.GetButtonUp("Jump"))
            {
                jumping = false;
            }

            // Stop jump when timer ends
            if (startTimer)
            {
                if (jumpTimer < 0)
                {
                    jumping = false;
                }

                jumpTimer -= Time.deltaTime;
            }

            // Stomp Input
            stompNow |= (Input.GetButtonDown("Crouch") && airborne && !outOfStamina && (stompCount < 1));

            // Dash Input
            dashNow |= (Input.GetButtonDown("Dash") && !outOfStamina);

            // Boost Input
            boostNow = (Input.GetButton("Boost") && !outOfStamina);

            // Stamina regen
            if (stamina <= 0)
            {
                stamina = 0;
                outOfStamina = true;
            }

            if (outOfStamina)
            {
                staminaRechargeTimer += Time.deltaTime;
            }

            if (staminaRechargeTimer >= rechargeTime)
            {
                outOfStamina = false;
                staminaRechargeTimer = 0;
            }

            if (stamina > 100)
            {
                stamina = 100;
            }

            if (stamina < 100 && !outOfStamina)
            {
                stamina += Time.deltaTime * 20;
            }

            //Perform raycast to find distance between player and the ground
            RaycastHit hit;
            if (Physics.Raycast(transform.position, -Vector3.up, out hit))
            {
                //Checks if player is grounded, resets variables if they are
                if ((Vector3.Distance(transform.position, hit.point)) < 1.1f)
                {
                    startTimer |= false;
                    jumpTimer = jumpTimerInit;
                    stompCount = 0;
                    airborne = false;
                }

                //If player leaves ground, airborne is true
                if ((Vector3.Distance(transform.position, hit.point)) >= 1.1f)
                {
                    airborne = true;
                }

                //Moves player shadow to a point slightly above the ground directly below the player
                projector.transform.position = hit.point + temp;

                test = Vector3.Distance(transform.position, hit.point);
            }

            // Calculate how fast we should be moving, using player input
            // targetVelocity = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical") * ml.rangeVal);
            targetVelocity = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

            if (targetVelocity.magnitude > 1)
            {
                targetVelocity.Normalize();
            }

            targetVelocity = transform.TransformDirection(targetVelocity) * speed;
        }
    }


    void FixedUpdate()
    {
        if (!pm.isPaused)
        {
           //If statement checks airborne status and angle of collision to prevent sticking to objects in the air
            if (!airborne)
            {
                move();
            }
            else
            {
                if (collisionAngle <= 90f)
                {
                    move();
                }
            }

            // Jump
            if (jumping)
            {
                if (jumpTimer > (jumpTimer - 0.02))
                {
                    rb.AddForce(0f, (jumpForce + 5), 0f);
                }

                rb.AddForce(0f, jumpForce, 0f);
            }

            // Stomp
            if (stompNow)
            {
                stompNow = false;
                stomp();
            }

            // Dash
            if (dashNow)
            {
                dashNow = false;
                dash();
            }

            // Boost
            if (boostNow)
            {
                boost();
            }

            // Apply gravity manually
            rb.AddForce(new Vector3(0, -gravity, 0));
        }
    }

    private void move()
    {
        // Apply a force to reach target velocity
        Vector3 velocity = rb.velocity;
        Vector3 velocityChange = (targetVelocity - velocity);
        velocityChange.x = Mathf.Clamp(velocityChange.x, -maxVelocityChange, maxVelocityChange);
        velocityChange.z = Mathf.Clamp(velocityChange.z, -maxVelocityChange, maxVelocityChange);
        velocityChange.y = 0;
        rb.AddForce(velocityChange, ForceMode.Impulse);
    }

    private void stomp()
    {
        rb.velocity = new Vector3(0f, -stompForce, 0f);
        stamina -= 10;
        stompCount++;
    }

    private void dash()
    {
        rb.AddForce((targetVelocity.normalized * speed * dashForce), ForceMode.VelocityChange);
        stamina -= 40;
    }

    private void boost()
    {
        rb.AddForce((transform.TransformDirection(playerCam.transform.forward) * boostForce), ForceMode.VelocityChange);
        stamina -= 0.5f;
    }

    // Find angle of collision
    private void OnCollisionStay(Collision collision)
    {
        collisionPos = collision.GetContact(0).point;
        collisionDir = new Vector3(transform.position.x - collisionPos.x, 0f, transform.position.z - collisionPos.z).normalized;
        collisionAngle = Vector3.Angle(collisionDir, targetVelocity);
    }

    // Reset collision angle when collision ends
    private void OnCollisionExit(Collision collision)
    {
        collisionAngle = 0;
    }
}