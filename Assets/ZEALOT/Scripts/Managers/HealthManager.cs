using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public int maxHealth = 10;
    private float currentHealth = 10;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log("damage taken on  " + this.name);
        if (currentHealth < 5)
        {
            spriteRenderer.color = Color.red;
        
        }

        if (currentHealth <= 0)
        {
            Die();
        }

    }

    public void Die()
    {
        Destroy(gameObject);

    }
}
