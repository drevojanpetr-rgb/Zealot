using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class Keybinds
{
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode rightKey = KeyCode.D;
    public KeyCode leftKey = KeyCode.A;
    public KeyCode downKey = KeyCode.S;

    public KeyCode dashKey = KeyCode.LeftShift;
    public KeyCode attackKey = KeyCode.Mouse0;
    public KeyCode shadowStepKey = KeyCode.LeftControl;
    public KeyCode lockInKey = KeyCode.F;
    public KeyCode saveButton = KeyCode.O;
    public KeyCode loadButton = KeyCode.L;
    public KeyCode escape = KeyCode.Escape;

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
    public float dashCooldown = 3f;
    public short dashCount = 4;
    public short maxdashCount = 4;
    public float lastDashTime = 0f;
    public bool dashGroundReset = false;
    public bool justData = false;
}

[System.Serializable]
public class DoubleJumpData
{
    public bool hasDoubleJump = false;
    public float lastDoubleJumpTime = 0f;
    public float doubleJumpCooldown = 2f;
}

[System.Serializable]
public class ShadowStepData
{
    public bool hasSS = false;
    public float lastSS = 0f;
    public float SScd = 10f;
    public float SSduration = 5f;
}
[System.Serializable]
public class LightFootedData
{
    public float lightFootedCooldown = 5f;
    public float maxLightFooted = 25f;
    public double lightFootedLeft = 10f;
    public float fallDamageMult = 1;
}
[System.Serializable]
public class LockInData
{
    public float secondChance = 10;
    public bool secondWind = false;
    public float LockInCooldown = 10;
}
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
    public ShadowStepData shadowStepData;
    public LightFootedData lightFootedData;
    public LockInData lockInData;
    public long Money = 0;
    public long SkillPoints = 999;
    public int MaxHealth = 100;
    public int Health = 100;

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

    public int[] skillLevels = new int[28];
    public bool[] requiredSkills = new bool[] { true, true, true, true }; // dash, doublejump, arachnid, shadowStep

    public void ApplyUpgrade(short id, float value)
    {
        switch (id)
        {
            case 1:
                playerMoveData.speed = (short)value;
                Debug.Log("speed is now : " + playerMoveData.speed);
                break;
            case 2:
                dashData.dashDuration = value;
                Debug.Log("Dash duration is now : " + dashData.dashDuration);
                break;
            case 3:
                dashData.dashSpeed = (short)value;
                break;
            case 4:
                dashData.dashCooldown = value;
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
                lightFootedData.maxLightFooted = value;
                lightFootedData.lightFootedCooldown = value + 5;
                break;
            case 16:
                shadowStepData.SSduration = value;
                Debug.Log("Shadow step duration : " + shadowStepData.SSduration);
                break;
            case 17:
                shadowStepData.SScd = value;
                Debug.Log("Shadow step cooldown : " + shadowStepData.SScd);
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
                lockInData.secondChance = value;
                break;
            case 27:
                lockInData.secondWind = true;
                break;
            default:
                Debug.LogWarning($"Unhandled skill ID: {id}");
                break;
        }
    }
}