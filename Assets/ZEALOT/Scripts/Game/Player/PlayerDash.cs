using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Dash : MonoBehaviour
{
    private PlayerStats playerStats;
    private PlayerData playerData => PlayerData.Instance;
    private Rigidbody2D rb;
    private Animator animator;
    private Collider2D playerCollider;

    void Start()
    {
        playerStats = GetComponent<PlayerStats>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        // Dash
        if (Input.GetKeyDown(playerData.keybinds.dashKey) && !CameraZoom.InputBlocked)
        {
            if (playerStats.currentState == PlayerStats.States.isFree)
            {
                if (playerData.dashData.dashCount > 0 && Time.time - playerData.dashData.lastDashTime > playerData.dashData.dashDuration + 0.1)
                {
                    float dashDir = 0f;
                    if (playerStats.lastFlatMove == PlayerStats.Movement.right) { dashDir = 1f; }
                    else if (playerStats.lastFlatMove == PlayerStats.Movement.left) { dashDir = -1f; }
                    if (dashDir != 0f)
                    {
                        if (AudioManager.Instance != null)
                        {
                            AudioManager.Instance.SFXmusic("Dash" + Random.Range(1, 4));
                        }
                        rb.linearVelocity = new Vector2(dashDir * playerData.dashData.dashSpeed, 0f);
                        playerData.dashData.dashCount--;
                        playerStats.currentState = PlayerStats.States.isDashing;
                        playerData.dashData.lastDashTime = Time.time;
                    }
                    if (animator != null)
                    {
                        if (playerData.dashData.justData)
                        {
                            animator.SetTrigger("JustData");
                        }
                        else
                        {
                            animator.SetTrigger("Dash");
                        }
                    }
                }
            }
        }

        // Ending dash
        if (Time.time - playerData.dashData.lastDashTime > playerData.dashData.dashDuration && playerStats.currentState == PlayerStats.States.isDashing)
        {
            playerStats.currentState = PlayerStats.States.isFree;
            rb.linearVelocity = Vector2.zero;
        }

        // Make it so you don't fall mid-dash
        if (playerStats.currentState == PlayerStats.States.isDashing)
        {
            rb.linearVelocityY = 0f;
        }

        // Dash recharge
        if (Time.time - playerData.dashData.lastDashTime > playerData.dashData.dashCooldown && playerData.dashData.dashCount < playerData.dashData.maxdashCount)
        {
            playerData.dashData.dashCount++;
            playerData.dashData.lastDashTime += playerData.dashData.dashCooldown;
        }

        if (playerData.dashData.dashGroundReset == true)
        {
            if (playerStats.isGrounded)
            {
                playerData.dashData.dashCount = playerData.dashData.maxdashCount;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDashThrough(other);
    }

    // Handles dashing when already standing right next to the wall inside the trigger
    private void OnTriggerStay2D(Collider2D other)
    {
        TryDashThrough(other);
    }

    private void TryDashThrough(Collider2D other)
    {
        if (playerData.dashData.justData && playerStats.currentState == PlayerStats.States.isDashing)
        {
            if (other.CompareTag("JustDatable"))
            {
                foreach (Collider2D col in other.GetComponentsInParent<Collider2D>())
                {
                    // Find the solid collider on the block (not the trigger) and ignore it
                    if (!col.isTrigger && !Physics2D.GetIgnoreCollision(playerCollider, col))
                    {
                        Physics2D.IgnoreCollision(playerCollider, col, true);
                        StartCoroutine(DashThrough(col));
                    }
                }
            }
        }
    }

    private IEnumerator DashThrough(Collider2D solidBlockCollider)
    {
        // Wait until the dash finishes AND the player is completely out of the block
        while (solidBlockCollider != null && (playerStats.currentState == PlayerStats.States.isDashing || playerCollider.IsTouching(solidBlockCollider)))
        {
            yield return null;
        }

        if (solidBlockCollider != null)
        {
            Physics2D.IgnoreCollision(playerCollider, solidBlockCollider, false);
        }
    }
}