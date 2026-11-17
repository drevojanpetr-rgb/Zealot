using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;

    // Ground check proměnné
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private PlayerStats playerStats;
    private PlayerData playerData => PlayerData.Instance;
    private bool isGrounded = false;
    private float horizontalInput = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        playerStats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        //escape, jo tohle je celkem nahovno sory ze se sem tak vseru IJ
        //if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) ;

        if (Keyboard.current == null) return;

        // 1. Detekce země přes OverlapCircle (pokud je přiřazen groundCheck)
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        if (playerStats == null || playerStats.currentState != PlayerStats.States.isFree) return;

        // 2. Pohyb do stran (Nový Input System)
        horizontalInput = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontalInput = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontalInput = 1f;

        // 3. Jednotná logika pro Skok i Double Jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // První skok ze země
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

                if (anim != null) anim.SetTrigger("Jump");

                // Okamžitě zrušíme stav na zemi, aby si hra nemyslela, že stále stojíš na podlaze
                isGrounded = false;
            }
            // Druhý skok ve vzduchu (Double Jump)
            else if (playerData != null && playerData.doubleJumpData != null && playerData.doubleJumpData.hasDoubleJump)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

                // 2. Teprve teď přidáme sílu výskoku
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

                // 3. Okamžitě odpalujeme animaci
                if (anim != null) anim.SetTrigger("DoubleJump");

                // Spotřebujeme double jump a vypneme ho, dokud postava nedopadne na zem
                playerData.doubleJumpData.hasDoubleJump = false;
                playerData.doubleJumpData.lastDoubleJumpTime = Time.time;

                Debug.Log("DoubleJumped");
            }
        }

        // 4. Aktualizace parametrů v Animatoru
        if (anim != null)
        {
            anim.SetBool("isGrounded", isGrounded);
            anim.SetFloat("speed", Mathf.Abs(horizontalInput));
        }

        // Otočení postavičky
        if (horizontalInput > 0) transform.localScale = new Vector3(2, 2, 1);
        else if (horizontalInput < 0) transform.localScale = new Vector3(-2, 2, 1);
    }

    

    void FixedUpdate()
    {
        // Pohyb probíhá ve FixedUpdate pro plynulou fyziku
        if (playerStats != null && playerStats.currentState == PlayerStats.States.isDashing) return;

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);
        }
    }

    // --- OBNOVENÍ DOUBLE JUMPU AŽ PŘI SKUTEČNÉM DOPADU NA ZEM ---
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            if (playerData != null && playerData.doubleJumpData != null)
            {
                playerData.doubleJumpData.hasDoubleJump = true; // Obnoví se až při reálném dopadu na zem
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}