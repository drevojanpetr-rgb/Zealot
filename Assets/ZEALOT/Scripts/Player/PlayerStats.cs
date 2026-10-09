using Unity.VisualScripting;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    // Put ur shit here including controls

    //STATES
    public bool isDashing = false;
    public bool hasDoubleJump = true;




    //attacking
    public KeyCode playerAttackKey = KeyCode.Mouse0;
    public float playerLastAttackTime = 0;


    public short attackCooldown = 1;
    public short attackDamage = 1;
    public Vector2 attackSize = new Vector2(1.5f, 1f);



    //double jump
    public float lastDoubleJumpTime = 0;
    public float doubleJumpCooldown = 2;


    //dash
    public KeyCode playerDashKey = KeyCode.LeftShift;
    public bool playerHasDash = false;
    public short playerDashCount = 0;
    public float playerLastDashTime = 0;

    public short dashSpeed = 20;
    public double dashDuration = 0.3;
    public short dashCount = 1;
    public float dashCooldown = 3;

}
