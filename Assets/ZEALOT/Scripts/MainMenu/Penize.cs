using TMPro;
using UnityEngine;

public class Penize : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;
    [SerializeField]TextMeshProUGUI penizeText;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        penizeText.text = playerData.money.ToString() + " $ ";
    }
}
