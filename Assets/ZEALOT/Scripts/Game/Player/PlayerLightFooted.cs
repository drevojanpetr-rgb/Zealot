using UnityEngine;

public class PlayerLightFooted : MonoBehaviour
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
    public Vector2 offset = new Vector2(0f, 1.5f);
    public GameObject Exlamation;
    GameObject danger;
    bool Hasexlamation = false;
    float lastDanger = 0f;
    private float lightFootedLastTimeCheck = 0;
    private float lastUsageTime = 0f;
    void Update()
    {
        bool isGliding = false;
        if (Input.GetKey(playerData.keybinds.jumpKey) && (playerData.doubleJumpData.hasDoubleJump == false || Time.time-lastUsageTime < 0.2) && Time.time - playerData.doubleJumpData.lastDoubleJumpTime > 0.5f && playerData.lightFootedData.lightFootedLeft > 0 && playerStats.isGrounded == false && rb.linearVelocityY < 0f)
        {

            if (Time.time - lastUsageTime < 1 || playerData.lightFootedData.lightFootedLeft > 1)
            {
                isGliding = true;
                AudioManager.Instance?.SFXmusic("Glide", 0.85f);
                rb.linearVelocityY = -0.1f;
                playerData.lightFootedData.lightFootedLeft -= Time.deltaTime;
                Debug.Log("should be light");
                if (playerData.lightFootedData.lightFootedLeft < 10 && Time.time - lastDanger > playerData.lightFootedData.lightFootedLeft / 8)
                {
                    if (Hasexlamation)
                    {
                        Destroy(danger);
                        Hasexlamation = false;
                    }
                    else
                    {
                        Vector2 spawnPos = (Vector2)transform.position + offset;
                        danger = Instantiate(Exlamation, spawnPos, Quaternion.identity);
                        danger.transform.SetParent(transform, true);
                        Hasexlamation = true;
                    }
                    lastDanger = Time.time;
                }
                lastUsageTime = Time.time;
            }
        }
        else
        {
            if(Hasexlamation)
            {
                Destroy(danger);
            }
            if (playerData.lightFootedData.lightFootedLeft < playerData.lightFootedData.maxLightFooted && playerStats.isGrounded)
            {
                playerData.lightFootedData.lightFootedLeft += Time.deltaTime;
            }
        }
        animator.SetBool("isGliding", isGliding);
    }
}
