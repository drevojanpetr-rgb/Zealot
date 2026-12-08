using UnityEngine;

public class Coin : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;
    [SerializeField] public int Value = 1;
    [SerializeField] public GameObject moneyPlus;
    [SerializeField] public GameObject moneyFail;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Vector2 spawnPos = (Vector2)transform.position + new Vector2(0f, 0.2f);

            if (playerData.money + (Value + playerData.flatMoneyAdd ) * playerData.moneyMultiplier <= playerData.maxMoney)
            {
                playerData.money += (long)((Value + playerData.flatMoneyAdd) * playerData.moneyMultiplier);
                AudioManager.Instance?.SFXmusic("Coin");
                if (moneyPlus != null)
                {
                    Instantiate(moneyPlus, spawnPos, Quaternion.identity);
                }
            }
            else
            {
                if (moneyFail != null)
                {
                    Instantiate(moneyFail, spawnPos, Quaternion.identity);
                }
            }

            Destroy(gameObject);
        }
    }
}
