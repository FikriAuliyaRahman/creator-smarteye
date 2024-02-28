using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VrVideoHandler : MonoBehaviour {
    public VideoPlayer vidPlayer;

    public static VrVideoHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    private void Update() {
        //CheckOver();
    }

    public void PlayVid(string url) {
        vidPlayer.source = VideoSource.Url;
        vidPlayer.url = url;

        vidPlayer.controlledAudioTrackCount = 1;
        vidPlayer.EnableAudioTrack(0, true);
        vidPlayer.SetTargetAudioSource(0, this.GetComponent<AudioSource>());
        vidPlayer.Play();
        
    }

    public void StopVid() {
        if(vidPlayer.isPlaying)
            vidPlayer.Stop();
    }

    private void CheckOver() {
        long playerCurrentFrame = vidPlayer.frame;
        long playerFrameCount = Convert.ToInt64(vidPlayer.frameCount);

        if (playerCurrentFrame < playerFrameCount) {
            print("VIDEO IS PLAYING");
        } else {
            print("VIDEO IS OVER");
        }
    }
}
