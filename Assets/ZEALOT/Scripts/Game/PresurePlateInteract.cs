using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PresurePlateInteract : MonoBehaviour
{
    [SerializeField]public GameObject[] GateBlocks;
    [SerializeField] public float disabledDuration;
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("GotBefore Disable");
            StartCoroutine(DisableEnabeGates());
        }
    }

    IEnumerator DisableEnabeGates()
    {
        Debug.Log("Disable");
        foreach (GameObject gate in GateBlocks)
        {
            Debug.Log("Disabledd");
            gate.SetActive(false);
        }
        yield return new WaitForSeconds(disabledDuration);
        foreach (GameObject gate in GateBlocks)
        {
            gate.SetActive(true);
        }
    }
}
