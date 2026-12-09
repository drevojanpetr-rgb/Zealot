using UnityEngine;

public class Platform : MonoBehaviour
{
    [SerializeField]public float stayDuration = 10;
    private float lastTouch = 0;
    private bool WasTouched = false;
    void Start()
    {
        
    }

    
    void Update()
    {
        if (Time.time - lastTouch > stayDuration && WasTouched)
        {
            Debug.Log("Destroyed");
            Destroy(gameObject);
        }
    }
    
    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            lastTouch = Time.time;
            WasTouched = true;
        }


        
    }
}
