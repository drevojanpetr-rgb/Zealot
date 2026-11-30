using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public GameObject startPos;
    public GameObject endPos;
    public float speed = 5f;
    public Vector3 moveTo; // Changed from Vector2 to Vector3

    void Start()
    {
        moveTo = endPos.transform.position;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, moveTo, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, moveTo) < 0.05f)
        {
            if (moveTo == endPos.transform.position)
            {
                moveTo = startPos.transform.position;
            }
            else
            {
                moveTo = endPos.transform.position;
            }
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
