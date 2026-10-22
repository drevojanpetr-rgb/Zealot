using System;
using UnityEngine;





public class SkillsManager : MonoBehaviour
{
    
    public PlayerStats playerStats;

    void Start()
    {
        playerStats = FindObjectOfType<PlayerStats>();
    }

    public void Upgrade(Skills data)
    {
        Debug.Log("SkillManager.Upgrade");
        short skillID = data.SkillData.id;
        int currentLevel = playerStats.skillLevels[skillID];
        if (playerStats.skillLevels[data.SkillData.requiredSkillID] == 0) // doesnt have required skill -c
        {
            Debug.Log("dont own required skill");
        }
        else if (currentLevel >= playerStats.skillLevels[data.SkillData.id]) // already maxxed -c
        {
            Debug.Log("skill already maxxed");
        }
        else if (playerStats.SkillPoints < data.SkillData.prices[currentLevel+1]) // no skill points -c
        {
            Debug.Log("No skill points");
        }
        else
        {
            playerStats.SkillPoints -= data.SkillData.prices[currentLevel + 1];
            playerStats.ApplyUpgrade(data.SkillData.id, data.SkillData.value[currentLevel + 1]);
            playerStats.skillLevels[skillID] += 1;
        }
       



    }
}
