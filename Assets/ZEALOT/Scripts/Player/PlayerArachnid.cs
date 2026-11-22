using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerArachnid : MonoBehaviour
{
    private PlayerStats playerStats;
    private PlayerMovement playerMovement;
    private PlayerData playerData => PlayerData.Instance;
    private Rigidbody2D rb;
    private Animator animator;

    [Header("Nastavení lezení a odrazu")]
    [SerializeField] private float wallJumpForceX = 10f;       //jak daleko poleti
    [SerializeField] private float wallJumpForceY = 12f;       //jak vysoko poleti
    [SerializeField] private float wallJumpControlLock = 0.2f; // po jak dlohy dobe muze zase ovladat ve vzduchu
    [SerializeField] private float reStickCooldown = 0.25f;    //po jak dlouhy dobe muze se znovu prilepit

    private bool isSticking = false;
    private float defaultGravity;
    private Vector2 wallNormal;
    private float lastWallJumpTime = -10f;

    void Start()
    {
        playerStats = GetComponent<PlayerStats>();
        playerMovement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        defaultGravity = rb.gravityScale;
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (playerData == null || !playerData.requiredSkills[2]) return;

        if (isSticking)
        {
            // kdyz das neco jinyho nez jump odletis ze zdi proste
            if (playerStats.currentState != PlayerStats.States.isSticking)
            {
                DetachFromWall();
                return;
            }

            // proste odraz mezernikem
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                WallJump();
            }
            // kdyz zmackne dolu proste spadne
            else if (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame)
            {
                lastWallJumpTime = Time.time;
                DetachFromWall();
            }
        }
    }

    private void WallJump()
    {
        lastWallJumpTime = Time.time;
        DetachFromWall();

        // aby movement nic neprepisoval chvilku 
        if (playerMovement != null)
        {
            playerMovement.TriggerWallJumpLock(wallJumpControlLock);
        }

        // odraz od zdi
        Vector2 jumpDirection = new Vector2(wallNormal.x * wallJumpForceX, wallJumpForceY);
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(jumpDirection, ForceMode2D.Impulse);

        // otoceni postavy
        if (wallNormal.x > 0)
        {
            transform.localScale = new Vector3(2, 2, 1);
            playerStats.lastMove = PlayerStats.Movement.right;
            playerStats.lastFlatMove = PlayerStats.Movement.right;
        }
        else if (wallNormal.x < 0)
        {
            transform.localScale = new Vector3(-2, 2, 1);
            playerStats.lastMove = PlayerStats.Movement.left;
            playerStats.lastFlatMove = PlayerStats.Movement.left;
        }

        if (animator != null) animator.SetTrigger("Jump");
    }

    private void DetachFromWall()
    {
        isSticking = false;
        rb.gravityScale = defaultGravity;

        if (playerStats.currentState == PlayerStats.States.isSticking)
        {
            playerStats.currentState = PlayerStats.States.isFree;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (playerData == null || !playerData.requiredSkills[2]) return;
        if (Time.time < lastWallJumpTime + reStickCooldown) return;
        if (playerStats.currentState != PlayerStats.States.isFree) return;

        if (collision.gameObject.CompareTag("wall"))
        {
            Vector2 normal = collision.contacts[0].normal;

            if (Mathf.Abs(normal.x) > 0.5f)
            {
                isSticking = true;
                wallNormal = normal;
                playerStats.currentState = PlayerStats.States.isSticking;

                // vynulovani pohybu a prilepeni
                rb.linearVelocity = Vector2.zero;
                rb.gravityScale = 0f;

                if (playerData.doubleJumpData != null)
                {
                    playerData.doubleJumpData.hasDoubleJump = true;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("wall") && isSticking)
        {
            DetachFromWall();
        }
    }
}