using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public Sounds[] musicsounds, sfxsounds;
    public AudioSource musicSource, sfxSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        if (Instance != this) return;
        PlayForScene(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;
        PlayForScene(scene.name);
    }

    private void PlayForScene(string sceneName)
    {
        PlayMusic(sceneName == "MainArea" ? "Game" : "Theme");
    }

    public void PlayMusic(string name)
    {
        Sounds s = Array.Find(musicsounds, x => x.name == name);

        if (s == null)
        {
            Debug.Log("Music not found: " + name);
            return;
        }

        if (musicSource.clip == s.Clip && musicSource.isPlaying) return;

        musicSource.clip = s.Clip;
        musicSource.Play();
    }

    public void SFXmusic(string name)
    {
        Sounds s = Array.Find(sfxsounds, x => x.name == name);

        if (s == null) Debug.Log("Sound not found: " + name);
        else sfxSource.PlayOneShot(s.Clip);
    }

    public void ToggleMusic()
    {
        musicSource.mute = !musicSource.mute;
    }

    public void ToggleSFX()
    {
        sfxSource.mute = !sfxSource.mute;
    }

    public void MusicVolume(float volume)
    {
        musicSource.volume = volume;
    }

    public void sfxVolume(float volume)
    {
        sfxSource.volume = volume;
    }
}