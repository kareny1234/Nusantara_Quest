using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Sc_options : MonoBehaviour
{
    [Header("Audio Mixer")]
    public AudioMixer masterMixer;

    [Header("UI References")]
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;
    public Toggle fullscreenToggle;

    void Start()
    {
        // Load saved values
        float masterVol = PlayerPrefs.GetFloat("MasterVol", 1f);
        float musicVol  = PlayerPrefs.GetFloat("MusicVol", 1f);
        float sfxVol    = PlayerPrefs.GetFloat("SFXVol", 1f);

        // Set slider values without triggering sound
        if (masterSlider != null) masterSlider.SetValueWithoutNotify(masterVol);
        if (musicSlider  != null) musicSlider.SetValueWithoutNotify(musicVol);
        if (sfxSlider    != null) sfxSlider.SetValueWithoutNotify(sfxVol);

        // Apply volumes to mixer
        SetMasterVolume(masterVol);
        SetMusicVolume(musicVol);
        SetSFXVolume(sfxVol);

        // Load fullscreen setting
        bool isFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        if (fullscreenToggle != null)
            fullscreenToggle.isOn = isFullscreen;

        Screen.fullScreen = isFullscreen;
    }

    // ===================== AUDIO =====================

    public void SetMasterVolume(float volume)
    {
        if (volume <= 0.0001f)
            masterMixer.SetFloat("MasterVolume", -80f);
        else
            masterMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);

        PlayerPrefs.SetFloat("MasterVol", volume);
    }

    public void SetMusicVolume(float volume)
    {
        if (volume <= 0.0001f)
            masterMixer.SetFloat("MusicVolume", -80f);
        else
            masterMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20);

        PlayerPrefs.SetFloat("MusicVol", volume);
    }

    // 🔥 FIX UTAMA ADA DI SINI
    public void SetSFXVolume(float volume)
    {
        if (volume <= 0.0001f)
        {
            // MUTE TOTAL (tidak ada click sound bocor)
            masterMixer.SetFloat("SFXVolume", -80f);
        }
        else
        {
            float dB = Mathf.Log10(volume) * 20;
            masterMixer.SetFloat("SFXVolume", dB);
        }

        PlayerPrefs.SetFloat("SFXVol", volume);

    }

    // ===================== SCREEN =====================

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
    }
}
