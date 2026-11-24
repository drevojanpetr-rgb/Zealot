using System;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerStats : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;
    void Start()
    {

    }

    //this is for saves
    public static PlayerStats Instance { get; private set; }
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public bool isGrounded = false;
    public float lastGroundTouch = 0;
    //STATES
    public enum States
    {
        isFree,
        isAttacking,
        isDashing,
        isSticking,
        isLockedIn,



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
    public Movement lastFlatMove = Movement.left;

    private float lastJumpTime = 0;
    private bool lastFlatMoveD = true;

    //using this awake for save
    private void Awake()
    {
        Instance = this;
        
    }
    void Update()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
            if (!isGrounded) { lastGroundTouch = Time.time; }
        }

        //last move dir
        if (Input.GetKey(playerData.keybinds.jumpKey))
        {
            lastMove = Movement.up;
            lastJumpTime = Time.time;
        }
        else
        {
            if (Input.GetKey(playerData.keybinds.leftKey))
            {
                lastMove = Movement.left;
                lastFlatMove = Movement.left;
                lastFlatMoveD = false;
            }
            if (Input.GetKey(playerData.keybinds.rightKey))
            {
                lastMove = Movement.right;
                lastFlatMove = Movement.right;
                lastFlatMoveD = true;
            }

            if (Input.GetKey(playerData.keybinds.downKey))
            {
                lastMove = Movement.down;
            }
        }

        if ((lastMove == Movement.up || lastMove == Movement.down) && Time.time > lastJumpTime + 0.5) //cuz it would be wierd if it stayed up
        {

            if (lastFlatMoveD)
            {
                lastMove = Movement.right;
            }
            else
            {
                lastMove = Movement.left;
            }
        }

    }



    [Serializable]
    public class SaveObject
    {
        public Vector2 position;
    }

    public SaveObject Save()
    {
        return new SaveObject
        {
            position = transform.position,
        };
    }
    public void Load(SaveObject saveObject)
    {
        transform.position = saveObject.position;
    }
}
