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

        // 1. Kontrola max levelu
        if (currentLevel >= data.MaxLevel)
        {
            failReason = "MAXED";
            return false;
        }

        // 2. Kontrola požadované schopnosti (Dash, Double Jump...)
        if (data.requirementID != -1)
        {
            if (data.requirementID < 0 || data.requirementID >= playerData.requiredSkills.Length)
            {
                Debug.LogError($"CRITICAL ERROR: requirementID je {data.requirementID}, ale pole má velikost jen {playerData.requiredSkills.Length}!");
                failReason = "ERROR";
                return false;
            }

            if (!playerData.requiredSkills[data.requirementID])
            {
                failReason = "LOCKED";
                return false;
            }
        }

        // 3. Kontrola požadovaného předchozího upgradu
        if (data.requiredSkillID != -1)
        {
            if (data.requiredSkillID < 0 || data.requiredSkillID >= playerData.skillLevels.Length)
            {
                Debug.LogError($"CRITICAL ERROR: requiredSkillID je {data.requiredSkillID}, mimo rozsah pole!");
                failReason = "ERROR";
                return false;
            }

            if (playerData.skillLevels[data.requiredSkillID] == 0)
            {
                failReason = "LOCKED";
                return false;
            }
        }

        // 4. Kontrola Skill Pointů (cena pro další level je na indexu currentLevel)
        if (playerData.SkillPoints < data.prices[currentLevel])
        {
            failReason = "NO_POINTS";
            return false;
        }

        return true;
    }

    public bool Upgrade(Skills skill)
    {
        if (!CanUpgrade(skill, out string failReason))
        {
            Debug.Log($"Nelze upgradovat {skill.SkillData.name}: {failReason}");
            return false;
        }

        SkillInfo data = skill.SkillData;
        int currentLevel = playerData.skillLevels[data.id];

        // Odečtení ceny a aplikace nové hodnoty
        playerData.SkillPoints -= data.prices[currentLevel];

        int nextLevel = currentLevel + 1;
        playerData.skillLevels[data.id] = nextLevel;

        if (nextLevel < data.values.Length)
        {
            playerData.ApplyUpgrade(data.id, data.values[nextLevel]);
        }

        Debug.Log($"Úspěšně upgradován skill {data.name} (ID {data.id}) na level {nextLevel}");
        return true;
    }
}