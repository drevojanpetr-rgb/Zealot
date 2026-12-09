using UnityEngine;

public class Wind : MonoBehaviour
{
    [SerializeField]public short dir =1; //1-Up 2-Right 3-down 4-left
    [SerializeField] public float speedCap = 9999;
    [SerializeField] public float speed = 5;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerStay2D(Collider2D other)
    {

        if (other.gameObject.CompareTag("Player"))
        {

            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                AudioManager.Instance?.SFXmusic("Wind", 1.1f);
                if (dir == 2 && rb.linearVelocity.x < speedCap)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x + speed, rb.linearVelocity.y);
                }
                else if(dir ==3 && rb.linearVelocity.y*-1 < speedCap)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y + -speed);
                }
                else if(dir==4 && rb.linearVelocity.x *-1 < speedCap)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x-speed, rb.linearVelocity.y);
                }
                else if(rb.linearVelocity.y < speedCap)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y + speed);
                }
            }
        }
    }
}
