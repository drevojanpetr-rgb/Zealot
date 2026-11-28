using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PAUZA : MonoBehaviour
{
    [SerializeField] GameObject pausemenu;

    private static int lastToggleFrame = -1;

    void Update()
    {
        if (pausemenu == null) return;
        if (Keyboard.current == null) return;
        if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (InventoryUI.BlocksPause) return;
        if (lastToggleFrame == Time.frameCount) return;

        lastToggleFrame = Time.frameCount;

        if (pausemenu.activeSelf) Resume();
        else Pause();
    }

    public void Pause()
    {
        pausemenu.SetActive(true);
        Time.timeScale = 0;
    }

    public void Menu()
    {
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1;
    }

    public void Resume()
    {
        pausemenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }
}