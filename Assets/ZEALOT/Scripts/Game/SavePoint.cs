using System.Collections; // Needed for IEnumerator
using UnityEngine;

public class SavePoint : MonoBehaviour
{
    private PlayerData playerData => PlayerData.Instance;
    public Transform player;
    public GameObject savePopup;
    public GameObject saveSucessPopup;
    public float interactRange = 3f;
    public float popupDuration = 2f; // How many seconds the success message stays visible

    private bool showingSuccess = false;

    void Start()
    {
        savePopup.SetActive(false);
        saveSucessPopup.SetActive(false);
    }

    void Update()
    {
        // Don't show the "Press to Save" prompt while the "Saved!" message is active
        if (showingSuccess) return;

        if (Vector2.Distance(player.position, transform.position) < interactRange)
        {
            savePopup.SetActive(true);

            if (Input.GetKeyDown(playerData.keybinds.interactKey))
            {
                StartCoroutine(ShowSuccessPopup());
                playerData.savePoint = player.position;
                AudioManager.Instance?.SFXmusic("Save");
            }
        }
        else
        {
            savePopup.SetActive(false);
        }
    }

    IEnumerator ShowSuccessPopup()
    {
        showingSuccess = true;
        savePopup.SetActive(false);

        saveSucessPopup.transform.position = savePopup.transform.position;
        saveSucessPopup.SetActive(true);

        // Wait for the specified number of seconds
        yield return new WaitForSeconds(popupDuration);

        // Hide the success popup and allow interacting again
        saveSucessPopup.SetActive(false);
        showingSuccess = false;
    }
}