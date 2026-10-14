using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;

    private Rigidbody2D rb;
    private PlayerStats playerStats;
    private bool isGrounded = false;
    private float horizontalInput = 0f;
    private bool jumpRequested = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerStats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (playerStats == null || playerStats.currentState != PlayerStats.States.isFree) return;

        // Pohyb doleva / doprava
        horizontalInput = 0f;
        if (Input.GetKey(playerStats.moveLeft)) horizontalInput = -1f;
        
        if (Input.GetKey(playerStats.moveRight)) horizontalInput = 1f;

        // jump
        if (Input.GetKeyDown(playerStats.jumpButton))
        {
            jumpRequested = true;
        }

        // Obnova double jumpu po uplynutí cooldownu (pouze pokud je spotřebován)
        if (!playerStats.hasDoubleJump && Time.time - playerStats.lastDoubleJumpTime > playerStats.doubleJumpCooldown)
        {
            playerStats.hasDoubleJump = true;
        }
    }

    void FixedUpdate()
    {
        // Pohyb postavy (pokud nedashuje)
        if (playerStats != null && playerStats.currentState == PlayerStats.States.isDashing)
        {
            return;
        }

        rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);

        // Zpracování skoku v rámci fyzikálního cyklu
        if (jumpRequested)
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); // Vynulování vertikální rychlosti před skokem
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
            else if (playerStats.hasDoubleJump)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                playerStats.hasDoubleJump = false;
                playerStats.lastDoubleJumpTime = Time.time;
                Debug.Log("DoubleJumped");
            }

            jumpRequested = false; // Resetování požadavku na skok
        }
    }

    // Ground check přes kolize
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            playerStats.hasDoubleJump = true; 
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = false;
    }
}