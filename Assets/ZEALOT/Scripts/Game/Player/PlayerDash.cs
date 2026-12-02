using System.Runtime.CompilerServices;
using UnityEngine;

public class Dash : MonoBehaviour
{
    private PlayerStats playerStats;
    private PlayerData playerData => PlayerData.Instance;
    private Rigidbody2D rb;
    private Animator animator;
    void Start()
    {
        playerStats = GetComponent<PlayerStats>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }


    void Update()
    {   //dash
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
                        rb.linearVelocity = new Vector2(dashDir * playerData.dashData.dashSpeed, 0f);
                        playerData.dashData.dashCount--;
                        playerStats.currentState = PlayerStats.States.isDashing;
                        playerData.dashData.lastDashTime = Time.time;
                    }
                    if (animator != null)
                    {
                        animator.SetTrigger("Dash");
                    }
                }
            }
        }
        //ending dash
        if (Time.time - playerData.dashData.lastDashTime > playerData.dashData.dashDuration && playerStats.currentState == PlayerStats.States.isDashing)
        {
            playerStats.currentState = PlayerStats.States.isFree;
            rb.linearVelocity = Vector2.zero;
        }
        //make it so u dont fall mid dash
        if (playerStats.currentState == PlayerStats.States.isDashing)
        {
            rb.linearVelocityY = 0f;
        }
        //dash recharge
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

}