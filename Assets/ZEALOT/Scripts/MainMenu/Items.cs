using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

    private void Start()
    {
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

        if (itemData.MoneyText != null)
            itemData.MoneyText.text = playerData.money + " $";
        itemData.ButtonText.text = "Owned : " + playerData.items[itemData.id].ToString() + "  /  Price : " + itemData.price;
    }

    public void BuyItem()
    {
        if (manager.ValidateItemPurchase(this))
        {
            if (itemData.MoneyText != null)
                itemData.MoneyText.text = playerData.money + " $";

            ShowSuccess();
        }
        else
        {
            ShowFailed();
        }
        itemData.ButtonText.text = "Owned : " + playerData.items[itemData.id].ToString() + "  /  Price : " + itemData.price;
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
            itemData.ButtonText.text = "Owned: " + playerData.items[itemData.id];

        yield return new WaitForSeconds(2f);

        if (itemData.BuyButton != null && itemData.BuyButton.image != null)
            itemData.BuyButton.image.color = originalButtonColor;

        if (itemData.ButtonText != null)
            itemData.ButtonText.text = originalButtonText;

        feedbackRoutine = null;
    }
}