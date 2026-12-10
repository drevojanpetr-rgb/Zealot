using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class Keybinds
{
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode rightKey = KeyCode.D;
    public KeyCode leftKey = KeyCode.A;
    public KeyCode downKey = KeyCode.S;
    public KeyCode interactKey = KeyCode.R;

    public KeyCode dashKey = KeyCode.LeftShift;
    public KeyCode attackKey = KeyCode.Mouse0;
    public KeyCode shadowStepKey = KeyCode.LeftControl;
    public KeyCode lockInKey = KeyCode.F;
    public KeyCode saveButton = KeyCode.O;
    public KeyCode loadButton = KeyCode.L;
    public KeyCode escape = KeyCode.Escape;
    public KeyCode zoomKey = KeyCode.C;
    public KeyCode inventoryKey = KeyCode.E;
    public KeyCode dropKey = KeyCode.Q;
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
    public bool doubleJumpGroundReset = false;
    public short doubleJumpCount = 1;
    public float doubleJumpHeight = 5f;
}

[System.Serializable]
public class ArachnidData
{
    public float ArachnidStrength = 1f;
    public float ArachnidDuration = 3f;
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
    public float maxLightFooted = 25f;
    public double lightFootedLeft = 25f;
    public float fallDamageMult = 1;
}

[System.Serializable]
public class ZoomData
{
    public bool moveWhileZoom = false;
    public int zoomLevel = 0;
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

        if (skillLevels == null || skillLevels.Length < 30)
        {
            System.Array.Resize(ref skillLevels, 30);
        }
    }

    public Keybinds keybinds;
    public DashData dashData;
    public DoubleJumpData doubleJumpData;
    public ArachnidData arachnidData;
    public ShadowStepData shadowStepData;
    public LightFootedData lightFootedData;
    public LockInData lockInData;
    public ZoomData zoomData = new ZoomData();

    //----------------------------|PLAYER |----------------------------
    public Vector2 savePoint = new Vector2(-12, 9);
    public long money = 0;
    public long maxMoney = 1000;
    public float moneyMultiplier = 1;
    public short flatMoneyAdd = 0;
    public long skillPoints = 999;
    public short itemCount = 0;
    public short maxItems = 10;
    public short maxUniqueItems = 2;

    public int maxHealth = 100;
    public int health = 100;
    public bool shield = false;
    public bool defensivePotion = false;

    // Base stats & multipliers (weight 100 = normal, higher weight = slower & smaller jump)
    public float speed = 5f;
    public float speedBoost = 1f;        // 1 = normal, 1.2 = +20%
    public float jumpPower = 10f;
    public float jumpPowerBoost = 1f;    // 1 = normal, 1.2 = +20%
    public float weight = 100f;

    public float FinalSpeed => speed * speedBoost / Mathf.Max(0.1f, weight / 100f);
    public float FinalJumpPower => jumpPower * jumpPowerBoost / Mathf.Max(0.1f, weight / 100f);
    public float FinalDoubleJumpPower => (doubleJumpData != null ? doubleJumpData.doubleJumpHeight : jumpPower) * jumpPowerBoost / Mathf.Max(0.1f, weight / 100f);

    public int[] items = new int[10]; //id 0 is secret //id from 1 : defencePot,shield,monster,cloud ; grapler,checkpoint,healthPot,jumpPad ; WhiteMonster  
    public int[] skillLevels = new int[30]; //id from 1 same as in skill tree
    public bool[] requiredSkills = new bool[] { true, true, true, true }; // dash, doublejump, arachnid, shadowStep

    public void ApplyUpgrade(short id, float value)
    {
        switch (id)
        {
            case 1:
                speed = value;
                Debug.Log("speed is now : " + speed);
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
                dashData.dashGroundReset = true;
                break;
            case 6:
                dashData.dashCount = (short)value;
                break;
            case 7:
                dashData.justData = true;
                break;
            case 8:
                weight = value;
                break;
            case 9:
                doubleJumpData.doubleJumpHeight = value;
                break;
            case 10:
                doubleJumpData.doubleJumpCooldown = value;
                break;
            case 11:
                doubleJumpData.doubleJumpGroundReset = true;
                break;
            case 12:
                doubleJumpData.doubleJumpCount = (short)value;
                break;
            case 13:
                arachnidData.ArachnidStrength = value;
                break;
            case 14:
                arachnidData.ArachnidDuration = value;
                break;
            case 15:
                lightFootedData.maxLightFooted = value;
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
                flatMoneyAdd = (short)value;
                break;
            case 19:
                moneyMultiplier = (short)value;
                break;
            case 20:
                maxItems = (short)value;
                break;
            case 21:
                maxUniqueItems = (short)value;
                break;
            case 22:
                zoomData.moveWhileZoom = value > 0f;
                break;
            case 23:
                zoomData.zoomLevel = (int)value;
                break;
            case 24:
                break;
            case 25:
                maxHealth = (int)value;
                health += (int)value;
                break;
            case 26:
                lockInData.secondChance = value;
                break;
            case 27:
                lockInData.secondWind = true;
                break;
            case 28:
                break;
            case 29:
                break;
            default:
                Debug.LogWarning($"Unhandled skill ID: {id}");
                break;
        }
    }
    public bool Damage(float damage)
    {
        if (shield)
        {
            shield = false;
            AudioManager.Instance?.SFXmusic("ShieldBlock");
            return true;
        }
        else
        {
            if (defensivePotion)
            {
                damage = damage / 2;
            }
            if (health - damage > 0)
            {
                health -= (int)damage;
                AudioManager.Instance?.SFXmusic("ElectricDamage", 0.18f);
                Debug.Log("Player got damaged current health is :" + health);
                return true;
            }
            else
            {
                Debug.Log("Player Died");
                AudioManager.Instance?.SFXmusic("Death");
                health = maxHealth;
                return false;
            }
        }
    }
}