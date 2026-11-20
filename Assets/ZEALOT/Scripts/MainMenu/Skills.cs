using UnityEngine;

[System.Serializable]
public class SkillInfo
{
    public short id;
    public string name;
    [TextArea] public string desc;

    [Tooltip("-1 = nevyžaduje žádný speciální skill (dash, double jump...)")]
    public short requirementID = -1;

    [Tooltip("-1 = nevyžaduje žádný předchozí upgrade")]
    public short requiredSkillID = -1;

    [Tooltip("Ceny za jednotlivé upgrady (počet prvků = Max Level)")]
    public int[] prices = new int[] { 10, 20, 30, 40, 50 };

    [Tooltip("Hodnoty skillu: Element 0 = základní hodnota (Lvl 0), Element 1 = Lvl 1 atd. (musí mít o 1 prvek více než Prices)")]
    public float[] values = new float[] { 0f, 1f, 2f, 3f, 4f, 5f };

    public int MaxLevel => prices != null ? prices.Length : 0;
}

public class Skills : MonoBehaviour
{
    public SkillInfo SkillData;
    public GameObject overlayTemplate;
    public Transform canvasParent;

    private static GameObject currentOverlay;
    private PlayerData playerData => PlayerData.Instance;

    public void SpawnOverlay(Transform buttonTransform)
    {
        if (currentOverlay != null)
        {
            Destroy(currentOverlay);
        }

        currentOverlay = Instantiate(overlayTemplate, canvasParent);
        currentOverlay.SetActive(true);

        RefreshOverlayUI();
    }

    public void DeleteOverlay()
    {
        if (currentOverlay != null)
        {
            Destroy(currentOverlay);
        }
    }

    public void BuySkill()
    {
        if (SkillsManager.Instance == null)
        {
            Debug.LogError("Chybí SkillsManager ve scéně!");
            return;
        }

        if (SkillsManager.Instance.Upgrade(this))
        {
            RefreshOverlayUI();
        }
    }

    private void RefreshOverlayUI()
    {
        if (currentOverlay == null || playerData == null) return;

        BuyButtonCreate ui = currentOverlay.GetComponentInChildren<BuyButtonCreate>();
        if (ui == null)
        {
            Debug.LogError("Na overlayTemplate chybí komponenta BuyButtonCreate!");
            return;
        }

        if (SkillData.id < 0 || SkillData.id >= playerData.skillLevels.Length)
        {
            Debug.LogError($"Neplatné Skill ID: {SkillData.id}");
            return;
        }

        int currentLevel = playerData.skillLevels[SkillData.id];
        bool isMaxed = currentLevel >= SkillData.MaxLevel;

        // Základní info
        ui.SkillName.text = SkillData.name;
        ui.SkillDesc.text = SkillData.desc;
        ui.SkillLevel.text = $"Lvl <b>{currentLevel}</b> / {SkillData.MaxLevel}";

        if (ui.skillPoints != null)
        {
            ui.skillPoints.text = $"Skill Points : <b>{playerData.SkillPoints}</b>";
        }

        // Výpis hodnot (aktuální → další)
        float currentVal = (currentLevel > 0 && currentLevel <= SkillData.values.Length)
                    ? SkillData.values[currentLevel - 1]
                    : 0f;

        if (!isMaxed && currentLevel < SkillData.values.Length)
        {
            float nextVal = SkillData.values[currentLevel];
            ui.SkillUpgradeData.text = $"{currentVal:0.##}  →  <color=#007A33><b>{nextVal:0.##}</b></color>";
        }
        else
        {
            ui.SkillUpgradeData.text = $"<color=#007A33><b>{currentVal:0.##}</b></color>";
        }

        // Tlačítko nákupu
        string failReason = string.Empty;
        bool canBuy = SkillsManager.Instance != null && SkillsManager.Instance.CanUpgrade(this, out failReason);

        if (isMaxed)
        {
            ui.buyText.text = "<b>MAXED</b>";
        }
        else if (!canBuy && failReason == "LOCKED")
        {
            ui.buyText.text = "<color=#AA0000><b>LOCKED</b></color>";
        }
        else if (!canBuy && failReason == "NO_POINTS")
        {
            ui.buyText.text = $"<color=#AA0000><b>{SkillData.prices[currentLevel]} SP</b></color>";
        }
        else
        {
            ui.buyText.text = $"<b>{SkillData.prices[currentLevel]} SP</b>";
        }

        ui.buyButton.interactable = canBuy;
        ui.buyButton.onClick.RemoveAllListeners();
        ui.buyButton.onClick.AddListener(BuySkill);
    }
}