using Unity.VisualScripting;
using UnityEngine;

public class LaserScript : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;
    public float laserDamage = 2;
    private float lastHitTime = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            if (Time.time - lastHitTime > 0.05)
            {
                if (!playerData.Damage(laserDamage))
                {
                    other.transform.position = playerData.savePoint;
                }
            }
        }
    }
}
