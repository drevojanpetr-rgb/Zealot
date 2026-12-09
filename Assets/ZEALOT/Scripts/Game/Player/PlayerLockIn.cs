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
    private float lastLockIn = -999f;

    public float CooldownRemaining =>
        playerData == null || playerData.lockInData == null
            ? 0f
            : Mathf.Max(0f, (lastLockIn + playerData.lockInData.LockInCooldown) - Time.time);

    public bool IsReady =>
        playerData != null
        && playerData.lockInData != null
        && playerData.lockInData.secondChance > 0f
        && CooldownRemaining <= 0f;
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
        animator.SetBool("isLockedIn", true);
        AudioManager.Instance?.SFXmusic("LockIn");


        if (playerData.health + playerData.lockInData.secondChance <= playerData.maxHealth)
        {
            playerData.health += (int)playerData.lockInData.secondChance;
        }
        else
        {
            playerData.health = playerData.maxHealth;
        }

        if (playerData.lockInData.secondWind)
        {
            playerData.dashData.dashCount = playerData.dashData.maxdashCount;
            playerData.doubleJumpData.hasDoubleJump = true;
            playerData.lightFootedData.lightFootedLeft = playerData.lightFootedData.maxLightFooted;
        }


        Vector2 oldVelocity = rb.linearVelocity;
        float oldGravity = rb.gravityScale;


        rb.gravityScale = 0f;


        float duration = 1f;
        float elapsed = 0f;
        float slowFactor = 0.15f; 

        while (elapsed < duration)
        {
            rb.linearVelocity = oldVelocity * slowFactor;
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }


        rb.gravityScale = oldGravity;
        rb.linearVelocity = oldVelocity;
        playerStats.currentState = PlayerStats.States.isFree;
        animator.SetBool("isLockedIn", false);
    }
}