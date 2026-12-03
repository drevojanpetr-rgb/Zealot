using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
public class  DefensivePotion
{
    public float duration = 50f;
}
public class MonsterData
{
    public float duration = 20f;
    public float jumpBoost = 2f;
    public float speedBoost = 2f;

}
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
        
    }

    public bool UseItem(int itemID)
    {
        
        switch (itemID)
        {
            case 0:  //prismatic monster
                break;
            case 1:  DefensivePotion();
                break;
            case 2: Shield();
                break;
            case 3: Monster();
                break;
            case 4:  //cloud
                break;
            case 5:  //grapler
                break;
            case 6:  //checkpoint
                break;
            case 7:  HealthPot();
                break;
            case 8: //jumpPad
                break;
            case 9: //whiteMonster
                break;
            default:
                return false;
                
        }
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
