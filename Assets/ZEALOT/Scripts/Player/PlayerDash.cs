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
        if (playerStats.playerDashCount > 0)
        {
            playerStats.playerHasDash = true;
        }
        else
        {
            playerStats.playerHasDash = false;
        }
        if (Input.GetKeyDown(playerStats.playerDashKey))
        {
            if(playerStats.playerHasDash)
            {
                Debug.Log("Dashes left: " + playerStats.playerDashCount);
                float dashDirection = 0f;
                if (Input.GetKey(KeyCode.D)) { dashDirection = 1f;lastKey = 'D'; }
                else if (Input.GetKey(KeyCode.A)) { dashDirection = -1f; lastKey = 'A'; }
                else
                {
                    if(lastKey=='D'){ dashDirection = 1f; }
                    else { dashDirection = -1f; }
                }

                if (dashDirection != 0f)
                {

                    rb.linearVelocity = new Vector2(dashDirection * 15,0f);
                    playerStats.playerDashCount--;
                    playerStats.playerLastDashTime = Time.time;

                }


                
            }
        }
        if(Time.time - playerStats.playerLastDashTime > 0.3 )
        {
            rb.linearVelocity = new Vector2(0,0f);
        }


        if (Time.time - playerStats.playerLastDashTime > playerStats.dashCooldown && playerStats.playerDashCount < playerStats.dashCount)
        {
            playerStats.playerDashCount++;
        }
    }
}
