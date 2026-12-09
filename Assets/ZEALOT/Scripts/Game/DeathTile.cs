using UnityEngine;

public class DeathTile : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            AudioManager.Instance?.SFXmusic("Death");
            playerData.money -= (playerData.money / 100) * 10; //lose 10% money
            other.transform.position = playerData.savePoint;
        }
    }
}
