using UnityEngine;

public class AttackManager : MonoBehaviour
{
    public GameObject attackSpritePrefab;
    public float spriteDuration = 0.2f;
    private Vector2 debugAttackCenter;
    private Vector2 debugAttackSize;
    private bool showDebugHitbox = false;

    public void AttackStationary(Vector2 AttackCenter, Vector2 AttackSize, float damage)
    {
        debugAttackCenter = AttackCenter;
        debugAttackSize = AttackSize;
        showDebugHitbox = true;

        if (attackSpritePrefab != null)
        {
            GameObject spawnedSprite = Instantiate(attackSpritePrefab, AttackCenter, Quaternion.identity);
            Destroy(spawnedSprite, spriteDuration);
        }
        Collider2D[] targetHits = Physics2D.OverlapBoxAll(AttackCenter, AttackSize, 0f);

        foreach (Collider2D target in targetHits)
        {
            if (target.gameObject == this.gameObject) continue;

            HealthManager targetHealth = target.GetComponent<HealthManager>();
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(damage);
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (showDebugHitbox)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(debugAttackCenter, debugAttackSize);
        }
    }
}
