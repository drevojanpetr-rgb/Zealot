using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using static Inventory;
[System.Serializable] //bez tohohle je pole v Inspectoru null (efekty)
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


public class PlayerUseItems : MonoBehaviour
{
    public MonsterData monsterData;
    public DefensivePotion defensivePotion;
    public HealthPot healthPot;
    private PlayerData playerData => PlayerData.Instance;
    void Start()
    {
        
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
            case 4:  //cloud
                break;
            case 5:  //grapler
                break;
            case 6:  //checkpoint
                break;
            case 7:
                StartCoroutine(HealthPot());
                break;
            case 8: //jumpPad
                break;
            case 9: //whiteMonster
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
    IEnumerator HealthPot()
    {
        for(int i=0;i<healthPot.healAmmount;i+=5)
        {
            if (playerData.health + 5 <= playerData.maxHealth) playerData.health += 5;
            else playerData.health = playerData.maxHealth;
            yield return new WaitForSeconds(0.1f);
        }
    }
  
}
