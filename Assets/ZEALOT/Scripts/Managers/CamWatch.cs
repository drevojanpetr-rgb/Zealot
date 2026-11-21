using UnityEngine;
using UnityEngine.SceneManagement;

public class CamWatch : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded -= OnLoaded;
        SceneManager.sceneLoaded += OnLoaded;
    }

    private static void OnLoaded(Scene scene, LoadSceneMode mode)
    {
        Camera[] cams = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        UnityEngine.Debug.Log("[CamWatch] frame " + Time.frameCount + " | scena " + scene.name + " | mode " + mode + " | kamer: " + cams.Length);

        foreach (Camera cam in cams)
        {
            UnityEngine.Debug.Log("[CamWatch] kamera '" + cam.name + "' scena=" + cam.gameObject.scene.name + " activeInHierarchy=" + cam.gameObject.activeInHierarchy + " enabled=" + cam.enabled);
            if (cam.GetComponent<CamWatch>() == null) cam.gameObject.AddComponent<CamWatch>();
        }

        GameObject[] roots = scene.GetRootGameObjects();
        string list = "";
        foreach (GameObject go in roots) list += go.name + ", ";
        UnityEngine.Debug.Log("[CamWatch] root objekty scény " + scene.name + ": " + list);
    }

    private void OnDestroy()
    {
        UnityEngine.Debug.Log("[CamWatch] ZNIČENA kamera '" + name + "' frame " + Time.frameCount + " scena=" + gameObject.scene.name + " isLoaded=" + gameObject.scene.isLoaded + "\n" + new System.Diagnostics.StackTrace(true));
    }

    private void OnDisable()
    {
        UnityEngine.Debug.Log("[CamWatch] VYPNUTA kamera '" + name + "' frame " + Time.frameCount + " scena=" + gameObject.scene.name);
    }
}