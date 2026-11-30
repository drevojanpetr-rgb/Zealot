using UnityEngine;

public class Wind : MonoBehaviour
{
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        Debug.Log("In trigger");
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("winded");
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Debug.Log("rb not null");
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y + 1);
            }
        }
    }
}
