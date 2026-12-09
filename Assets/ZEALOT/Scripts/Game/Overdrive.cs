using System.Collections;
using UnityEngine;

public class Overdrive : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;

    public float speedBoost = 2f;
    public float jumpBoost = 1f;
    public float boostDuration = 3f;
    private bool isActive = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player") && !isActive)
        {
            StartCoroutine(doOverdrive());
        }
    }
    IEnumerator doOverdrive()
    {
        isActive = true; 
        AudioManager.Instance?.SFXmusic("Overdrive");
        playerData.speedBoost += speedBoost;
        playerData.jumpPowerBoost += jumpBoost;
        yield return new WaitForSeconds(boostDuration);
        playerData.speedBoost -= speedBoost;
        playerData.jumpPowerBoost -= jumpBoost;
        isActive = false;
    }
}
