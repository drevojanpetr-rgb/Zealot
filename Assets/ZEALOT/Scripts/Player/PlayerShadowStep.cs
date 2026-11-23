using UnityEngine;

public class PlayerShadowStep : MonoBehaviour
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
    private bool hasClone = false;
    private Vector2 clonePosition;
    void Update()
    {
      
        if (Input.GetKeyDown(playerData.keybinds.shadowStepKey))
        {
            Debug.Log("0");
            if (playerStats.currentState == PlayerStats.States.isFree)
            {
                Debug.Log("1");
                if (playerData.requiredSkills[3] == true)
                {
                    Debug.Log("2");
                    if (Time.time - playerData.shadowStepData.lastSS > playerData.shadowStepData.SScd)
                    {
                        playerData.shadowStepData.hasSS = true;
                    }
                    if(Time.time - playerData.shadowStepData.lastSS > playerData.shadowStepData.SSduration)
                    {
                        
                    }
                    if(!hasClone)
                    {
                        if(playerData.shadowStepData.hasSS)
                        {
                            clonePosition = transform.position;
                            playerData.shadowStepData.hasSS = false;
                            playerData.shadowStepData.lastSS = Time.time;
                            Debug.Log("Pos saved");
                        }
                    }
                    else
                    {
                        if(Time.time - playerData.shadowStepData.lastSS < playerData.shadowStepData.SSduration)
                        {
                            transform.position = clonePosition;
                            hasClone = false;
                            Debug.Log("Pos Loaded");
                        }
                        else
                        {
                            hasClone = false;
                        }
                    }


                }
            }

        }
    }
}
