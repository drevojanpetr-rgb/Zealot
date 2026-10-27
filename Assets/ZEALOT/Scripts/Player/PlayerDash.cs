using System.Runtime.CompilerServices;
using UnityEngine;

public class Dash : MonoBehaviour
{
    private PlayerStats playerStats;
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
       if(Input.GetKeyDown(playerStats.keybinds.dashKey)) 
       {
            if (playerStats.currentState == PlayerStats.States.isFree)
            {
                if (playerStats.dashData.dashCount > 0 && Time.time - playerStats.dashData.lastDashTime > playerStats.dashData.dashDuration+0.15)
                {
                    float dashDir = 0f;  
                        if (playerStats.lastFlatMove == PlayerStats.Movement.right){ dashDir = 1f; }
                        else if(playerStats.lastFlatMove == PlayerStats.Movement.left){ dashDir = -1f; }
                    if (dashDir != 0f)
                    {
                        rb.linearVelocity = new Vector2(dashDir * playerStats.dashData.dashSpeed, 0f);
                        playerStats.dashData.dashCount--;
                        playerStats.currentState = PlayerStats.States.isDashing;
                        playerStats.dashData.lastDashTime = Time.time;
                    }
                    if (animator != null)
                    {
                        animator.SetTrigger("Dash");
                    }
                }
            }
       } 
       //ending dash
       if(Time.time - playerStats.dashData.lastDashTime > playerStats.dashData.dashDuration && playerStats.currentState == PlayerStats.States.isDashing)
       {
            playerStats.currentState = PlayerStats.States.isFree;
            rb.linearVelocity = Vector2.zero;
       }
       //make it so u dont fall mid dash
       if(playerStats.currentState == PlayerStats.States.isDashing)
       {
            rb.linearVelocityY = 0f;
       }
       //dash recharge
       if(Time.time - playerStats.dashData.lastDashTime > playerStats.dashData.dashCooldown&&playerStats.dashData.dashCount < playerStats.dashData.maxdashCount)
       {
            playerStats.dashData.dashCount++;
            playerStats.dashData.lastDashTime += playerStats.dashData.dashCooldown;
       }



    }

}
