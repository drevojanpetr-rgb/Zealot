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
    private PlayerStats playerStats;
    private bool isGrounded = false;
    private float horizontalInput = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerStats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // 1. Detekce země přes OverlapCircle
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        // 2. Obnova Double Jumpu při pobytu na zemi
        if (isGrounded)
        {
            playerStats.hasDoubleJump = true;
        }

        if (playerStats == null || playerStats.currentState != PlayerStats.States.isFree) return;

        // 3. Pohyb do stran (Nový Input System)
        horizontalInput = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontalInput = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontalInput = 1f;

        // 4. Jednotná logika pro Skok i Double Jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            // První skok ze země
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                GetComponent<Animator>().SetTrigger("Jump");
            }
            // Druhý skok ve vzduchu (Double Jump)
            else if (playerStats.hasDoubleJump)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); // Reset padací rychlosti pro okamžitý výskok
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

                GetComponent<Animator>().SetTrigger("DoubleJump"); // Spuštění animace plamene

                playerStats.hasDoubleJump = false;
                playerStats.lastDoubleJumpTime = Time.time;
                Debug.Log("DoubleJumped");
            }
        }

        // 5. Aktualizace parametrů v Animatoru
        GetComponent<Animator>().SetBool("isGrounded", isGrounded);
        GetComponent<Animator>().SetFloat("speed", Mathf.Abs(horizontalInput));

        // Otočení postavičky
        if (horizontalInput > 0) transform.localScale = new Vector3(2, 2, 1);
        else if (horizontalInput < 0) transform.localScale = new Vector3(-2, 2, 1);
    }

    void FixedUpdate()
    {

        if (playerStats != null && playerStats.currentState == PlayerStats.States.isDashing) return;

        rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            if (playerStats != null)
            {
                playerStats.hasDoubleJump = true;
            }
        }
    }