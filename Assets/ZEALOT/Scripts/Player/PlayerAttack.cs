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

    
    void Update()
    {
        if (Input.GetKey(playerStats.playerAttackKey) && Time.time - playerStats.playerLastAttackTime > playerStats.attackCooldown)
        {

            Vector2 attackOffset = Vector2.zero;
            switch (playerStats.lastMove)
            {
                case PlayerStats.Movement.left:
                    attackOffset = new Vector2(-1f, 0f);
                    break;
                case PlayerStats.Movement.right:
                    attackOffset = new Vector2(1f, 0f);
                    break;
                case PlayerStats.Movement.up:
                    attackOffset = new Vector2(0f, 1f);
                    break;
                case PlayerStats.Movement.down:
                    attackOffset = new Vector2(0f, -1f);
                    break;
            }
            Vector2 attackCenter = (Vector2)transform.position + attackOffset;
            attackManager.AttackStationary(attackCenter, playerStats.attackSize, 1);
        }

    }
}
