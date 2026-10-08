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
    {
        if (playerStats.playerDashCount > 0) { playerStats.playerHasDash = true; }
        if(Input.GetKeyDown(playerStats.playerDashKey))
        {
            
            if(playerStats.playerHasDash)
            {
                float dashDir = 0f;
                if(Input.GetKey(KeyCode.A))
                {
                    lastKey = 'A';
                    dashDir = -1f;
                }
                else if(Input.GetKey(KeyCode.D))
                {
                    lastKey = 'D';
                    dashDir = 1f;
                    Debug.Log("GotBeforeDashDDDDD");
                }
                else
                {
                    if(lastKey == 'A') { dashDir = -1f;  }
                    else { dashDir = 1f; }
                }
                Debug.Log("GotBeforeDash");
                if (dashDir != 0f)
                {
                    rb.linearVelocity = new Vector2(dashDir*playerStats.dashSpeed, 0f);
                    playerStats.playerDashCount--;
                    playerStats.isDashing = true;
                    playerStats.playerLastDashTime = Time.time;
                    Debug.Log("Dashed");

                }
            }



        }
        if(Time.time - playerStats.playerLastDashTime > playerStats.dashDuration && playerStats.isDashing)
        {
            playerStats.isDashing = false;
            rb.linearVelocity = Vector2.zero;
        }
        if(playerStats.isDashing) { rb.linearVelocityY = 0f;  }


        if(Time.time - playerStats.playerLastDashTime > playerStats.dashCooldown && playerStats.playerDashCount < playerStats.dashCount)
        {
            playerStats.playerLastDashTime = Time.time;
            playerStats.playerDashCount++;


        }

    }

}
