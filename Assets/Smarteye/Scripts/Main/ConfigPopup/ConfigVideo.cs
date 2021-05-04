using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfigVideo : MonoBehaviour
{
    [SerializeField]
    private Text title;
    [SerializeField]
    private Text caption;

    public GameObject canvasVideo;
    [SerializeField]
    private Transform cameraPreview;
    private VrData.VideoSlidePopup currentVideoData;
    private int currentIndex = 0;

    public void InitHandler(VrData.VideoSlidePopup videoData) {
        currentVideoData = videoData;
        this.transform.localRotation = Quaternion.Euler(videoData.iconRotation);
        if(cameraPreview != null)
            cameraPreview.rotation = this.transform.rotation;
        currentIndex = 0;
        UpdateTitle(currentVideoData.content.title);
    }

    public void UpdatePreview(VrData.VideoSlidePopup videoData) {
        currentVideoData = videoData;
        UpdateTitle(currentVideoData.content.title);
        SelectSlide(currentIndex);
    }

    public void SelectSlide(int index) {
        currentIndex = index;
        UpdateCaption(currentVideoData.content.slides[currentIndex].description);
    }

    public void UpdateTitle(string content) {
        title.text = content;
    }

    public void UpdateCaption(string content) {
        caption.text = content;
    }
}
