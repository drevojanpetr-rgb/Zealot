using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using static Inventory;
[System.Serializable] 
public class DefensivePotion
{
    public float duration = 50f;
}
[System.Serializable] //tady
public class MonsterData
{
    public float duration = 20f;
    public float jumpBoost = 2f;
    public float speedBoost = 2f;

}
[System.Serializable] //tady 
public class HealthPot
{
    public float healAmmount = 50f;
}

[System.Serializable]
public class WhiteMonsterData
{
    public float duration = 40f;
    public float jumpBoost = 5f;
    public float speedBoost = 5f;
}

public class PlayerUseItems : MonoBehaviour
{
    public MonsterData monsterData;
    public DefensivePotion defensivePotion;
    public HealthPot healthPot;
    public WhiteMonsterData whiteMonster;
    private PlayerData playerData => PlayerData.Instance;
    public GameObject CloudPrefab;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            UseItem();
        }
    }

    public bool UseItem()
    {
        Inventory inv = Inventory.Instance;
        if (inv == null) return false;
        int slot = inv.SelectedHotbar;
        int itemID = inv.GetItemId(true, slot);

        switch (itemID)
        {
            case 1:
                AudioManager.Instance?.SFXmusic("Drink");
                StartCoroutine(DefensivePotion());
                break;
            case 2:
                Shield();
                break;
            case 3:
                AudioManager.Instance?.SFXmusic("Drink");
                StartCoroutine(Monster());
                break;
            case 4:  Cloud();
                break;
            case 5:
                StartCoroutine(GrappleDash());
                break;
            case 6:  //checkpoint
                break;
            case 7:
                AudioManager.Instance?.SFXmusic("Heal");
                StartCoroutine(HealthPot());
                break;
            case 8: //jumpPad
                break;
            case 9: StartCoroutine(WhiteMonster());

                AudioManager.Instance?.SFXmusic("Drink");

                break;
            case 10: //prismatic monster
                AudioManager.Instance?.SFXmusic("Drink");
                break;
            default:
                return false;
        }
        inv.Remove(true, slot, 1);
        return true;
    }
    IEnumerator DefensivePotion()
    {
        playerData.defensivePotion = true;
        yield return new WaitForSeconds(defensivePotion.duration);
        playerData.defensivePotion = false;

    }
    public void Shield()
    {
        playerData.shield = true;
        AudioManager.Instance?.SFXmusic("ShieldActivate");
    }
    IEnumerator Monster()
    {
        float i = 0;
        while(i < monsterData.speedBoost || i<monsterData.jumpBoost)
        {
            if (i < monsterData.speedBoost) playerData.speedBoost += 1;
            if (i < monsterData.jumpBoost) playerData.jumpPower += 1;
            yield return new WaitForSeconds(0.2f);
            i++;
        }
        yield return new WaitForSeconds(monsterData.duration);
        playerData.speedBoost -= monsterData.speedBoost;
        playerData.jumpPower -= monsterData.jumpBoost;
    }
    public void Cloud()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;
        Instantiate(CloudPrefab, mousePos, Quaternion.identity);
    }
    IEnumerator GrappleDash()
    {
        PlayerStats.Instance.currentState = PlayerStats.States.isGrapling;

        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        float zDepth = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);
        Vector3 target = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, zDepth));

        Vector2 dir = ((Vector2)target - (Vector2)transform.position).normalized;

        float timer = 0f;
        float duration = 0.25f;

        while (timer < duration)
        {
            rb.linearVelocity = dir * 20f;
            timer += Time.deltaTime;
            yield return null;
        }

        PlayerStats.Instance.currentState = PlayerStats.States.isFree;
    }
    IEnumerator HealthPot()
    {
        for(int i=0;i<healthPot.healAmmount;i+=5)
        {
            if (playerData.health + 5 <= playerData.maxHealth) playerData.health += 5;
            else playerData.health = playerData.maxHealth;
            yield return new WaitForSeconds(0.1f);
        }
    }
 
    IEnumerator WhiteMonster()
    {
        float i = 0;
        while (i < whiteMonster.speedBoost || i < whiteMonster.jumpBoost)
        {
            if (i < whiteMonster.speedBoost) playerData.speedBoost += 1;
            if (i < whiteMonster.jumpBoost) playerData.jumpPower += 1;
            yield return new WaitForSeconds(0.2f);
            i++;
        }
        yield return new WaitForSeconds(whiteMonster.duration);
        playerData.speedBoost -= whiteMonster.speedBoost;
        playerData.jumpPower -= whiteMonster.jumpBoost;
    }
  
}
