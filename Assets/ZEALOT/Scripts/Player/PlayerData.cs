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
    public bool dashGroundReset = true;
}

[System.Serializable]
public class DoubleJumpData
{
    public bool hasDoubleJump = false;
    public float lastDoubleJumpTime = 0f;
    public float doubleJumpCooldown = 2f;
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

    public long Money = 0;
    public long SkillPoints = 999;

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

    // Opraveno: všechny skilly začínají na 0 (měl jsi tam 67 na indexu 0)
    public int[] skillLevels = new int[28];
    public bool[] requiredSkills = new bool[] { true, true, true, true }; // dash, doublejump, arachnid, shadowStep

    public void ApplyUpgrade(short id, float value)
    {
        switch (id)
        {
            case 0:
                playerMoveData.speed = (short)value;
                break;
            case 1:
                dashData.dashDuration = value;
                break;
            case 2:
                dashData.dashSpeed = (short)value;
                break;
            case 3:
                // Poznámka: měl jsi tu podruhé dashDuration, možná jsi chtěl dashCooldown?
                dashData.dashCooldown = value;
                break;
            default:
                Debug.LogWarning($"ApplyUpgrade nemá definovaný case pro skill ID: {id}");
                break;
        }
    }
}   