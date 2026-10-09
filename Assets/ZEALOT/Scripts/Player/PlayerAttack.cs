using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private PlayerStats playerStats;
    private Rigidbody2D rb;
    void Start()
    {
        playerStats = GetComponent<PlayerStats>();
        rb = GetComponent<Rigidbody2D>();
    }

    private char lastDir = 'A';
    private float lastJump = 0;
    void Update()
    {



        if (Input.GetKey(KeyCode.S)) { lastDir = 'S'; }
        else if (Input.GetKeyDown(KeyCode.A)){lastDir = 'A';}
        else if(Input.GetKeyDown(KeyCode.D)){ lastDir = 'D';}
        if(Input.GetKeyDown(KeyCode.Space))
        {lastJump = Time.time;}
    }
}
