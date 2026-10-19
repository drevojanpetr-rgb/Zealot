using System;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;


[System.Serializable]
public class DoubleJumpData{
    public short doubleJumpCount = 0; // ammount change
    public float doubleJumpCooldown = 2; // flat change
    public float doubleJumpHeight = 1; //multiplier change
    public bool hasDoubleJump = false;
    public float lastDoubleJumpTime = 0;
}

[System.Serializable]
public class DashData{
    public short DashCount = 4; // ammount change
    public float dashCooldown = 3; // flat change
    public short dashSpeed = 20;  // multiplier change
    public double dashDuration = 0.3; // multiplier change
    public float LastDashTime = 0;
    public short MaxdashCount = 4;
}





public class PlayerStats : MonoBehaviour
{
    // Put ur shit here including controls

    //this is for saves
    public static PlayerStats Instance { get; private set; }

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
    public Movement lastFlatMove = Movement.left;

    //Muns
    public long Money = 0;

    //levels of skills
    public short[] skillLevels = new short[] { 0, 0, 0, 0, 0 };
    public void ApplySkillUpgrade(short id,short ammount,short flatBuff)
    {
        switch(id)
        {
            case 0:
                break;
            case 1:
                break;



        }
    }



    //binds
    public KeyCode jumpButton = KeyCode.Space;
    public KeyCode moveRight = KeyCode.D;
    public KeyCode moveLeft = KeyCode.A;
    public KeyCode moveDown = KeyCode.S;
    public KeyCode playerAttackKey = KeyCode.Mouse0;
    //saving
    public KeyCode saveButton = KeyCode.O;
    public KeyCode loadButton = KeyCode.L;
    public KeyCode playerDashKey = KeyCode.LeftShift;

    //attacking

    public float playerLastAttackTime = 0;


    public short attackCooldown = 1;
    public short attackDamage = 1;
    public double attackDuration = 0.3;
    public Vector2 attackSize = new Vector2(5f, 3f);







    private float lastJumpTime = 0;
    private bool lastFlatMoveD = true;

    //using this awake for save

    private void Awake()
    {
        Instance = this;
        
    }
    void Update()
    {


        //last move dir


        if (Input.GetKey(jumpButton))
        {
            Debug.Log("Changed to jump");
            lastMove = Movement.up;
            lastJumpTime = Time.time;
        }
        else
        {
            if (Input.GetKey(moveLeft))
            {
                lastMove = Movement.left;
                lastFlatMove = Movement.left;
                lastFlatMoveD = false;
            }
            if (Input.GetKey(moveRight))
            {
                lastMove = Movement.right;
                lastFlatMove = Movement.right;
                lastFlatMoveD = true;
            }

            if (Input.GetKey(moveDown))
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
        Debug.Log("after check and change : " + lastMove);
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
