using UnityEngine;

public class PlayerShadowStep : MonoBehaviour
{
    private PlayerStats playerStats;
    private PlayerData playerData => PlayerData.Instance;
    private Rigidbody2D rb;
    private Animator animator;
    public GameObject ShadowStepClone;
    GameObject spawnedClone;
    private bool hasClone = false;
    private Vector2 clonePosition;

    void Start()
    {
        playerStats = GetComponent<PlayerStats>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        playerData.shadowStepData.hasSS = true;
    }

    void Update()
    {
        if (hasClone && Time.time - playerData.shadowStepData.lastSS >= playerData.shadowStepData.SSduration)
        {
            hasClone = false;
            Debug.Log("Clone expired");
        }
        if (!hasClone && !playerData.shadowStepData.hasSS)
        {
            if (Time.time - playerData.shadowStepData.lastSS >= playerData.shadowStepData.SScd)
            {
                playerData.shadowStepData.hasSS = true;
            }
        }

        if (Input.GetKeyDown(playerData.keybinds.shadowStepKey))
        {
            if (playerStats.currentState == PlayerStats.States.isFree)
            {
                if (playerData.requiredSkills[3] == true)
                {
                    if (!hasClone)
                    {
                        if (playerData.shadowStepData.hasSS)
                        {
                            if (playerStats.isGrounded)
                            {
                                clonePosition = transform.position;
                                hasClone = true;
                                playerData.shadowStepData.hasSS = false;
                                playerData.shadowStepData.lastSS = Time.time;
                                spawnedClone = Instantiate(ShadowStepClone, transform.position, transform.rotation);
                                AudioManager.Instance?.SFXmusic("ShadowStepPlace");

                                Destroy(spawnedClone, playerData.shadowStepData.SSduration);
                            }
                        }
                    }
                    else
                    {
                        transform.position = clonePosition;
                        rb.linearVelocity = Vector2.zero;
                        hasClone = false;
                        AudioManager.Instance?.SFXmusic("ShadowStepTeleport");
                        Destroy(spawnedClone);
                    }
                }
            }
        }
    }
}