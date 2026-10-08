using UnityEngine;
using UnityEngine.SceneManagement;

public class PAUZA : MonoBehaviour
{
    [SerializeField] GameObject pausemenu;
    public void Pause()
    {
        pausemenu.SetActive(true);
        Time.timeScale = 0;
    }
    public void Menu()
    {
        SceneManager.LoadScene(0);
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
