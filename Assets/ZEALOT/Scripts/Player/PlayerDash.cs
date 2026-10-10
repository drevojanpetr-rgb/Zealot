using System.Runtime.CompilerServices;
using UnityEngine;

public class Dash : MonoBehaviour
{
    private PlayerStats playerStats;
    private Rigidbody2D rb;
    void Start()
    {
        playerStats = GetComponent<PlayerStats>();
        rb = GetComponent<Rigidbody2D>();
    }

    private char lastKey = 'A';

    void Update()
    {   //dash
       if(Input.GetKeyDown(playerStats.playerDashKey)) 
       {
            if (playerStats.currentState == PlayerStats.States.isFree)
            {
                if (playerStats.playerDashCount > 0 && Time.time - playerStats.playerLastDashTime > playerStats.dashDuration+0.2)
                {
                    Debug.Log("almostDashed");
                    float dashDir = 0f;
                    if (Input.GetKey(KeyCode.D)){ lastKey = 'D';dashDir = 1f; }
                    else if (Input.GetKey(KeyCode.A)){ lastKey = 'A';dashDir = -1f; }
                    else
                    {
                        if (lastKey == 'D'){ dashDir = 1f; }
                        else{ dashDir = -1f; }
                    }
                    if (dashDir != 0f)
                    {
                        Debug.Log("dashed");
                        rb.linearVelocity = new Vector2(dashDir * playerStats.dashSpeed, 0f);
                        playerStats.playerDashCount--;
                        playerStats.currentState = PlayerStats.States.isDashing;
                        playerStats.playerLastDashTime = Time.time;
                    }
                }
            }
       } 
       //ending dash
       if(Time.time - playerStats.playerLastDashTime > playerStats.dashDuration && playerStats.currentState == PlayerStats.States.isDashing)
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
       if(Time.time - playerStats.playerLastDashTime > playerStats.dashCooldown&&playerStats.playerDashCount < playerStats.dashCount)
       {
            playerStats.playerDashCount++;
            playerStats.playerLastDashTime += playerStats.dashCooldown;
       }



    }

}
