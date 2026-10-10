using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private PlayerStats playerStats;
    private Rigidbody2D rb;

    private AttackManager attackManager;
    void Start()
    {
        playerStats = GetComponent<PlayerStats>();
        rb = GetComponent<Rigidbody2D>();
        attackManager = GetComponent<AttackManager>();
    }

    private char lastDir = 'A';
    private float lastJump = 0;
    void Update()
    {
        if(Input.GetKeyDown(playerStats.playerAttackKey))
        {
            if(playerStats.currentState == PlayerStats.States.isFree && Time.time - playerStats.playerLastAttackTime < playerStats.attackCooldown)
            {

            }


        }

    }
}
