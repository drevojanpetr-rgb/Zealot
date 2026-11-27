using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class SkillInfo
{
    public short id;
    public string name;
    [TextArea] public string desc;

    public short requirementID = -1;
    public short requiredSkillID = -1;

    // Prices and values should have the same length (1-to-1 per level)
    public int[] prices = new int[] { 10, 20, 30, 40, 50 };
    public float[] values = new float[] { 1f, 2f, 3f, 4f, 5f };

    public int MaxLevel => prices != null ? prices.Length : 0;
}

public class Skills : MonoBehaviour
{
    public SkillInfo SkillData;
    public GameObject overlayTemplate;
    public Transform canvasParent;

    private static GameObject currentOverlay;
    private PlayerData playerData => PlayerData.Instance;
    private Image skillImage;
    private Sprite originalIcon;
    [SerializeField] public Sprite lockedIcon;
    void Awake()
    {
        skillImage = GetComponent<Image>();
        originalIcon = skillImage.sprite; 

    }
    void Update()
    {
        if (SkillsManager.Instance == null || playerData == null) return;

        string failReason;
        bool canBuy = SkillsManager.Instance.CanUpgrade(this, out failReason);
        bool isLocked = !canBuy && failReason == "LOCKED";

        skillImage.sprite = isLocked ? lockedIcon : originalIcon;
    }

    public void SpawnOverlay(Transform buttonTransform)
    {


        if (currentOverlay != null) Destroy(currentOverlay);

        currentOverlay = Instantiate(overlayTemplate, canvasParent);
        currentOverlay.SetActive(true);
        RefreshOverlayUI();

    }

    public void DeleteOverlay()
    {
        if (currentOverlay != null) Destroy(currentOverlay);
    }

    public void BuySkill()
    {
        if (SkillsManager.Instance == null)
        {
            Debug.LogError("SkillsManager missing from scene.");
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
        if (ui == null || SkillData.id < 0 || SkillData.id >= playerData.skillLevels.Length) return;

        int currentLevel = playerData.skillLevels[SkillData.id];
        bool isMaxed = currentLevel >= SkillData.MaxLevel;

        ui.SkillName.text = SkillData.name;
        ui.SkillDesc.text = SkillData.desc;
        ui.SkillLevel.text = $"Lvl <b>{currentLevel}</b> / {SkillData.MaxLevel}";

        if (ui.skillPoints != null)
        {
            ui.skillPoints.text = $"Skill Points : <b>{playerData.skillPoints}</b>";
        }

        // Level 0 = 0, Level 1 = values[0], etc.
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

        string failReason = string.Empty;
        bool canBuy = SkillsManager.Instance != null && SkillsManager.Instance.CanUpgrade(this, out failReason);

        if (isMaxed)
            ui.buyText.text = "<b>MAXED</b>";
        else if (!canBuy && failReason == "LOCKED")
            ui.buyText.text = "<color=#AA0000><b>LOCKED</b></color>";
        else if (!canBuy && failReason == "NO_POINTS")
            ui.buyText.text = $"<color=#AA0000><b>{SkillData.prices[currentLevel]} SP</b></color>";
        else
            ui.buyText.text = $"<b>{SkillData.prices[currentLevel]} SP</b>";

        ui.buyButton.interactable = canBuy;
        ui.buyButton.onClick.RemoveAllListeners();
        ui.buyButton.onClick.AddListener(BuySkill);
    }
}