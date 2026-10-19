using System;
using UnityEngine;





public class SkillsManager : MonoBehaviour
{
    
    PlayerStats playerStats;
    public void Upgrade(Skills data)
    {
        short skillID = data.SkillData.id;
        int currentLevel = playerStats.skillLevels[skillID];
        if (playerStats.skillLevels[data.SkillData.requiredSkillID] == 0) // doesnt have required skill -c
        {
        
        }
        else if (currentLevel >= data.SkillData.level) // already maxxed -c
        {

        }
        else if (playerStats.SkillPoints < data.SkillData.prices[currentLevel+1]) // no skill points -c
        {

        }
        else
        {
            playerStats.SkillPoints -= data.SkillData.prices[currentLevel + 1];
            playerStats.ApplyUpgrade(data.SkillData.id,data.SkillData.ammount[currentLevel+1], data.SkillData.value[currentLevel + 1]);
            playerStats.skillLevels[skillID] += 1;
        }
       



    }
}
