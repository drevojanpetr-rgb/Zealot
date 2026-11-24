using System.Collections; 
using UnityEngine;

public class PlayerLockIn : MonoBehaviour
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
    private float lastLockIn = 0;
    void Update()
    {
        if (Input.GetKeyDown(playerData.keybinds.lockInKey))
        {
            Debug.Log("keybind");
            if (playerStats.currentState == PlayerStats.States.isFree)
            {
                Debug.Log("IsFree");
                if (playerData.lockInData.secondChance > 0f)
                {
                    Debug.Log("second chance");
                    if (Time.time - lastLockIn > playerData.lockInData.LockInCooldown)
                    {
                        Debug.Log("Tried locking in");
                        StartCoroutine(LockInRoutine());
                    }
                }
            }
        }
    }

    private IEnumerator LockInRoutine()
    {
        lastLockIn = Time.time;
        playerStats.currentState = PlayerStats.States.isLockedIn;


        if (playerData.Health + playerData.lockInData.secondChance <= playerData.MaxHealth)
        {
            playerData.Health += (int)playerData.lockInData.secondChance;
        }
        else
        {
            playerData.Health = playerData.MaxHealth;
        }

        if (playerData.lockInData.secondWind)
        {
            // refresh cooldowns
        }


        Vector2 oldVelocity = rb.linearVelocity;
        float oldGravity = rb.gravityScale;

        // 2. Disable gravity so the player floats/glides along their trajectory
        rb.gravityScale = 0f;

        // 3. Maintain the slowed velocity (e.g., 15% speed) for 1 second
        float duration = 1f;
        float elapsed = 0f;
        float slowFactor = 0.15f; // Tweak between 0.1f and 0.25f for feel

        while (elapsed < duration)
        {
            rb.linearVelocity = oldVelocity * slowFactor;
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        // 4. Restore gravity and original momentum
        rb.gravityScale = oldGravity;
        rb.linearVelocity = oldVelocity;
        playerStats.currentState = PlayerStats.States.isFree;
    }
}