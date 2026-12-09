using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public Sounds[] musicsounds, sfxsounds;
    public AudioSource musicSource, sfxSource;
    public float musicUserVolume = 1f;
    private Sounds currentMusic;
    private readonly Dictionary<string, float> lastSfxTimes = new Dictionary<string, float>();

    private void Update()
    {
        if (currentMusic != null) musicSource.volume = musicUserVolume * currentMusic.volume;
    }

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
        PlayMusic(sceneName == "MainArea" ? "Game" : "Menu");
    }

    public void PlayMusic(string name)
    {
        Sounds s = Array.Find(musicsounds, x => x.name == name);

        if (s == null)
        {
            Debug.Log("Music not found: " + name);
            return;
        }

        currentMusic = s;
        musicSource.volume = musicUserVolume * s.volume;

        if (musicSource.clip == s.Clip && musicSource.isPlaying) return;

        musicSource.clip = s.Clip;
        musicSource.Play();
    }

    public void SFXmusic(string name, float minInterval = 0f)
    {
        if (minInterval > 0f && lastSfxTimes.TryGetValue(name, out float lastTime))
        {
            if (Time.unscaledTime - lastTime < minInterval) return;
        }

        Sounds s = Array.Find(sfxsounds, x => x.name == name);

        if (s == null)
        {
            Debug.Log("Sound not found: " + name);
            return;
        }

        if (s.Clip == null) return;

        lastSfxTimes[name] = Time.unscaledTime;
        sfxSource.PlayOneShot(s.Clip, s.volume);
    }

    public void MusicVolume(float volume)
    {
        musicUserVolume = volume;
    }

    public void ToggleMusic()
    {
        musicSource.mute = !musicSource.mute;
    }

    public void ToggleSFX()
    {
        sfxSource.mute = !sfxSource.mute;
    }

    public void sfxVolume(float volume)
    {
        sfxSource.volume = volume;
    }
}