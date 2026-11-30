using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField]public GameObject[] Positions;
    [SerializeField] public float speed = 5f;
    public Vector3 moveTo; // Changed from Vector2 to Vector3
    private short movingTowards = 0;
    void Start()
    {
        moveTo = Positions[0].transform.position;
        movingTowards = 0;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, moveTo, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, moveTo) < 0.05f)
        {
            if(movingTowards >= Positions.Length-1)
            {
                movingTowards = 0;
            }
            else
            {
                movingTowards += 1;
            }
            moveTo = Positions[movingTowards].transform.position;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
