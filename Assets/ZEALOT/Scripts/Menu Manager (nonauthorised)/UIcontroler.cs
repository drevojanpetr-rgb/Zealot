using UnityEngine;
using UnityEngine.UI;

public class UIcontroler : MonoBehaviour
{
    public Slider _musicSlider, _sfxSlider;

    void OnEnable()
    {
        SyncSliders();
    }

    void Start()
    {
        SyncSliders();
    }

    void SyncSliders()
    {
        var am = AudioManager.Instance;
        if (am == null) return;
        if (_musicSlider != null && am.musicSource != null) _musicSlider.SetValueWithoutNotify(am.musicSource.volume);
        if (_sfxSlider != null && am.sfxSource != null) _sfxSlider.SetValueWithoutNotify(am.sfxSource.volume);
    }

    public void ToggleMusic()
    {
        AudioManager.Instance.ToggleMusic();
    }

    public void ToggleSFX()
    {
        AudioManager.Instance.ToggleSFX();
    }

    public void MusicVolume()
    {
        AudioManager.Instance.MusicVolume(_musicSlider.value);
    }

    public void SFXVolume()
    {
        AudioManager.Instance.sfxVolume(_sfxSlider.value);
    }
}