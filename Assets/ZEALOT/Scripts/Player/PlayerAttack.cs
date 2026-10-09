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
        if (Input.GetKeyDown(playerStats.playerAttackKey))
        {
            if (Time.time - playerStats.playerLastAttackTime < playerStats.attackCooldown) return;
            Debug.Log("attacked here");

            if (Input.GetKey(KeyCode.S)) { lastDir = 'S'; }
            else if (Input.GetKeyDown(KeyCode.A)) { lastDir = 'A'; }
            else if (Input.GetKeyDown(KeyCode.D)) { lastDir = 'D'; }
            if (Input.GetKeyDown(KeyCode.Space)) { lastJump = Time.time; }

            Vector2 attackOffset = Vector2.zero;
            if (Time.time - lastJump < 0.6 && lastDir == 'S')
            {
                attackOffset = new Vector2(0f, -1f);
            }
            else if (Time.time - lastJump < 0.3)
            {
                attackOffset = new Vector2(0f, 1f);
            }
            else if (lastDir == 'D')
            {
                attackOffset = new Vector2(1f, 0f);
            }
            else if (lastDir == 'S')
            {
                attackOffset = new Vector2(-1f, 0f);
            }
            Vector2 attackCenter = (Vector2)transform.position + attackOffset;
            attackManager.AttackStationary(attackCenter, playerStats.attackSize, 1);
        }

    }
}
