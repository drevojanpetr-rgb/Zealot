using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class ItemIcons
{
    static readonly Dictionary<int, Sprite> icons = new Dictionary<int, Sprite>();

    public static void Set(int id, Sprite sprite)
    {
        if (sprite != null) icons[id] = sprite;
    }

    public static Sprite Get(int id)
    {
        Sprite s;
        icons.TryGetValue(id, out s);
        return s;
    }
}

[System.Serializable]
public class ItemInfo
{
    public short id;
    public string name;
    [TextArea] public string desc;
    public int price = 10;
    public TextMeshProUGUI NameText;
    public TextMeshProUGUI DescText;
    public TextMeshProUGUI ButtonText;
    public Button BuyButton;
    public TextMeshProUGUI MoneyText;
}

public class Items : MonoBehaviour
{
    public ItemInfo itemData;
    [SerializeField] public ItemManager manager;

    private Color originalButtonColor;
    private string originalButtonText;
    private Coroutine feedbackRoutine;
    private PlayerData playerData => PlayerData.Instance;

    private int Owned => Inventory.Instance != null ? Inventory.Instance.CountOf(itemData.id) : 0;

    private void RegisterIcon()
    {
        Transform parent = transform.parent;
        if (parent == null) return;

        Transform iconTransform = parent.Find("Image");
        if (iconTransform == null) return;

        Image iconImage = iconTransform.GetComponent<Image>();
        if (iconImage != null) ItemIcons.Set(itemData.id, iconImage.sprite);
    }

    private void Start()
    {
        RegisterIcon();

        if (itemData.BuyButton != null && itemData.BuyButton.image != null)
            originalButtonColor = itemData.BuyButton.image.color;

        if (itemData.NameText != null)
            itemData.NameText.text = itemData.name;

        if (itemData.DescText != null)
            itemData.DescText.text = itemData.desc;

        if (itemData.ButtonText != null)
        {
            itemData.ButtonText.text = "$" + itemData.price;
            originalButtonText = itemData.ButtonText.text;
        }

        if (itemData.MoneyText != null && playerData != null)
            itemData.MoneyText.text = playerData.money + " $";

        if (itemData.ButtonText != null)
            itemData.ButtonText.text = "Owned : " + Owned + "  /  Price : " + itemData.price;
    }

    public void BuyItem()
    {
        if (manager.ValidateItemPurchase(this))
        {
            AudioManager.Instance?.SFXmusic("SuccessBought");

            if (itemData.MoneyText != null)
                itemData.MoneyText.text = playerData.money + " $";

            ShowSuccess();
        }
        else
        {
            AudioManager.Instance?.SFXmusic("FailedToBuy");
            ShowFailed();
        }

        if (itemData.ButtonText != null)
            itemData.ButtonText.text = "Owned : " + Owned + "  /  Price : " + itemData.price;
    }

    private void ShowFailed()
    {
        if (feedbackRoutine != null)
            StopCoroutine(feedbackRoutine);

        feedbackRoutine = StartCoroutine(FailedFeedbackRoutine());
    }

    private void ShowSuccess()
    {
        if (feedbackRoutine != null)
            StopCoroutine(feedbackRoutine);

        feedbackRoutine = StartCoroutine(SuccessFeedbackRoutine());
    }

    private IEnumerator FailedFeedbackRoutine()
    {
        if (itemData.BuyButton != null && itemData.BuyButton.image != null)
            itemData.BuyButton.image.color = Color.red;

        if (itemData.ButtonText != null)
            itemData.ButtonText.text = "Failed";

        yield return new WaitForSeconds(2f);

        if (itemData.BuyButton != null && itemData.BuyButton.image != null)
            itemData.BuyButton.image.color = originalButtonColor;

        if (itemData.ButtonText != null)
            itemData.ButtonText.text = originalButtonText;

        feedbackRoutine = null;
    }

    private IEnumerator SuccessFeedbackRoutine()
    {
        if (itemData.BuyButton != null && itemData.BuyButton.image != null)
            itemData.BuyButton.image.color = Color.green;

        if (itemData.ButtonText != null)
            itemData.ButtonText.text = "Owned: " + Owned;

        yield return new WaitForSeconds(2f);

        if (itemData.BuyButton != null && itemData.BuyButton.image != null)
            itemData.BuyButton.image.color = originalButtonColor;

        if (itemData.ButtonText != null)
            itemData.ButtonText.text = originalButtonText;

        feedbackRoutine = null;
    }
}