using System;
using UnityEngine;

public class SkillsManager : MonoBehaviour
{
    private PlayerStats playerStats;
    private PlayerData playerData => PlayerData.Instance;
    void Awake()
    {
        if (playerStats == null)
        {
            playerStats = FindObjectOfType<PlayerStats>();
        }
    }
   
    public void Upgrade(Skills data)
    {
        Debug.Log("SkillManager.Upgrade");

        // Safety check to prevent NullReferenceException
        if (playerStats == null)
        {
            playerStats = FindObjectOfType<PlayerStats>();
            if (playerStats == null)
            {
                Debug.LogError("PlayerStats reference is missing in SkillsManager!");
                return;
            }
        }

        short skillID = data.SkillData.id;
        int currentLevel = playerData.skillLevels[skillID];

        // 1. Check requirement ID first (make sure it's valid before checking the array)
        if (data.SkillData.requirementID != -1 && playerData.requiredSkills[data.SkillData.requirementID] == false)
        {
            Debug.Log("Does not have required skill (requirementID check failed)");
        }
        // 2. Check required skill level
        else if (data.SkillData.requiredSkillID != -1 && playerData.skillLevels[data.SkillData.requiredSkillID] == 0)
        {
            Debug.Log("Don't own required upgrade");
        }
        // 3. Check if maxxed out (Assuming max level is defined in your SkillData, e.g., maxLevel. 
        // If you don't have maxLevel yet, compare against data.SkillData.prices.Length - 1)
        else if (currentLevel >= data.SkillData.prices.Length - 1)
        {
            Debug.Log("Skill already maxed");
        }
        // 4. Check if player has enough skill points
        else if (playerData.SkillPoints < data.SkillData.prices[currentLevel + 1])
        {
            Debug.Log("No skill points");
        }
        // 5. Apply the upgrade
        else
        {
            playerData.SkillPoints -= data.SkillData.prices[currentLevel + 1];
            playerData.ApplyUpgrade(data.SkillData.id, data.SkillData.value[currentLevel + 1]);
            playerData.skillLevels[skillID] += 1;
            Debug.Log($"Successfully upgraded skill {skillID} to level {playerData.skillLevels[skillID]}");
        }
    }
}