//using UnityEngine;
//using System.Collections;

//public class HeroKnight : MonoBehaviour {

//    [SerializeField] float      m_speed = 4.0f;
//    [SerializeField] float      m_jumpForce = 7.5f;
//    [SerializeField] float      m_rollForce = 6.0f;
//    [SerializeField] bool       m_noBlood = false;
//    [SerializeField] GameObject m_slideDust;

//    private Animator            m_animator;
//    private Rigidbody2D         m_body2d;
//    private Sensor_HeroKnight   m_groundSensor;
//    private Sensor_HeroKnight   m_wallSensorR1;
//    private Sensor_HeroKnight   m_wallSensorR2;
//    private Sensor_HeroKnight   m_wallSensorL1;
//    private Sensor_HeroKnight   m_wallSensorL2;
//    private bool                m_isWallSliding = false;
//    private bool                m_grounded = false;
//    private bool                m_rolling = false;
//    private int                 m_facingDirection = 1;
//    private int                 m_currentAttack = 0;
//    private float               m_timeSinceAttack = 0.0f;
//    private float               m_delayToIdle = 0.0f;
//    private float               m_rollDuration = 8.0f / 14.0f;
//    private float               m_rollCurrentTime;



//    // Use this for initialization
//    void Start ()
//    {
//        m_animator = GetComponent<Animator>();
//        m_body2d = GetComponent<Rigidbody2D>();
//        m_groundSensor = transform.Find("GroundSensor").GetComponent<Sensor_HeroKnight>();
//        m_wallSensorR1 = transform.Find("WallSensor_R1").GetComponent<Sensor_HeroKnight>();
//        m_wallSensorR2 = transform.Find("WallSensor_R2").GetComponent<Sensor_HeroKnight>();
//        m_wallSensorL1 = transform.Find("WallSensor_L1").GetComponent<Sensor_HeroKnight>();
//        m_wallSensorL2 = transform.Find("WallSensor_L2").GetComponent<Sensor_HeroKnight>();

//    }

//    // Update is called once per frame
//    void Update ()
//    {
//        // Increase timer that controls attack combo
//        m_timeSinceAttack += Time.deltaTime;

//        // Increase timer that checks roll duration
//        if(m_rolling)
//            m_rollCurrentTime += Time.deltaTime;

//        // Disable rolling if timer extends duration
//        if(m_rollCurrentTime > m_rollDuration)
//            m_rolling = false;

//        //Check if character just landed on the ground
//        if (!m_grounded && m_groundSensor.State())
//        {
//            m_grounded = true;
//            m_animator.SetBool("Grounded", m_grounded);
//        }

//        //Check if character just started falling
//        if (m_grounded && !m_groundSensor.State())
//        {
//            m_grounded = false;
//            m_animator.SetBool("Grounded", m_grounded);
//        }

//        // -- Handle input and movement --
//        float inputX = Input.GetAxis("Horizontal");

//        // Swap direction of sprite depending on walk direction
//        if (inputX > 0)
//        {
//            GetComponent<SpriteRenderer>().flipX = false;
//            m_facingDirection = 1;
//        }

//        else if (inputX < 0)
//        {
//            GetComponent<SpriteRenderer>().flipX = true;
//            m_facingDirection = -1;
//        }

//        // Move
//        if (!m_rolling )
//            m_body2d.linearVelocity = new Vector2(inputX * m_speed, m_body2d.linearVelocity.y);

//        //Set AirSpeed in animator
//        m_animator.SetFloat("AirSpeedY", m_body2d.linearVelocity.y);

//        // -- Handle Animations --
//        //Wall Slide
//        m_isWallSliding = (m_wallSensorR1.State() && m_wallSensorR2.State()) || (m_wallSensorL1.State() && m_wallSensorL2.State());
//        m_animator.SetBool("WallSlide", m_isWallSliding);

//        //Death
//        if (Input.GetKeyDown("e") && !m_rolling)
//        {
//            m_animator.SetBool("noBlood", m_noBlood);
//            m_animator.SetTrigger("Death");

//        }

//        //Hurt
//        else if (Input.GetKeyDown("q") && !m_rolling)
//            m_animator.SetTrigger("Hurt");

//        //Attack
//        else if(Input.GetMouseButtonDown(0) && m_timeSinceAttack > 0.25f && !m_rolling)
//        {
//            m_currentAttack++;

//            // Loop back to one after third attack
//            if (m_currentAttack > 3)
//                m_currentAttack = 1;

//            // Reset Attack combo if time since last attack is too large
//            if (m_timeSinceAttack > 1.0f)
//                m_currentAttack = 1;

//            // Call one of three attack animations "Attack1", "Attack2", "Attack3"
//            m_animator.SetTrigger("Attack" + m_currentAttack);

//            // Reset timer
//            m_timeSinceAttack = 0.0f;
//        }

//        // Block
//        else if (Input.GetMouseButtonDown(1) && !m_rolling)
//        {
//            m_animator.SetTrigger("Block");
//            m_animator.SetBool("IdleBlock", true);
//        }

//        else if (Input.GetMouseButtonUp(1))
//            m_animator.SetBool("IdleBlock", false);

//        // Roll
//        else if (Input.GetKeyDown("left shift") && !m_rolling && !m_isWallSliding)
//        {
//            m_rolling = true;
//            m_animator.SetTrigger("Roll");
//            m_body2d.linearVelocity = new Vector2(m_facingDirection * m_rollForce, m_body2d.linearVelocity.y);
//        }


//        //Jump
//        else if (Input.GetKeyDown("space") && m_grounded && !m_rolling)
//        {
//            m_animator.SetTrigger("Jump");
//            m_grounded = false;
//            m_animator.SetBool("Grounded", m_grounded);
//            m_body2d.linearVelocity = new Vector2(m_body2d.linearVelocity.x, m_jumpForce);
//            m_groundSensor.Disable(0.2f);
//        }

//        //Run
//        else if (Mathf.Abs(inputX) > Mathf.Epsilon)
//        {
//            // Reset timer
//            m_delayToIdle = 0.05f;
//            m_animator.SetInteger("AnimState", 1);
//        }

//        //Idle
//        else
//        {
//            // Prevents flickering transitions to idle
//            m_delayToIdle -= Time.deltaTime;
//                if(m_delayToIdle < 0)
//                    m_animator.SetInteger("AnimState", 0);
//        }
//    }

//    // Animation Events
//    // Called in slide animation.
//    void AE_SlideDust()
//    {
//        Vector3 spawnPosition;

//        if (m_facingDirection == 1)
//            spawnPosition = m_wallSensorR2.transform.position;
//        else
//            spawnPosition = m_wallSensorL2.transform.position;

//        if (m_slideDust != null)
//        {
//            // Set correct arrow spawn position
//            GameObject dust = Instantiate(m_slideDust, spawnPosition, gameObject.transform.localRotation) as GameObject;
//            // Turn arrow in correct direction
//            dust.transform.localScale = new Vector3(m_facingDirection, 1, 1);
//        }
//    }

//}

// ============================================================================================================
// ============================================================================================================
// ============================================================================================================
// ============================================================================================================
// ============================================================================================================
// ============================================================================================================
// ============================================================================================================

//ENhanced Movement
//using UnityEngine;

//public class HeroKnight : MonoBehaviour
//{
//    [Header("Move")]
//    [SerializeField] float maxSpeed = 6f;
//    [SerializeField] float acceleration = 60f;     // ground accel
//    [SerializeField] float deceleration = 70f;     // ground decel
//    [SerializeField] float airAcceleration = 35f;  // air accel
//    [SerializeField] float airDeceleration = 35f;  // air decel
//    [SerializeField] float friction = 0.0f;        // extra stop on ground (0–10)

//    [Header("Jump")]
//    [SerializeField] float jumpForce = 14f;
//    [SerializeField] float coyoteTime = 0.12f;     // grace after leaving ground
//    [SerializeField] float jumpBuffer = 0.12f;     // grace before landing
//    [SerializeField] float jumpCutMultiplier = 0.5f;  // when jump released early
//    [SerializeField] float fallGravityMultiplier = 2.2f;
//    [SerializeField] float fastFallGravityMultiplier = 2.8f;

//    [Header("Roll")]
//    [SerializeField] float rollSpeed = 9f;
//    [SerializeField] float rollDuration = 8f / 14f;

//    [Header("Wall")]
//    [SerializeField] float wallSlideMaxSpeed = -2.5f;

//    [Header("FX")]
//    [SerializeField] bool m_noBlood = false;
//    [SerializeField] GameObject m_slideDust;

//    // Components
//    Animator anim;
//    Rigidbody2D rb;
//    SpriteRenderer sr;

//    // Sensors (keep your child objects as-is)
//    [SerializeField] Sensor_HeroKnight groundSensor;
//    [SerializeField] Sensor_HeroKnight wallR1, wallR2, wallL1, wallL2;

//    // State
//    bool grounded;
//    bool rolling;
//    bool isWallSliding;
//    int facing = 1;
//    int currentAttack;
//    float timeSinceAttack;
//    float delayToIdle;

//    // Cached input
//    float inputX;
//    bool jumpPressed;
//    bool jumpHeld;
//    bool rollPressed;
//    bool blockPressed;
//    bool blockHeld;

//    // Jump helpers
//    float coyoteCounter;
//    float jumpBufferCounter;

//    // Roll
//    float rollTimer;

//    void Reset()
//    {
//        // Helpful when first adding the script
//        rb = GetComponent<Rigidbody2D>();
//        anim = GetComponent<Animator>();
//        sr = GetComponent<SpriteRenderer>();
//    }

//    void Start()
//    {
//        anim = GetComponent<Animator>();
//        rb = GetComponent<Rigidbody2D>();
//        sr = GetComponent<SpriteRenderer>();

//        // If you didn’t assign in Inspector, find by name (matches your hierarchy)
//        if (!groundSensor) groundSensor = transform.Find("GroundSensor").GetComponent<Sensor_HeroKnight>();
//        if (!wallR1) wallR1 = transform.Find("WallSensor_R1").GetComponent<Sensor_HeroKnight>();
//        if (!wallR2) wallR2 = transform.Find("WallSensor_R2").GetComponent<Sensor_HeroKnight>();
//        if (!wallL1) wallL1 = transform.Find("WallSensor_L1").GetComponent<Sensor_HeroKnight>();
//        if (!wallL2) wallL2 = transform.Find("WallSensor_L2").GetComponent<Sensor_HeroKnight>();

//        // Rigidbody recommended settings for smoothness:
//        // rb.constraints: Freeze Z Rotation
//        // rb.interpolation = Interpolate
//        // rb.collisionDetectionMode = Continuous
//        // Gravity Scale around 3–5 (tuned in project); this script applies multipliers when falling.
//    }

//    void Update()
//    {
//        // ————— INPUT (no physics here) —————
//        inputX = Input.GetAxisRaw("Horizontal"); // raw for snappier starts
//        jumpPressed = Input.GetKeyDown(KeyCode.Space);
//        jumpHeld = Input.GetKey(KeyCode.Space);
//        rollPressed = Input.GetKeyDown(KeyCode.LeftShift);
//        blockPressed = Input.GetMouseButtonDown(1);
//        blockHeld = Input.GetMouseButton(1);

//        // Facing & sprite flip
//        if (inputX > 0.01f) { sr.flipX = false; facing = 1; }
//        else if (inputX < -0.01f) { sr.flipX = true; facing = -1; }

//        // Timers
//        timeSinceAttack += Time.deltaTime;
//        if (rolling) rollTimer += Time.deltaTime;
//        if (rollTimer > rollDuration) rolling = false;

//        // Ground state changes
//        bool sensorGrounded = groundSensor && groundSensor.State();
//        if (!grounded && sensorGrounded) { grounded = true; anim.SetBool("Grounded", true); }
//        if (grounded && !sensorGrounded) { grounded = false; anim.SetBool("Grounded", false); }

//        // Helpers for jump grace periods
//        coyoteCounter = grounded ? coyoteTime : Mathf.Max(0, coyoteCounter - Time.deltaTime);
//        if (jumpPressed) jumpBufferCounter = jumpBuffer; else jumpBufferCounter = Mathf.Max(0, jumpBufferCounter - Time.deltaTime);

//        // Wall slide detection
//        isWallSliding =
//            ((wallR1 && wallR1.State()) && (wallR2 && wallR2.State())) ||
//            ((wallL1 && wallL1.State()) && (wallL2 && wallL2.State()));
//        anim.SetBool("WallSlide", isWallSliding);

//        // Animator vertical speed
//        anim.SetFloat("AirSpeedY", rb.linearVelocity.y);

//        // Combat / actions (unchanged logic, trimmed to essentials)
//        if (Input.GetKeyDown(KeyCode.E) && !rolling) { anim.SetBool("noBlood", m_noBlood); anim.SetTrigger("Death"); }
//        else if (Input.GetKeyDown(KeyCode.Q) && !rolling) { anim.SetTrigger("Hurt"); }
//        else if (Input.GetMouseButtonDown(0) && timeSinceAttack > 0.25f && !rolling)
//        {
//            currentAttack++;
//            if (currentAttack > 3 || timeSinceAttack > 1f) currentAttack = 1;
//            anim.SetTrigger("Attack" + currentAttack);
//            timeSinceAttack = 0f;
//        }
//        else if (blockPressed && !rolling) { anim.SetTrigger("Block"); anim.SetBool("IdleBlock", true); }
//        else if (!blockHeld) { anim.SetBool("IdleBlock", false); }

//        if (rollPressed && !rolling && !isWallSliding)
//        {
//            rolling = true;
//            rollTimer = 0f;
//            anim.SetTrigger("Roll");
//        }

//        // Walk / idle anim state (purely visual)
//        if (Mathf.Abs(inputX) > 0.01f && grounded)
//        {
//            delayToIdle = 0.05f;
//            anim.SetInteger("AnimState", 1);
//        }
//        else
//        {
//            delayToIdle -= Time.deltaTime;
//            if (delayToIdle < 0f) anim.SetInteger("AnimState", 0);
//        }
//    }

//    void FixedUpdate()
//    {
//        // ————— PHYSICS (only here) —————
//        Vector2 vel = rb.linearVelocity;

//        // Horizontal move (accel/decel curves)
//        if (!rolling)
//        {
//            float targetSpeed = inputX * maxSpeed;
//            float speedDiff = targetSpeed - vel.x;

//            bool onGround = grounded;
//            float accelRate = Mathf.Abs(targetSpeed) > 0.01f
//                ? (onGround ? acceleration : airAcceleration)
//                : (onGround ? deceleration : airDeceleration);

//            float movement = accelRate * speedDiff; // per-second change
//            vel.x += movement * Time.fixedDeltaTime;

//            // Optional gentle friction to kill micro-slides when idle on ground
//            if (onGround && Mathf.Abs(inputX) < 0.01f && Mathf.Abs(vel.x) > 0.01f)
//            {
//                float frictionAmount = Mathf.Min(Mathf.Abs(vel.x), friction);
//                vel.x -= Mathf.Sign(vel.x) * frictionAmount;
//            }
//        }
//        else
//        {
//            // Roll: lock in a horizontal burst, keep vertical as-is
//            vel.x = facing * rollSpeed;
//        }

//        // Jump: use buffer & coyote
//        if (jumpBufferCounter > 0f && (coyoteCounter > 0f) && !rolling)
//        {
//            jumpBufferCounter = 0f;
//            coyoteCounter = 0f;
//            vel.y = jumpForce;
//            grounded = false;
//            anim.SetBool("Grounded", false);
//            anim.SetTrigger("Jump");
//            if (groundSensor) groundSensor.Disable(0.2f);
//        }

//        // Variable jump height: if releasing early, cut vertical speed
//        if (!jumpHeld && rb.linearVelocity.y > 0f)
//        {
//            vel.y *= jumpCutMultiplier;
//        }

//        // Extra gravity for better fall feel
//        if (rb.linearVelocity.y < -0.01f)
//        {
//            float mult = (Input.GetAxisRaw("Vertical") < -0.5f) ? fastFallGravityMultiplier : fallGravityMultiplier;
//            vel.y += Physics2D.gravity.y * (mult - 1f) * Time.fixedDeltaTime;
//        }

//        // Wall slide clamp (only when sliding down)
//        if (isWallSliding && vel.y < wallSlideMaxSpeed)
//            vel.y = wallSlideMaxSpeed;

//        rb.linearVelocity = vel;
//    }

//    // Animation Event – unchanged
//    void AE_SlideDust()
//    {
//        Vector3 spawnPos = (facing == 1 ? wallR2.transform.position : wallL2.transform.position);
//        if (m_slideDust)
//        {
//            GameObject dust = Instantiate(m_slideDust, spawnPos, transform.localRotation);
//            dust.transform.localScale = new Vector3(facing, 1, 1);
//        }
//    }
//}





// ============================================================================================================
// ============================================================================================================
// ============================================================================================================
// ============================================================================================================
// ============================================================================================================
// ============================================================================================================
// ============================================================================================================


// ENHANCED MOVEMENT + FLIP ATTACK POINT WHEN FACING RIGHT OR LEFT

using UnityEngine;

public class L1_HeroKnight : MonoBehaviour
{
    [Header("Move")]
    [SerializeField] float maxSpeed = 6f;
    [SerializeField] float acceleration = 60f;     // ground accel
    [SerializeField] float deceleration = 70f;     // ground decel
    [SerializeField] float airAcceleration = 35f;  // air accel
    [SerializeField] float airDeceleration = 35f;  // air decel
    [SerializeField] float friction = 0.0f;        // extra stop on ground (0–10)

    [Header("Jump")]
    [SerializeField] float jumpForce = 14f;
    [SerializeField] float coyoteTime = 0.12f;     // grace after leaving ground
    [SerializeField] float jumpBuffer = 0.12f;     // grace before landing
    [SerializeField] float jumpCutMultiplier = 0.5f;  // when jump released early
    [SerializeField] float fallGravityMultiplier = 2.2f;
    [SerializeField] float fastFallGravityMultiplier = 2.8f;

    [Header("Roll")]
    [SerializeField] float rollSpeed = 9f;
    [SerializeField] float rollDuration = 8f / 14f;

    [Header("Wall")]
    [SerializeField] float wallSlideMaxSpeed = -2.5f;

    [Header("FX")]
    [SerializeField] bool m_noBlood = false;
    [SerializeField] GameObject m_slideDust;

    // Components
    Animator anim;
    Rigidbody2D rb;
    SpriteRenderer sr;

    // Sensors (assign in Inspector or found by name)
    [SerializeField] Sensor_HeroKnight groundSensor;
    [SerializeField] Sensor_HeroKnight wallR1, wallR2, wallL1, wallL2;

    // State
    bool grounded;
    bool rolling;
    bool isWallSliding;
    int facing = 1;              // +1 right, -1 left
    int currentAttack;
    float timeSinceAttack;
    float delayToIdle;

    // Cached input
    float inputX;
    bool jumpPressed;
    bool jumpHeld;
    bool rollPressed;
    bool blockPressed;
    bool blockHeld;

    // Jump helpers
    float coyoteCounter;
    float jumpBufferCounter;

    // Roll
    float rollTimer;

    // Flip baseline
    float baseScaleX;

    void Reset()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (!groundSensor) groundSensor = transform.Find("GroundSensor")?.GetComponent<Sensor_HeroKnight>();
        if (!wallR1) wallR1 = transform.Find("WallSensor_R1")?.GetComponent<Sensor_HeroKnight>();
        if (!wallR2) wallR2 = transform.Find("WallSensor_R2")?.GetComponent<Sensor_HeroKnight>();
        if (!wallL1) wallL1 = transform.Find("WallSensor_L1")?.GetComponent<Sensor_HeroKnight>();
        if (!wallL2) wallL2 = transform.Find("WallSensor_L2")?.GetComponent<Sensor_HeroKnight>();

        baseScaleX = Mathf.Abs(transform.localScale.x);
        facing = transform.localScale.x >= 0f ? 1 : -1;

        // Ensure SpriteRenderer flip is OFF; we mirror via scale now
        if (sr) sr.flipX = false;
    }

    void Update()
    {
        // ————— INPUT (no physics here) —————
        inputX = Input.GetAxisRaw("Horizontal"); // raw for snappier starts
        jumpPressed = Input.GetKeyDown(KeyCode.Space);
        jumpHeld = Input.GetKey(KeyCode.Space);
        rollPressed = Input.GetKeyDown(KeyCode.LeftShift);
        blockPressed = Input.GetMouseButtonDown(1);
        blockHeld = Input.GetMouseButton(1);

        // Facing & flip by scaling the whole transform (NOT sr.flipX)
        if (inputX > 0.01f) SetFacing(+1);
        else if (inputX < -0.01f) SetFacing(-1);

        // Timers
        timeSinceAttack += Time.deltaTime;
        if (rolling) rollTimer += Time.deltaTime;
        if (rollTimer > rollDuration) rolling = false;

        // Ground state changes
        bool sensorGrounded = groundSensor && groundSensor.State();
        if (!grounded && sensorGrounded) { grounded = true; anim.SetBool("Grounded", true); }
        if (grounded && !sensorGrounded) { grounded = false; anim.SetBool("Grounded", false); }

        // Helpers for jump grace periods
        coyoteCounter = grounded ? coyoteTime : Mathf.Max(0, coyoteCounter - Time.deltaTime);
        if (jumpPressed) jumpBufferCounter = jumpBuffer; else jumpBufferCounter = Mathf.Max(0, jumpBufferCounter - Time.deltaTime);

        // Wall slide detection
        isWallSliding =
            ((wallR1 && wallR1.State()) && (wallR2 && wallR2.State())) ||
            ((wallL1 && wallL1.State()) && (wallL2 && wallL2.State()));
        anim.SetBool("WallSlide", isWallSliding);

        // Animator vertical speed
        anim.SetFloat("AirSpeedY", rb.linearVelocity.y);

        // Combat / actions (unchanged logic)
        if (Input.GetKeyDown(KeyCode.E) && !rolling)
        {
            anim.SetBool("noBlood", m_noBlood);
            anim.SetTrigger("Death");
        }
        else if (Input.GetKeyDown(KeyCode.Q) && !rolling)
        {
            anim.SetTrigger("Hurt");
        }
        else if (Input.GetMouseButtonDown(0) && timeSinceAttack > 0.25f && !rolling)
        {
            currentAttack++;
            if (currentAttack > 3 || timeSinceAttack > 1f) currentAttack = 1;
            anim.SetTrigger("Attack" + currentAttack);
            timeSinceAttack = 0f;
        }
        else if (blockPressed && !rolling)
        {
            anim.SetTrigger("Block");
            anim.SetBool("IdleBlock", true);
        }
        else if (!blockHeld)
        {
            anim.SetBool("IdleBlock", false);
        }

        if (rollPressed && !rolling && !isWallSliding)
        {
            rolling = true;
            rollTimer = 0f;
            anim.SetTrigger("Roll");
        }

        // Walk / idle anim state (purely visual)
        if (Mathf.Abs(inputX) > 0.01f && grounded)
        {
            delayToIdle = 0.05f;
            anim.SetInteger("AnimState", 1);
        }
        else
        {
            delayToIdle -= Time.deltaTime;
            if (delayToIdle < 0f) anim.SetInteger("AnimState", 0);
        }
    }

    void FixedUpdate()
    {
        // ————— PHYSICS (only here) —————
        Vector2 vel = rb.linearVelocity;

        // Horizontal move (accel/decel curves)
        if (!rolling)
        {
            float targetSpeed = inputX * maxSpeed;
            float speedDiff = targetSpeed - vel.x;

            bool onGround = grounded;
            float accelRate = Mathf.Abs(targetSpeed) > 0.01f
                ? (onGround ? acceleration : airAcceleration)
                : (onGround ? deceleration : airDeceleration);

            float movement = accelRate * speedDiff; // per-second change
            vel.x += movement * Time.fixedDeltaTime;

            // Optional gentle friction to kill micro-slides when idle on ground
            if (onGround && Mathf.Abs(inputX) < 0.01f && Mathf.Abs(vel.x) > 0.01f)
            {
                float frictionAmount = Mathf.Min(Mathf.Abs(vel.x), friction);
                vel.x -= Mathf.Sign(vel.x) * frictionAmount;
            }
        }
        else
        {
            // Roll: lock in a horizontal burst, keep vertical as-is
            vel.x = facing * rollSpeed;
        }

        // Jump: use buffer & coyote
        if (jumpBufferCounter > 0f && (coyoteCounter > 0f) && !rolling)
        {
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            vel.y = jumpForce;
            grounded = false;
            anim.SetBool("Grounded", false);
            anim.SetTrigger("Jump");
            if (groundSensor) groundSensor.Disable(0.2f);
        }

        // Variable jump height: if releasing early, cut vertical speed
        if (!jumpHeld && rb.linearVelocity.y > 0f)
        {
            vel.y *= jumpCutMultiplier;
        }

        // Extra gravity for better fall feel
        if (rb.linearVelocity.y < -0.01f)
        {
            float mult = (Input.GetAxisRaw("Vertical") < -0.5f) ? fastFallGravityMultiplier : fallGravityMultiplier;
            vel.y += Physics2D.gravity.y * (mult - 1f) * Time.fixedDeltaTime;
        }

        // Wall slide clamp (only when sliding down)
        if (isWallSliding && vel.y < wallSlideMaxSpeed)
            vel.y = wallSlideMaxSpeed;

        rb.linearVelocity = vel;
    }

    // Animation Event – unchanged
    void AE_SlideDust()
    {
        Vector3 spawnPos = (facing == 1 ? wallR2.transform.position : wallL2.transform.position);
        if (m_slideDust)
        {
            GameObject dust = Instantiate(m_slideDust, spawnPos, transform.localRotation);
            dust.transform.localScale = new Vector3(facing, 1, 1);
        }
    }

    // -------- Helpers --------
    void SetFacing(int dir)
    {
        if (facing == dir) return;
        facing = dir;

        // Mirror the whole character so children (sensors/attack points/VFX) flip too
        var s = transform.localScale;
        s.x = baseScaleX * dir;
        transform.localScale = s;

        // Ensure SpriteRenderer doesn't also flip
        if (sr) sr.flipX = false;
    }
}
