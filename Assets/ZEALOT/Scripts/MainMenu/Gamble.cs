using TMPro;
using UnityEngine;

public class Gamble : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;
    public int price = 10;
    private int items = 0;
    private int uniqueItems = 0;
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

    void Start()
    {
        Popup.text = "";
        price = 10 + 10 * playerData.itemCount;
        gambleText.text = price.ToString();
    }

    public void GambleForItem()
    {
        if (playerData == null)
        {
            return;
        }

        items = 0;
        uniqueItems = 0;
        int onlyMonsterCounter = 0;
        int index = 0;
        foreach (int item in playerData.items)
        {
            if (item != 0)
            {
                uniqueItems++;
                items += item;
            }
            if (item == 0 || index == 3 || index == 9)
            {
                onlyMonsterCounter++;
            }
            index++;
        }

        price = 10 + 10 * playerData.itemCount;
        gambleText.text = price.ToString();

        if (items >= playerData.maxItems)
        {
            gambleText.text = "YOU HAVE MAXIMUM ITEMS";
            return;
        }
        if (price > playerData.money)
        {
            gambleText.text = "YOU DONT HAVE ENOUGH MONEY";
            return;
        }

        int random = 1;
        bool limitReached = uniqueItems >= playerData.maxUniqueItems;
        if (onlyMonsterCounter == playerData.items.Length && items > 0)
        {
            random = 0;
        }
        else
        {
            do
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

            } while (limitReached && playerData.items[random] == 0);
        }

        playerData.money -= price;
        playerData.items[random]++;
        playerData.itemCount++;

        Popup.text = itemInfo[random];
        CancelInvoke(nameof(HidePopup));
        Invoke(nameof(HidePopup), 5f);

        price = 10 + 10 * playerData.itemCount;
        gambleText.text = price.ToString();
    }

    private void HidePopup()
    {
        Popup.text = "";
    }
}