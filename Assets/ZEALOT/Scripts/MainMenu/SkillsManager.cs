using System;
using System.Runtime.CompilerServices;
using UnityEngine;





public class SkillsManager : MonoBehaviour
{
    




    PlayerStats playerStats;
    public void Upgrade(Skills data)
    {
        short skillID = data.SkillData.id;
        short price = data.SkillData.prices[playerStats.skillLevels[skillID]+1]; // +1 cuz we want price for next level not current
        short currentLevel = playerStats.skillLevels[skillID];
        if (playerStats.skillLevels[data.SkillData.requiredSkillID] == 0) //dont have required skill
        {

        }
        else if (data.SkillData.prices.Length <= currentLevel) // max level already
        {
            
        }
        else if (price > playerStats.Money) //not enough money
        {
            
        }
        else if (price <= playerStats.Money) // bought
        {
            playerStats.Money -= price;
            playerStats.ApplySkillUpgrade(skillID, data.SkillData.ammount[currentLevel+1],
            data.SkillData.flatValue[currentLevel+1]);
            playerStats.skillLevels[skillID]++;
        }
    }
    public void FixOnStart(Skills data)
    {
        short skillID = data.SkillData.id;
        short currentLevel = playerStats.skillLevels[skillID];
        playerStats.ApplySkillUpgrade(skillID, data.SkillData.ammount[currentLevel],
        data.SkillData.flatValue[currentLevel]);


    }

}
