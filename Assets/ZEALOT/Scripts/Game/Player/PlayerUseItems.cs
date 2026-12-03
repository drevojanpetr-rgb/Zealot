using System.Collections;
using UnityEngine;

public class PlayerUseItems : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool UseItem(int itemID)
    {
        switch (itemID)
        {
            case 1:
                break;
            case 2:
                break;
            case 3:
                break;
            case 4:
                break;
            case 5:
                break;
            case 6:
                break;
            case 7:
                break;
            case 8:
                break;
            case 9:
                break;
            default:
                return false;
                
        }
        return true;
    }
    private void Monster()
    {

    }
}
