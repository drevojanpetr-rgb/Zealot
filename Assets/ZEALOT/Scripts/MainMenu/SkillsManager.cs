using System;
using UnityEngine;

public class SkillsManager : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;

    public void Upgrade(Skills data)
    {
        Debug.Log("SkillManager.Upgrade");

        short skillID = data.SkillData.id;
        int reqID = data.SkillData.requirementID;
        int reqUpgradeID = data.SkillData.requiredSkillID;
        int currentLevel = playerData.skillLevels[skillID];
        // 1. Check required skill bool (Dash, double jump, etc)
        if (reqID != -1)
        {
            // SAFETY CHECK: Make sure the ID isn't larger than the array!
            if (reqID >= playerData.requiredSkills.Length)
            {
                Debug.LogError($"CRITICAL ERROR: requirementID is {reqID}, but array size is only {playerData.requiredSkills.Length}!");
                return; 
            }

            if (playerData.requiredSkills[reqID] == false)
            {
                Debug.Log("Does not have required skill (requirementID check failed)");
                return;
            }
        }
        // 2. Check required upgrade dependency
        if (reqUpgradeID != -1)
        {
            if (playerData.skillLevels[reqUpgradeID] == 0)
            {
                Debug.Log("Don't own required upgrade");
                return;
            }
        }
        // 3. Check if maxed
        if (currentLevel >= data.SkillData.prices.Length - 1)
        {
            Debug.Log("Skill already maxed");
            return;
        }
        // 4. Check Skill Points
        if (playerData.SkillPoints < data.SkillData.prices[currentLevel + 1])
        {
            Debug.Log("No skill points");
            return;
        }
        // 5. If it made it past all the "returns" above, it is safe to upgrade!
        playerData.SkillPoints -= data.SkillData.prices[currentLevel + 1];
        playerData.ApplyUpgrade(skillID, data.SkillData.value[currentLevel + 1]);
        playerData.skillLevels[skillID] += 1;

        Debug.Log($"Successfully upgraded skill {skillID} to level {playerData.skillLevels[skillID]}");
    }
}