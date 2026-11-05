using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using static UnityEngine.Mesh;

//===============================================================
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
//===============================================================
[System.Serializable]
public class PlayerMoveData
{
    public short speed = 1;
}
//===============================================================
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
//===============================================================
[System.Serializable]
public class DoubleJumpData
{
    public bool hasDoubleJump = false;
    public float lastDoubleJumpTime = 0;
    public float doubleJumpCooldown = 2;
}
//===============================================================
public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance { get; private set; }
    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public Keybinds keybinds;
    public PlayerMoveData playerMoveData;
    public DashData dashData;
    public DoubleJumpData doubleJumpData;

    public long Money = 0;
    public long SkillPoints = 0;

    public int jetpack = 0;
    public int checkpoint = 0;
    public int graphook = 0;
    public int adrenalin = 0;
    public int recharge = 0;
    public int jumppad = 0;
    public int rope = 0;
    public int cloud = 0;
    public int regen = 0;
    public int healthboost = 0;
    public int shield = 0;
    public int glider = 0;

    public int[] skillLevels = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }; // in id order
    public bool[] requiredSkills = new bool[] { false, false, false, false }; //in order dash,doublejump,arachnid,shadowstep
    public void ApplyUpgrade(short id, short value)
    {

        switch (id) // i feel like the guy who does swithc for case 1 print 1 case 2 print 2 :sob:
        {
            case 0:
                playerMoveData.speed = value;
                break;
            case 1:
                dashData.dashDuration = value;
                break;
            case 2:
                dashData.dashSpeed = value;
                break;
            case 3:
                dashData.dashDuration = value;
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

    public void jetpacks()
    {
        if (Money >= 100) jetpack++; Money -= 100;
        
    }
    public void checkpoints()
    {
        if (Money >= 0) checkpoint++;
    }
    public void graphooks()
    {
        if (Money >= 0) graphook++;
    }
    public void adrenalins()
    {
        if (Money >= 0) adrenalin++;
    }
    public void recharges()
    {
        if (Money >= 0) recharge++;
    }
    public void jumppads()
    {
        if (Money >= 0) jumppad++;
    }
    public void ropes()
    {
        if (Money >= 0) rope++;
    }
    public void clouds()
    {
        if (Money >= 0) cloud++;
    }
    public void regens()
    {
        if (Money >= 0) regen++;
    }
    public void healthboosts()
    {
        if (Money >= 0) healthboost++;
    }
    public void shields()
    {
        if (Money >= 0) shield++;
    }
    public void gliders()
    {
        if (Money >= 0) glider++;
    }
}
