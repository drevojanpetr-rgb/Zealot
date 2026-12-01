using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Fallback values if PlayerData isn't in the scene
    public float fallbackSpeed = 5f;
    public float fallbackJumpForce = 10f;

    // Ground check proměnné
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private PlayerStats playerStats;
    private PlayerData playerData => PlayerData.Instance;

    private float horizontalInput = 0f;
    private float wallJumpLockTimer = 0f;

    public bool IsWallJumpLocked => wallJumpLockTimer > 0f;
    public float LastJumpTime { get; private set; } = -10f;

    private float CurrentSpeed => playerData != null ? playerData.FinalSpeed : fallbackSpeed;
    private float CurrentJumpForce => playerData != null ? playerData.FinalJumpPower : fallbackJumpForce;

    public void TriggerWallJumpLock(float duration)
    {
        wallJumpLockTimer = duration;
        horizontalInput = 0f;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        playerStats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // Odpočet času, kdy po odrazu ze zdi nezasahujeme do pohybu do stran
        if (wallJumpLockTimer > 0)
        {
            wallJumpLockTimer -= Time.deltaTime;
        }

        // 1. Detekce země
        if (playerStats != null && playerStats.groundCheck != null)
        {
            playerStats.isGrounded = Physics2D.OverlapCircle(playerStats.groundCheck.position, playerStats.groundCheckRadius, playerStats.groundLayer);
        }

        // Pokud hráč dashuje, útočí nebo VISÍ NA ZDI, tento skript dál nepokračuje
        if (playerStats == null || playerStats.currentState != PlayerStats.States.isFree) return;

        // 2. Pohyb do stran
        horizontalInput = 0f;
        if ((playerData != null ? Input.GetKey(playerData.keybinds.leftKey) : Keyboard.current.aKey.isPressed) || Keyboard.current.leftArrowKey.isPressed) horizontalInput = -1f;
        if ((playerData != null ? Input.GetKey(playerData.keybinds.rightKey) : Keyboard.current.dKey.isPressed) || Keyboard.current.rightArrowKey.isPressed) horizontalInput = 1f;

        // 3. Normální skok (spustí se jen pokud wallJumpLockTimer už doběhl)
        if ((playerData != null ? Input.GetKeyDown(playerData.keybinds.jumpKey) : Keyboard.current.spaceKey.wasPressedThisFrame) && wallJumpLockTimer <= 0f)
        {
            if (playerStats.isGrounded)
            {
                Debug.Log("Jumped");
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, CurrentJumpForce);
                if (anim != null) anim.SetTrigger("Jump");
                playerStats.isGrounded = false;
                LastJumpTime = Time.time;
            }
        }

        // 4. Animator
        if (anim != null)
        {
            anim.SetBool("isGrounded", playerStats.isGrounded);
            anim.SetFloat("speed", Mathf.Abs(horizontalInput));
        }

        // Otočení postavičky (pouze pokud zrovna neodlétáme ze zdi)
        if (wallJumpLockTimer <= 0f)
        {
            if (horizontalInput > 0) transform.localScale = new Vector3(2, 2, 1);
            else if (horizontalInput < 0) transform.localScale = new Vector3(-2, 2, 1);
        }
    }

    [Header("Wall Jump Steering")]
    public float wallJumpAirControl = 12f; // Higher = regains full control faster

    void FixedUpdate()
    {
        if (playerStats != null && (playerStats.currentState == PlayerStats.States.isDashing || playerStats.currentState == PlayerStats.States.isSticking))
        {
            return;
        }

        if (rb != null)
        {
            float targetX = horizontalInput * CurrentSpeed;

            if (wallJumpLockTimer > 0f)
            {
                // Smoothly blend player input into the wall-jump momentum instead of locking controls
                float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetX, wallJumpAirControl * Time.fixedDeltaTime);
                rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(targetX, rb.linearVelocity.y);
            }
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") && rb.linearVelocity.y <= 0.1f)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    playerStats.isGrounded = true;
                    break;
                }
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            playerStats.isGrounded = false;
        }
    }
}