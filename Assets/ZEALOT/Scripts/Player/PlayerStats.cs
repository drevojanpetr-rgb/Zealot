using System;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

[System.Serializable]
public class Keybinds
{
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode rightKey = KeyCode.D;
    public KeyCode leftKey = KeyCode.A;
    public KeyCode downKey = KeyCode.S;

    public KeyCode dashKey = KeyCode.LeftShift;
    public KeyCode attackKey = KeyCode.Mouse0;
    //----------------------------------------------------
    public KeyCode saveButton = KeyCode.O;
    public KeyCode loadButton = KeyCode.L;
    

}
[System.Serializable]
public class PlayerMoveData
{
    public short speed = 1;
}

[System.Serializable]
public class DashData
{
    public short dashSpeed = 20;
    public double dashDuration = 0.3;
    public float dashCooldown = 3;
    public short dashCount = 4;
    public short maxdashCount = 4;
    public float lastDashTime = 0;
    public bool dashGroundReset = true;
}

[System.Serializable]
public class DoubleJumpData
{
    public bool hasDoubleJump = false;
    public float lastDoubleJumpTime = 0;
    public float doubleJumpCooldown = 2;
}




public class PlayerStats : MonoBehaviour
{
    public Keybinds keybinds;
    public PlayerMoveData playerMoveData;
    public DashData dashData;
    public DoubleJumpData doubleJumpData;
    


    public long Money = 0;
    public long SkillPoints = 0;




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


    public float playerLastAttackTime = 0;


    public short attackCooldown = 1;
    public short attackDamage = 1;
    public double attackDuration = 0.3;
    public Vector2 attackSize = new Vector2(5f, 3f);














    public int[] skillLevels = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }; // in id order
    public bool[] requiredSkills = new bool[] { false, false, false, false }; //in order dash,doublejump,arachnid,shadowstep
    public void ApplyUpgrade(short id,short value)
    {
        switch(id) // i feel like the guy who does swithc for case 1 print 1 case 2 print 2 :sob:
        {
            case 0: playerMoveData.speed = value;
                break;
            case 1: dashData.dashDuration = value;
                break;
            case 2: dashData.dashSpeed = value;
                break;
            case 3: dashData.dashDuration = value;
                break;
            case 4:
                break;
            case 5:
                break;
            case 6:
                break;
            case 7:
                break;
            case 8:
                break;
            case 9:
                break;
            case 10:
                break;
            case 11:
                break;
            case 12:
                break;
            case 13:
                break;
            case 14:
                break;
            case 15:
                break;
            case 16:
                break;
            case 17:
                break;
            case 18:
                break;
            case 19:
                break;
            case 20:
                break;
            case 21:
                break;
            case 22:
                break;
            case 23:
                break;
            case 24:
                break;
            case 25:
                break;
            case 26:
                break;
            case 27:
                break;
        }
    }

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
        if (Input.GetKey(keybinds.jumpKey))
        {
            Debug.Log("Changed to jump");
            lastMove = Movement.up;
            lastJumpTime = Time.time;
        }
        else
        {
            if (Input.GetKey(keybinds.leftKey))
            {
                lastMove = Movement.left;
                lastFlatMove = Movement.left;
                lastFlatMoveD = false;
            }
            if (Input.GetKey(keybinds.rightKey))
            {
                lastMove = Movement.right;
                lastFlatMove = Movement.right;
                lastFlatMoveD = true;
            }

            if (Input.GetKey(keybinds.downKey))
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
