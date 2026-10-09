using UnityEngine;

public class AttackManager : MonoBehaviour
{
    public void AttackStationary(Vector2 AttackCenter, Vector2 AttackSize, float damage)
    {
        Debug.Log("attacked");

        Collider2D[] targetHits = Physics2D.OverlapBoxAll(AttackCenter, AttackSize, 0f);

        foreach (Collider2D target in targetHits)
        {
            if (target.gameObject == this.gameObject) continue;
            Debug.Log("Hit --" + target.name);
            HealthManager targetHealth = target.GetComponent<HealthManager>();

            if (targetHealth != null)
            {
                Debug.Log("Has HealthManager");
                targetHealth.TakeDamage(damage);
            }
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, Vector3.one);
    }
}
