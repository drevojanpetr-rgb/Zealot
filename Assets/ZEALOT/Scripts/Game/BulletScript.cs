using Unity.VisualScripting;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;
    public float damage = 25;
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
            if(!playerData.Damage(damage))
            {
                other.transform.position = playerData.savePoint;
            }
        }
    }
}
