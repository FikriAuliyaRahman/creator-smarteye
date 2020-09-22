using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioLibraryObj : MonoBehaviour
{
    [SerializeField]
    private Text text_Name;
    [SerializeField]
    private Text text_Time;
    [SerializeField]
    private Image background;
    [SerializeField]
    private Color selectedColor;

    public void InitObj(AudioLibraryHandler.AudioFile audioFile) {
        text_Name.text = audioFile.fileName;
        text_Time.text = TimeFloatToString(audioFile.clip.length);
    }

    public void DeleteAudio() {
        AudioLibraryHandler.Instance.ConfirmDeleteAudioByFileName(text_Name.text);
    }

    public string GetAudioFileName() {
        return text_Name.text;
    }

    public void OnSelect() {
        background.color = selectedColor;
        AudioLibraryHandler.Instance.OnAudioLibrarySelected(this);
    }

    public void OnDeselect() {
        background.color = Color.clear;
    }

    private string TimeFloatToString(float time) {
        TimeSpan ts = TimeSpan.FromSeconds(time);
        return string.Format("{0:00}:{1:00}", ts.TotalMinutes, ts.Seconds);
    }
}
