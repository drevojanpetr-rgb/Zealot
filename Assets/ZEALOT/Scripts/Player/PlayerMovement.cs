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
        if (playerStats.groundCheck != null)
        {
            playerStats.isGrounded = Physics2D.OverlapCircle(playerStats.groundCheck.position, playerStats.groundCheckRadius, playerStats.groundLayer);
        }

        // Pokud hráč dashuje, útočí nebo VISÍ NA ZDI, tento skript dál nepokračuje (neprovede skok ani double jump)
        if (playerStats == null || playerStats.currentState != PlayerStats.States.isFree) return;

        // 2. Pohyb do stran
        horizontalInput = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontalInput = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontalInput = 1f;

        // 3. Skok a Double Jump (spustí se jen pokud wallJumpLockTimer už doběhl)
        if (Keyboard.current.spaceKey.wasPressedThisFrame && wallJumpLockTimer <= 0f)
        {
            if (playerStats.isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * CurrentJumpForce, ForceMode2D.Impulse);
                if (anim != null) anim.SetTrigger("Jump");
                playerStats.isGrounded = false;
            }
            else if (playerData != null && playerData.doubleJumpData != null && playerData.doubleJumpData.hasDoubleJump)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * CurrentJumpForce, ForceMode2D.Impulse);
                if (anim != null) anim.SetTrigger("DoubleJump");

                playerData.doubleJumpData.hasDoubleJump = false;
                playerData.doubleJumpData.lastDoubleJumpTime = Time.time;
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

    void FixedUpdate()
    {
        // Nepřepisujeme rychlost, pokud hráč dashuje, visí na zdi, NEBO se právě odrazil ze zdi!
        if (playerStats != null && (playerStats.currentState == PlayerStats.States.isDashing || playerStats.currentState == PlayerStats.States.isSticking))
        {
            return;
        }

        if (wallJumpLockTimer > 0f) return;

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(horizontalInput * CurrentSpeed, rb.linearVelocity.y);
        }
    }

    // --- OBNOVENÍ DOUBLE JUMPU AŽ PŘI SKUTEČNÉM DOPADU NA ZEM ---
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            // Zkontrolujeme, jestli jsme na platformu dopadli shora (normála míří nahoru)
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    playerStats.isGrounded = true;
                    if (playerData != null && playerData.doubleJumpData != null)
                    {
                        playerData.doubleJumpData.hasDoubleJump = true;
                    }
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