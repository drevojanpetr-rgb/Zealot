using UnityEngine;

public class ItemManager : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;

    public bool ValidateItemPurchase(Items item)
    {
        Inventory inv = Inventory.Instance;
        if (playerData == null || inv == null) return false;

        int id = item.itemData.id;

        if (playerData.money < item.itemData.price)
        {
            Debug.Log("NO MONEY");
            return false;
        }

        if (inv.TotalItems() >= playerData.maxItems)
        {
            Debug.Log("Too many items");
            return false;
        }

        if (!inv.CanAdd(id, 1))
        {
            Debug.Log("Inventory full");
            return false;
        }

        if (inv.Add(id, 1) != 0) return false;

        playerData.money -= item.itemData.price;
        playerData.itemCount = (short)inv.TotalItems();
        return true;
    }
}