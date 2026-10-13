using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;

    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    private bool isGrounded;

    private Rigidbody2D rb;
    private PlayerStats PlayerStats;

    private float horizontalInput=0f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        PlayerStats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        horizontalInput = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontalInput = -1f;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontalInput = 1f;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {

            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            GetComponent<Animator>().SetTrigger("Jump");

        }
        else if (PlayerStats.hasDoubleJump && Keyboard.current.spaceKey.wasPressedThisFrame)
        {

            rb.linearVelocityY = 0f;

            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            PlayerStats.hasDoubleJump = false;

            PlayerStats.lastDoubleJumpTime = Time.time;

            Debug.Log("DoubleJumped");

        }

        if (Time.time - PlayerStats.lastDoubleJumpTime > PlayerStats.doubleJumpCooldown)
        {

            PlayerStats.hasDoubleJump = true;

            PlayerStats.lastDoubleJumpTime = Time.time;

        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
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

    }

    void FixedUpdate()
    {
        if(PlayerStats != null&&PlayerStats.isDashing)return;
        rb.linearVelocity =  new Vector2 (horizontalInput * speed, rb.linearVelocity.y);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded=false;
    }

}