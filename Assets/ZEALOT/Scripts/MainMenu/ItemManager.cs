using UnityEngine;

public class ItemManager : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;
    public bool ValidateItemPurchase(Items item)
    {
        if (playerData.money < item.itemData.price)
        {
            Debug.Log("NO MONEY");
            return false;
        }
        int uniqueItems = 0;
        int items = 0;
        foreach(int i in playerData.items)
        {
            if(i> 0) uniqueItems++;

            items += i;
        }
        if (items >= playerData.maxItems)
        {
            Debug.Log("Too many items");
            return false;
        }
        if (uniqueItems >= playerData.maxUniqueItems && playerData.items[item.itemData.id] == 0)
        {
            Debug.Log("Too many diff items");
            return false;
        }

        playerData.itemCount = (short)items;
        playerData.items[item.itemData.id]++;
        playerData.money -= item.itemData.price;
        Debug.Log(playerData.money);
        Debug.Log(playerData.items);
        return true;

    }
}
