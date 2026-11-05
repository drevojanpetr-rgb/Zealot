using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum ShopItem
{
    Jetpack,
    Checkpoint,
    Graphook,
    Adrenalin,
    Recharge,
    Jumppad,
    Rope,
    Cloud,
    Regen,
    Healthboost,
    Shield,
    Glider
}

[RequireComponent(typeof(Button))]
public class ShopButton : MonoBehaviour
{
    public ShopItem item;
    public long price = 100;
    public TMP_Text tmpText;
    public Text legacyText;

    private Button button;
    private int lastCount = -1;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Buy);
    }

    private void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(Buy);
    }

    private void OnEnable()
    {
        Refresh(true);
    }

    private void Update()
    {
        Refresh(false);
    }

    private void Buy()
    {
        PlayerData p = PlayerData.Instance;
        if (p == null || p.Money < price) return;

        p.Money -= price;
        SetCount(p, GetCount(p) + 1);
        Refresh(true);
    }

    private void Refresh(bool force)
    {
        if (button == null) button = GetComponent<Button>();

        PlayerData p = PlayerData.Instance;
        if (p == null)
        {
            button.interactable = false;
            return;
        }

        button.interactable = p.Money >= price;

        int count = GetCount(p);
        if (force || count != lastCount)
        {
            lastCount = count;
            string label = count + "x";
            if (tmpText != null) tmpText.text = label;
            if (legacyText != null) legacyText.text = label;
        }
    }

    private int GetCount(PlayerData p)
    {
        switch (item)
        {
            case ShopItem.Jetpack: return p.jetpack;
            case ShopItem.Checkpoint: return p.checkpoint;
            case ShopItem.Graphook: return p.graphook;
            case ShopItem.Adrenalin: return p.adrenalin;
            case ShopItem.Recharge: return p.recharge;
            case ShopItem.Jumppad: return p.jumppad;
            case ShopItem.Rope: return p.rope;
            case ShopItem.Cloud: return p.cloud;
            case ShopItem.Regen: return p.regen;
            case ShopItem.Healthboost: return p.healthboost;
            case ShopItem.Shield: return p.shield;
            case ShopItem.Glider: return p.glider;
            default: return 0;
        }
    }

    private void SetCount(PlayerData p, int value)
    {
        switch (item)
        {
            case ShopItem.Jetpack: p.jetpack = value; break;
            case ShopItem.Checkpoint: p.checkpoint = value; break;
            case ShopItem.Graphook: p.graphook = value; break;
            case ShopItem.Adrenalin: p.adrenalin = value; break;
            case ShopItem.Recharge: p.recharge = value; break;
            case ShopItem.Jumppad: p.jumppad = value; break;
            case ShopItem.Rope: p.rope = value; break;
            case ShopItem.Cloud: p.cloud = value; break;
            case ShopItem.Regen: p.regen = value; break;
            case ShopItem.Healthboost: p.healthboost = value; break;
            case ShopItem.Shield: p.shield = value; break;
            case ShopItem.Glider: p.glider = value; break;
        }
    }
}