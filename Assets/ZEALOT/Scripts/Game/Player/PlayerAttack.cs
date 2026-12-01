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


     /*   void Update()
    {
        if (playerStats.currentState == PlayerStats.States.isFree)
        {
        if (Input.GetKey(playerStats.playerAttackKey) && Time.time - playerStats.playerLastAttackTime > playerStats.attackCooldown)
            {

                Vector2 attackOffset = Vector2.zero;
                Vector2 attackKB = Vector2.zero;
                switch (playerStats.lastMove)
                {
                    case PlayerStats.Movement.left:
                        attackOffset = new Vector2(-3f, 0f);
                        attackKB = new Vector2(5f, 0f);
                        break;
                    case PlayerStats.Movement.right:
                        attackOffset = new Vector2(3f, 0f);
                        attackKB = new Vector2(-5f, 0f);
                        break;
                    case PlayerStats.Movement.up:
                        attackOffset = new Vector2(0f, 3f);
                        attackKB = new Vector2(0f, -5f);
                        break;
                    case PlayerStats.Movement.down:
                        attackOffset = new Vector2(0f, -3f);
                        attackKB = new Vector2(0f, 5f);
                        break;
                }
                playerStats.playerLastAttackTime = Time.time;
                Vector2 attackCenter = (Vector2)transform.position + attackOffset;
                attackManager.AttackStationary(attackCenter, playerStats.attackSize, 1);
                playerStats.currentState = PlayerStats.States.isAttacking;
                rb.linearVelocity = Vector2.zero;
                rb.linearVelocity = attackKB;
            }
        }
        if(Time.time - playerStats.playerLastAttackTime > playerStats.attackDuration && playerStats.currentState == PlayerStats.States.isAttacking)
        {
            playerStats.currentState = PlayerStats.States.isFree;
        }

    } */
}
