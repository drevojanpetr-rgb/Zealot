using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;

    // CHYBĚJÍCÍ PROMĚNNÉ PRO GROUND CHECK:
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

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

        // Nyní již proměnné existují
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        if (playerStats == null || playerStats.currentState != PlayerStats.States.isFree) return;

        // Pohyb doleva / doprava
        horizontalInput = 0f;
        if (Input.GetKey(playerStats.keybinds.leftKey)) horizontalInput = -1f;
        if (Input.GetKey(playerStats.keybinds.rightKey)) horizontalInput = 1f;

        // jump
        if (Input.GetKeyDown(playerStats.keybinds.jumpKey))
        {
            jumpRequested = true;
        }

        // Obnova double jumpu
        if (!playerStats.doubleJumpData.hasDoubleJump && Time.time - playerStats.doubleJumpData.lastDoubleJumpTime > playerStats.doubleJumpData.doubleJumpCooldown)
        {
            playerStats.doubleJumpData.hasDoubleJump = true;
        }

        // Inputy pomocí nového Input Systému (původní kód z vašeho scriptu)
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontalInput = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontalInput = 1f;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            GetComponent<Animator>().SetTrigger("Jump");
        }
        else if (playerStats.doubleJumpData.hasDoubleJump && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.linearVelocityY = 0f;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            playerStats.doubleJumpData.hasDoubleJump = false;
            playerStats.doubleJumpData.lastDoubleJumpTime = Time.time;
            Debug.Log("DoubleJumped");
        }

        if (Time.time - playerStats.doubleJumpData.lastDoubleJumpTime > playerStats.doubleJumpData.doubleJumpCooldown)
        {
            playerStats.doubleJumpData.hasDoubleJump = true;
            playerStats.doubleJumpData.lastDoubleJumpTime = Time.time;
        }

        GetComponent<Animator>().SetBool("isGrounded", isGrounded);
        float horizontal = Input.GetAxisRaw("Horizontal");
        GetComponent<Animator>().SetFloat("speed", Mathf.Abs(horizontal));

        if (horizontal > 0)
        {
            transform.localScale = new Vector3(2, 2, 1);
        }
        else if (horizontal < 0)
        {
            transform.localScale = new Vector3(-2, 2, 1);
        }
    } // <-- ZDE KONČÍ UPDATE. Ve vašem kódu tato závorka chyběla a vše pod ní bylo "zaseknuté" uvnitř.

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
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                GetComponent<Animator>().SetTrigger("Jump");
            }
            else if (playerStats.doubleJumpData.hasDoubleJump)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                GetComponent<Animator>().SetTrigger("Jump");
                playerStats.doubleJumpData.hasDoubleJump = false;
                playerStats.doubleJumpData.lastDoubleJumpTime = Time.time;
                Debug.Log("DoubleJumped");
            }

            jumpRequested = false;
        }
    }

    // Ground check přes kolize
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            playerStats.doubleJumpData.hasDoubleJump = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = false;
    }
}