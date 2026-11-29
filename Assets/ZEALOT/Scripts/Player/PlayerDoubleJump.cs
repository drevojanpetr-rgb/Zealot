using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDoubleJump : MonoBehaviour
{
    public float fallbackDoubleJumpForce = 10f;

    private Rigidbody2D rb;
    private Animator anim;
    private PlayerStats playerStats;
    private PlayerMovement playerMovement;
    private PlayerData playerData => PlayerData.Instance;

    private int currentDoubleJumps;

    private float CurrentDoubleJumpForce => playerData != null ? playerData.FinalDoubleJumpPower : fallbackDoubleJumpForce;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        playerStats = GetComponent<PlayerStats>();
        playerMovement = GetComponent<PlayerMovement>();

        if (playerData != null && playerData.doubleJumpData != null)
        {
            currentDoubleJumps = playerData.doubleJumpData.doubleJumpCount;
            playerData.doubleJumpData.hasDoubleJump = true;
            playerData.doubleJumpData.lastDoubleJumpTime = -playerData.doubleJumpData.doubleJumpCooldown;
        }
    }

    void Update()
    {
        if (Keyboard.current == null || playerStats == null || playerData == null || playerData.doubleJumpData == null) return;
        if (!playerData.requiredSkills[1]) return;

        DoubleJumpData dj = playerData.doubleJumpData;

        // Obnovení po uplynutí cooldownu (funguje vždy, i když není doubleJumpGroundReset)
        if (currentDoubleJumps < dj.doubleJumpCount && Time.time >= dj.lastDoubleJumpTime + dj.doubleJumpCooldown && playerStats.isGrounded)
        {
            currentDoubleJumps = dj.doubleJumpCount;
            dj.hasDoubleJump = true;
        }

        if (playerStats.currentState != PlayerStats.States.isFree) return;
        if (playerMovement != null && playerMovement.IsWallJumpLocked) return;

        // Zabrání spuštění ve stejný frame jako normální skok
        if (playerMovement != null && Time.time - playerMovement.LastJumpTime < 0.05f) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && !playerStats.isGrounded && dj.hasDoubleJump && currentDoubleJumps > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, CurrentDoubleJumpForce);
            rb.AddForce(Vector2.up * CurrentDoubleJumpForce, ForceMode2D.Impulse);
            Debug.Log("DoubleJumped");
            if (anim != null) anim.SetTrigger("DoubleJump");

            currentDoubleJumps -= 1;
            dj.lastDoubleJumpTime = Time.time;

            if (currentDoubleJumps <= 0)
            {
                dj.hasDoubleJump = false;
            }
        }
    }

    public void ResetDoubleJump()
    {
        if (playerData != null && playerData.doubleJumpData != null)
        {
            currentDoubleJumps = playerData.doubleJumpData.doubleJumpCount;
            playerData.doubleJumpData.hasDoubleJump = true;
            playerData.doubleJumpData.lastDoubleJumpTime = -playerData.doubleJumpData.doubleJumpCooldown;
        }
    }

    // --- OBNOVENÍ DOUBLE JUMPU PŘI DOPADU NA ZEM (JEN POKUD JE doubleJumpGroundReset == true) ---
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (playerData == null || playerData.doubleJumpData == null || !playerData.doubleJumpData.doubleJumpGroundReset) return;

        if (collision.gameObject.CompareTag("Ground"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    ResetDoubleJump();
                    break;
                }
            }
        }
    }
}