using UnityEngine;
using UnityEngine.SceneManagement;
public class NewMonoBehaviourScript : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync("MainArea");
    }
    public void SaveMenu()
    {
        SceneManager.LoadSceneAsync("SaveMenu");
    }
    public void Save1()
    {
        SceneManager.LoadSceneAsync("Save1");
    }
    public void Save2()
    {
        SceneManager.LoadSceneAsync("Save2");
    }
    public void Save3()
    {
        SceneManager.LoadSceneAsync("Save3");
    }
    public void Shop()
    {
        SceneManager.LoadSceneAsync("Shop");
    }
    public void SkillTree()
    {
        SceneManager.LoadSceneAsync("SkillTree");
    }
    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void Settings()
    {
        SceneManager.LoadScene("Settings");
    }
}
