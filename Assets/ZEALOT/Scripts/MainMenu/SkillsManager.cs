using UnityEngine;

public class SkillsManager : MonoBehaviour
{
    public static SkillsManager Instance { get; private set; }
    private PlayerData playerData => PlayerData.Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public bool CanUpgrade(Skills skill, out string failReason)
    {
        failReason = string.Empty;
        SkillInfo data = skill.SkillData;
        int currentLevel = playerData.skillLevels[data.id];

        if (currentLevel >= data.MaxLevel)
        {
            failReason = "MAXED";
            return false;
        }

        if (data.requirementID != -1)
        {
            if (data.requirementID < 0 || data.requirementID >= playerData.requiredSkills.Length)
            {
                Debug.LogError($"Invalid requirementID: {data.requirementID}");
                failReason = "ERROR";
                return false;
            }

            if (!playerData.requiredSkills[data.requirementID])
            {
                failReason = "LOCKED";
                return false;
            }
        }

        if (data.requiredSkillID != -1)
        {
            if (data.requiredSkillID < 0 || data.requiredSkillID >= playerData.skillLevels.Length)
            {
                Debug.LogError($"Invalid requiredSkillID: {data.requiredSkillID}");
                failReason = "ERROR";
                return false;
            }

            if (playerData.skillLevels[data.requiredSkillID] == 0)
            {
                failReason = "LOCKED";
                return false;
            }
        }

        if (playerData.skillPoints < data.prices[currentLevel])
        {
            failReason = "NO_POINTS";
            return false;
        }

        return true;
    }

    public bool Upgrade(Skills skill)
    {
        if (!CanUpgrade(skill, out _)) return false;

        SkillInfo data = skill.SkillData;
        int currentLevel = playerData.skillLevels[data.id];

        playerData.skillPoints -= data.prices[currentLevel];
        playerData.skillLevels[data.id] = currentLevel + 1;

        if (currentLevel < data.values.Length)
        {
            playerData.ApplyUpgrade(data.id, data.values[currentLevel]);
        }
        else
        {
            Debug.LogWarning($"Values array too short on {data.name} (ID {data.id}).");
        }
        AudioManager.Instance?.SFXmusic("SkillUpgrade");
        return true;
        
    }
}