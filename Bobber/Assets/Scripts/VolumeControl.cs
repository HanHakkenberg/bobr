using UnityEngine;
using UnityEngine.UI;

public class VolumeControl : MonoBehaviour {
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Toggle musicToggle;

    void Start() {
        // Initialize the UI elements with the current settings from AudioManager
        musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        sfxVolumeSlider.value = PlayerPrefs.GetFloat("SfxVolume", 0.75f);
        musicToggle.isOn = PlayerPrefs.GetInt("MainVolume", 0) == 0;

        // Add listeners to the sliders and toggle
        musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
        musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
    }

    void OnMusicVolumeChanged(float value) {
        SoundManager.Instance.SetMusicVolume(value);
    }

    void OnSfxVolumeChanged(float value) {
        SoundManager.Instance.SetSfxVolume(value);
    }

    void OnMusicToggleChanged(bool isOn) {
        SoundManager.Instance.SetMusicMute(!isOn);
    }

    void OnDestroy() {
        // Remove the listeners when the script is destroyed to avoid potential errors
        musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
        sfxVolumeSlider.onValueChanged.RemoveListener(OnSfxVolumeChanged);
        musicToggle.onValueChanged.RemoveListener(OnMusicToggleChanged);
    }
}
