using UnityEngine;

public class BulletShooter : MonoBehaviour
{
    public GameObject bullerPrefab;
    public GameObject endPoint;
    public float ShotsInSec = 3;
    public float BulletSpeed = 5;

    private float lastShotTime = 0;
    private GameObject bullet;

    void Update()
    {
        // 1. Spawn a new bullet if there isn't one AND the cooldown is ready
        if (bullet == null && Time.time - lastShotTime > 1f / ShotsInSec)
        {
            bullet = Instantiate(bullerPrefab, transform.position, Quaternion.identity);
            lastShotTime = Time.time; // Reset the timer
        }

        // 2. Move the bullet smoothly every frame (outside the timer)
        if (bullet != null)
        {
            bullet.transform.position = Vector2.MoveTowards(
                bullet.transform.position,
                endPoint.transform.position,
                BulletSpeed * Time.deltaTime // Smooth movement per second
            );

            if (Vector2.Distance(endPoint.transform.position, bullet.transform.position) < 0.05f)
            {
                Destroy(bullet);
            }
        }
    }
}