using UnityEngine;
using UnityEngine.UI;

public class ButtonAudioPlayer : MonoBehaviour {
    public Button button;
    public AudioClip soundEffect;
    public float pitchHigh = 0.9f;
    public float pitchLow = 1.1f;

    void Start() {
        button = GetComponent<Button>();
        button.onClick.AddListener(PlaySound);
    }

    void PlaySound() {
        SoundManager.Instance.PlaySoundEffect(soundEffect,pitchLow, pitchHigh);
    }

    void OnDestroy() {
        if(button != null) {
            button.onClick.RemoveListener(PlaySound);
        }
    }
}