using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Buttonglobal : MonoBehaviour
{
    private static Buttonglobal instance;

    private readonly HashSet<Button> hooked = new HashSet<Button>();
    private float nextScan;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        if (instance != null) return;

        GameObject go = new GameObject("[Buttonglobal]");
        instance = go.AddComponent<Buttonglobal>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Scan();
    }

    private void Update()
    {
        if (Time.unscaledTime < nextScan) return;
        nextScan = Time.unscaledTime + 0.25f;
        Scan();
    }

    private void Scan()
    {
        hooked.RemoveWhere(b => b == null);

        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < buttons.Length; i++)
        {
            if (hooked.Add(buttons[i]))
            {
                buttons[i].onClick.AddListener(Play);
            }
        }
    }

    private void Play()
    {
        if (AudioManager.Instance == null) return;
        AudioManager.Instance.SFXmusic("Button");
    }
}