
using UnityEngine;
using UnityEngine.SceneManagement;

public static class AspectRatioBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;

        ApplyToAllCameras();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyToAllCameras();
    }

    private static void ApplyToAllCameras()
    {
        foreach (Camera cam in Object.FindObjectsOfType<Camera>(true))
        {
            if (cam.GetComponent<Fixed16by9>() == null)
            {
                cam.gameObject.AddComponent<Fixed16by9>();
            }
        }
    }
}
