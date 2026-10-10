using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerStats : MonoBehaviour
{
    // Put ur shit here including controls

    //STATES
    public enum States 
    {
        isFree,
        isAttacking,
        isDashing,
    }
    public States currentState = States.isFree;

    public enum Movement
    {
        left,
        right,
        up,
        down,

    }

    public Movement lastMove = Movement.right;

    //moving
    public KeyCode jumpButton = KeyCode.Space;
    public KeyCode moveRight = KeyCode.D;
    public KeyCode moveLeft = KeyCode.A;
    public KeyCode moveDown = KeyCode.S;

    //attacking
    public KeyCode playerAttackKey = KeyCode.Mouse0;
    public float playerLastAttackTime = 0;


    public short attackCooldown = 1;
    public short attackDamage = 1;
    public Vector2 attackSize = new Vector2(1.5f, 1f);



    //double jump
    public bool hasDoubleJump = false;
    public float lastDoubleJumpTime = 0;
    public float doubleJumpCooldown = 2;


    //dash
    public KeyCode playerDashKey = KeyCode.LeftShift;
    public short playerDashCount = 0;
    public float playerLastDashTime = 0;

    public short dashSpeed = 20;
    public double dashDuration = 0.3;
    public short dashCount = 4;
    public float dashCooldown = 3;


    void Update()
    {
        if (Input.GetKeyDown(moveLeft))
        {
            lastMove = Movement.left;
        }
        if (Input.GetKeyDown(moveRight))
        {
            lastMove = Movement.right;
        }
        if (Input.GetKeyDown(jumpButton))
        {
            lastMove = Movement.up;
        }
        if (Input.GetKey(moveDown))
        {
            lastMove = Movement.down;
        }
    }

}
