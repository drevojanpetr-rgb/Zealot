using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void Menu()
    {
        SceneManager.LoadSceneAsync(0);
    }

    public void SkillTree()
    {
        SceneManager.LoadSceneAsync("SkillTree");
    }
}
