using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour {
    #region Singleton
    private static SoundManager _instance;
    public static SoundManager Instance {
        get {
            if(_instance == null) {
                _instance = FindObjectOfType<SoundManager>();
                if(_instance == null) {
                    GameObject singletonObject = new GameObject(typeof(SoundManager).Name);
                    _instance = singletonObject.AddComponent<SoundManager>();
                }
            }
            return _instance;
        }
        set {
            _instance = value;
        }
    }

    private void AwakenManager() {
        if(_instance != null && _instance != this) {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
    #endregion

    public AudioMixer audioMixer;
    public AudioSource musicSource;
    public AudioSource sfxSource;

    private const string MusicVolumeKey = "MusicVolume";
    private const string SfxVolumeKey = "SfxVolume";
    private const string AudioMuteKey = "MainVolume";
    private void Awake() {
        AwakenManager();
    }

    private void Start() {
        LoadSettings();
    }

    public void SetMusicVolume(float value) {
        float volumeLevel = Mathf.Log10(value) * 20;
        if(value > 0.001f) { // Adjust threshold as needed
            audioMixer.SetFloat(MusicVolumeKey, volumeLevel);
        } else {
            audioMixer.SetFloat(MusicVolumeKey, -80f); // Set to -80 if volume is close to 0
        }
        PlayerPrefs.SetFloat(MusicVolumeKey, value);
    }

    public void SetSfxVolume(float value) {
        float volumeLevel = Mathf.Log10(value) * 20;
        if(value > 0.001f) { // Adjust threshold as needed
            audioMixer.SetFloat(SfxVolumeKey, volumeLevel);
        } else {
            audioMixer.SetFloat(SfxVolumeKey, -80f); // Set to -80 if volume is close to 0
        }
        PlayerPrefs.SetFloat(SfxVolumeKey, value);
    }
    public void SetMusicMute(bool isMuted) {
        audioMixer.SetFloat(AudioMuteKey, isMuted ? -80f : Mathf.Log10(PlayerPrefs.GetFloat(AudioMuteKey, 0.75f)) * 20);
        PlayerPrefs.SetInt(AudioMuteKey, isMuted ? 1 : 0); // Store 1 for muted, 0 for unmuted
    }

    public void PlaySoundEffect(AudioClip clip) {
        sfxSource.PlayOneShot(clip);
    }

    public void PlaySoundEffect(AudioClip clip, float minPitch, float maxPitch) {
        float randomPitch = Random.Range(minPitch, maxPitch);
        sfxSource.pitch = randomPitch;
        sfxSource.PlayOneShot(clip);
        // Reset pitch to default (optional)
        //sfxSource.pitch = 1f;
    }

    private void LoadSettings() {
        SetMusicVolume(PlayerPrefs.GetFloat(MusicVolumeKey, 0.5f));
        SetSfxVolume(PlayerPrefs.GetFloat(SfxVolumeKey, 0.5f));
        SetMusicMute(PlayerPrefs.GetInt(AudioMuteKey, 0) == 1); // Check if MusicMuteKey is 1 (muted)
    }
}