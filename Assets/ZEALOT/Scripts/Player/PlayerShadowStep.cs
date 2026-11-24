using UnityEditor;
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

        // Allow immediate use when the scene starts
        playerData.shadowStepData.hasSS = true;
    }

    void Update()
    {
        // 1. Auto-expire the clone in the background if time runs out (even if they don't press the key)
        if (hasClone && Time.time - playerData.shadowStepData.lastSS >= playerData.shadowStepData.SSduration)
        {
            hasClone = false;
            Debug.Log("Clone expired");
        }

        // 2. Recharge the skill once cooldown finishes
        if (!hasClone && !playerData.shadowStepData.hasSS)
        {
            if (Time.time - playerData.shadowStepData.lastSS >= playerData.shadowStepData.SScd)
            {
                playerData.shadowStepData.hasSS = true;
            }
        }

        // 3. Handle key press
        if (Input.GetKeyDown(playerData.keybinds.shadowStepKey))
        {
            Debug.Log("0");
            if (playerStats.currentState == PlayerStats.States.isFree)
            {
                Debug.Log("1");
                if (playerData.requiredSkills[3] == true)
                {
                    Debug.Log("2");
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

                                Destroy(spawnedClone, playerData.shadowStepData.SSduration);
                            }
                        }
                    }
                    else
                    {
                        transform.position = clonePosition;
                        rb.linearVelocity = Vector2.zero; 
                        hasClone = false;
                        Destroy(spawnedClone);
                        
                    }
                }
            }
        }
    }
}