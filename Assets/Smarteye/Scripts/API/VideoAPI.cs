using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class VideoAPI : MonoBehaviour
{

    public static VideoAPI Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }


    public void GetVideoId(VrData.VideoSlide videoSlide, Action<VrData.VideoSlide, string, bool> eventDone) {
        StartCoroutine(PlayCoroutine(videoSlide, eventDone));
    }

    private IEnumerator PlayCoroutine(VrData.VideoSlide videoSlide, Action<VrData.VideoSlide, string, bool> eventDone = null) {
        bool isSuccess = false;
        //string url = "https://13.250.97.75/v1/video/?url=" + videoSlide.videoURL;
        string url = "https://api.metanesia.id/api/v1/video/?url=" + videoSlide.videoURL;
        using (UnityWebRequest webRequest = UnityWebRequest.Get(url)) {
            yield return webRequest.SendWebRequest();
            string result = webRequest.downloadHandler.text;
            if (webRequest.isNetworkError || webRequest.isHttpError) {
                isSuccess = false;
                Debug.Log(webRequest.downloadHandler.text);
                Debug.Log(webRequest.error);
            } else {
                isSuccess = true;
            }
            eventDone?.Invoke(videoSlide, result, isSuccess);
        }
        ProcessNotifHandler.Instance.Done();
    }
}
