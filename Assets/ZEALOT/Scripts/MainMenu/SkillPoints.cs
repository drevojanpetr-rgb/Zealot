using UnityEngine;
using TMPro; // Required for TextMeshPro

public class SkillPointsDisplay : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;
    [SerializeField] private TextMeshProUGUI skillPointsText;

    // Call this function whenever your skill points change
    public void Update()
    {
        skillPointsText.text = "Skill Points : " + playerData.skillPoints.ToString();
    }
}