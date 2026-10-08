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
        if (playerStats.dashCount > 0)
        {
            playerStats.playerHasDash = true;
        }
        if (Input.GetKeyDown(playerStats.playerDashKey))
        {
            if(playerStats.playerHasDash)
            {
                Debug.Log("GotHere");
                float dashDirection = 0f;
                if (Input.GetKey(KeyCode.D)) { dashDirection = 1f;}
                else if (Input.GetKey(KeyCode.A)) { dashDirection = -1f; }
                else
                {
                    if(lastKey=='D'){ dashDirection = 1f; }
                    else { dashDirection = -1f; }
                }

                if (dashDirection != 0f)
                {
                    Debug.Log("Dash");
                    rb.linearVelocity = new Vector2(dashDirection * 30,0f);
                    playerStats.playerDashCount--;
                    playerStats.playerLastDashTime = Time.time;
                }


                
            }
        }
        if (Time.time - playerStats.playerLastDashTime > playerStats.dashCooldown && playerStats.playerDashCount < playerStats.dashCount)
        {
            playerStats.playerDashCount++;
        }
    }
}
