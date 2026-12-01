using UnityEngine;

public class LaserShooter : MonoBehaviour
{   
    public GameObject laserShot;
    public GameObject endPlace;
    public float laserDuration = 2f;
    public float laserDelay = 3f;
    private float lastChange = 0;
    private bool active = false;

    private GameObject laser;
    void Start()
    {
        
    }

    void Update()
    {
        if (active && Time.time - lastChange > laserDuration)
        {
            if (laser != null)
            {
                Destroy(laser);
            }
            active = false;
            lastChange = Time.time;
        }
        else if (!active && Time.time - lastChange > laserDelay)
        {
            if (laserShot == null || endPlace == null) return;

            laser = Instantiate(laserShot);
            UpdateLaserTransform();

            active = true;
            lastChange = Time.time;
        }

        if (active && laser != null && endPlace != null)
        {
            UpdateLaserTransform();
        }
    }

    void UpdateLaserTransform()
    {
        Vector2 startPos = transform.position;
        Vector2 endPos = endPlace.transform.position;

        laser.transform.position = new Vector3(
            (startPos.x + endPos.x) / 2f,
            (startPos.y + endPos.y) / 2f,
            laserShot.transform.position.z
        );

        Vector2 direction = (endPos - startPos).normalized;
        laser.transform.right = direction;

        float distance = Vector2.Distance(startPos, endPos);
        SpriteRenderer sr = laser.GetComponentInChildren<SpriteRenderer>();

        float spriteWidth = (sr != null && sr.sprite != null) ? sr.sprite.bounds.size.x : 1f;

        Vector3 newScale = laser.transform.localScale;
        newScale.x = distance / spriteWidth;
        laser.transform.localScale = newScale;
    }
}

