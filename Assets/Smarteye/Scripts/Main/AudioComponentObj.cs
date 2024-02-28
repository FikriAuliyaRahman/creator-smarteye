using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioComponentObj : MonoBehaviour
{
    [SerializeField]
    private GameObject availablePanel;
    [SerializeField]
    private GameObject nonePanel;
    [SerializeField]
    private Text text_Name;
    [SerializeField]
    private InputField input_Volume;
    [SerializeField]
    private Toggle toggle_IsLoop;
    [SerializeField]
    private Text text_Time;
    [SerializeField]
    private Image image_State;
    [SerializeField]
    private Sprite spritePlay;
    [SerializeField]
    private Sprite spritePause;
    [SerializeField]
    private Slider slider;
    [SerializeField]
    private AudioSource audioSource;

    private VrData.RoomAudio roomAudio;
    private AudioLibraryHandler.AudioFile audioFile;
    private float clipLength;
    private string clipLengthString;
    private bool isSliderClicked;

    public void InitObj(VrData.RoomAudio _roomAudio) {
        roomAudio = _roomAudio;
        audioFile = AudioLibraryHandler.Instance.GetAudioFileByName(roomAudio.url);
        bool audioAvailable = audioFile != null;
        availablePanel.SetActive(audioAvailable);
        nonePanel.SetActive(!audioAvailable);
        isSliderClicked = false;
        if (!audioAvailable) return;
        text_Name.text = audioFile.fileName;
        input_Volume.text = roomAudio.volume.ToString();
        toggle_IsLoop.isOn = roomAudio.isLoop;
        audioSource.clip = audioFile.clip;
        audioSource.volume = roomAudio.volume/100;
        clipLength = audioSource.clip.length;
        clipLengthString = TimeFloatToString(clipLength);
        StopAudio();
        UpdateSliderAndTime();
    }

    public void Update() {
        if (audioSource.isPlaying) {
            UpdateSliderAndTime();
        }
    }

    public void OnLoopToggle(bool isTrue) {
        roomAudio.isLoop = isTrue;
    }

    public void OnVolumeChange() {
        roomAudio.volume = float.Parse(input_Volume.text);
        audioSource.volume = roomAudio.volume/100;
    }

    public void OnSliderClicked(bool isClicked) {
        isSliderClicked = isClicked;
    }

    public void OnSliderRelease() {
        audioSource.time = slider.value * audioSource.clip.length;
    }

    private void UpdateSliderAndTime() {
        if(!isSliderClicked) slider.value = audioSource.time / audioSource.clip.length;
        text_Time.text = TimeFloatToString(audioSource.time) + " / " + clipLengthString;
    }

    public void OnButtonStateClicked() {
        if (audioSource.isPlaying) {
            PauseAudio();
        } else {
            PlayAudio();
        }
    }

    private void PlayAudio() {
        audioSource.Play();
        image_State.sprite = spritePause;
    }

    private void PauseAudio() {
        audioSource.Pause();
        image_State.sprite = spritePlay;
    }

    public void StopAudio() {
        audioSource.time = 0;
        audioSource.Stop();
        image_State.sprite = spritePlay;
    }

    public void RemoveAudio() {
        StopAudio();
        SceneComponentHandler.Instance.RemoveAudio(audioFile.fileName);
    }

    private string TimeFloatToString(float time) {
        TimeSpan ts = TimeSpan.FromSeconds(time);
        return string.Format("{0:00}:{1:00}", ts.TotalMinutes, ts.Seconds);
    }
}
