using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class FinishZone : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            RunTimer.Instance?.Finish();
        }
    }
}