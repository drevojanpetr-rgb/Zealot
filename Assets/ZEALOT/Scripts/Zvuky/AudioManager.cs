using System;
using UnityEngine;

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
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        PlayMusic("Theme"); 
    }
    public void PlayMusic(string name)
    {
        Sounds s = Array.Find(musicsounds, x => name == name);

        if (s == null) Debug.Log("Zvuk nebyl nahrán");
        else musicSource.clip = s.Clip; musicSource.Play();
    }
    public void SFXmusic(string name)
    {
        Sounds s = Array.Find(sfxsounds, x => x.name == name);

        if (s == null) Debug.Log("Zvuk nebyl nahrán");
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

