using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioHandler : MonoBehaviour
{
    public AudioSource audio_Sfx;

    [Header("Audio Clip")]
    [SerializeField]
    private AudioClip clip_ButtonDown;
    [SerializeField]
    private AudioClip clip_ButtonUp;

    public static AudioHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void PlayAudioSfx(AudioClip clip) {
        if (clip == null) {
            Debug.LogWarning("Audio clip not found!");
            return;
        }
        audio_Sfx.clip = clip;
        audio_Sfx.Play();
    }

    public void StopAudioSfx() {
        audio_Sfx.Stop();
    }

    public void PlayButtonDown() {
        PlayAudioSfx(clip_ButtonDown);
    }

    public void PlayButtonUp() {
        PlayAudioSfx(clip_ButtonUp);
    }
}
