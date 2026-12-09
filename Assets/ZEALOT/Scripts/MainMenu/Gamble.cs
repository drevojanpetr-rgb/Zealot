using TMPro;
using UnityEngine;

public class Gamble : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;
    public int price = 10;
    [SerializeField] public TextMeshProUGUI gambleText;
    [SerializeField] public TextMeshProUGUI Popup;

    private string[] itemInfo = new string[]
    {
        "Prismatic Monster\nYOU ARE SO SPED SPED SPED YOU GO BREEEEEE BRE BRE",
        "Defensive Potion\nThis drink makes you take less damage",
        "Shield\nBlock next 5 enemy hits",
        "Monster\nGreat drink the sweet caffine lets you be even faster",
        "Cloud\nYou can place a temporary platform",
        "Grapler\nYou can graple to any surface",
        "Checkpoint\nDying brings you back here. One time use",
        "Health Potion\nHeals you for 30 health",
        "Launch Pad\nBouces you up",
        "White Monster\nTastes perfect and looks even better. Will make you sped . . ."
    };

    private int TotalItems()
    {
        return Inventory.Instance != null ? Inventory.Instance.TotalItems() : 0;
    }

    void Start()
    {
        Popup.text = "";
        price = 10 + 10 * TotalItems();
        gambleText.text = price.ToString();
    }

    public void GambleForItem()
    {
        Inventory inv = Inventory.Instance;
        if (playerData == null || inv == null)
        {
            return;
        }

        int total = inv.TotalItems();
        price = 10 + 10 * total;
        gambleText.text = price.ToString();

        if (total >= playerData.maxItems)
        {
            gambleText.text = "YOU HAVE MAXIMUM ITEMS";
            AudioManager.Instance?.SFXmusic("FailedToBuy");
            return;
        }
        if (price > playerData.money)
        {
            gambleText.text = "YOU DONT HAVE ENOUGH MONEY";
            AudioManager.Instance?.SFXmusic("FailedToBuy");
            return;
        }

        int random;
        int monsters = inv.CountOf(3) + inv.CountOf(9);
        if (total > 0 && monsters == total)
        {
            random = 10;
        }
        else
        {
            int roll = Random.Range(1, 101);

            if (roll <= 70)
            {
                random = Random.Range(1, 5);
            }
            else if (roll <= 95)
            {
                random = Random.Range(5, 9);
            }
            else
            {
                random = 9;
            }
        }

        if (!inv.CanAdd(random, 1))
        {
            gambleText.text = "INVENTORY FULL";
            AudioManager.Instance?.SFXmusic("FailedToBuy");
            return;
        }

        inv.Add(random, 1);
        AudioManager.Instance?.SFXmusic("GambleWin");
        playerData.money -= price;
        playerData.itemCount = (short)inv.TotalItems();

        Popup.text = itemInfo[random == 10 ? 0 : random];
        CancelInvoke(nameof(HidePopup));
        Invoke(nameof(HidePopup), 5f);

        price = 10 + 10 * inv.TotalItems();
        gambleText.text = price.ToString();
    }

    private void HidePopup()
    {
        Popup.text = "";
    }
}