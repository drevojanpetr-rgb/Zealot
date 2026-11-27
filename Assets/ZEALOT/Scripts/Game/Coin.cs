using UnityEngine;

public class Coin : MonoBehaviour
{
    // Tato funkce se zavolá automaticky, když něco vstoupí do triggeru
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Zkontrolujeme, jestli do mince narazil opravdu hráč
        if (other.CompareTag("Player"))
        {
            // Tady později přičteš skóre (např. GameManager.score += 1;)
            Debug.Log("Mince sebrána!");

            // Smaže minci ze scény
            Destroy(gameObject);
        }
    }
}
