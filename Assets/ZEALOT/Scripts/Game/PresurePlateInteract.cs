using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PresurePlateInteract : MonoBehaviour
{
    [SerializeField]public GameObject[] GateBlocks;
    [SerializeField] public float disabledDuration;

    private float LastTouchTime = -99999;
    private bool isDisabled = false;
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
            LastTouchTime = Time.time;
        }
        if(Time.time - LastTouchTime <= disabledDuration && !isDisabled)
        {
            isDisabled = true;
            AudioManager.Instance?.SFXmusic("Doors", 0.25f);
            foreach (GameObject gate in GateBlocks)
            {
                Debug.Log("Disabledd");
                gate.SetActive(false);
            }
        }
        else if (Time.time - LastTouchTime > disabledDuration  && isDisabled)
        {
            isDisabled = false;
            AudioManager.Instance?.SFXmusic("Doors", 0.25f);
            foreach (GameObject gate in GateBlocks)
            {
                if (gate != null)
                {
                    gate.SetActive(true);
                }
            }
        }
    }

}
