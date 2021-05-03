using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConfigVideo : MonoBehaviour
{
    public GameObject canvasVideo;
    [SerializeField]
    private Transform cameraPreview;
    private VrData.VideoPopups currentVideoData;

    public void InitHandler(VrData.VideoPopups videoData) {
        currentVideoData = videoData;
        this.transform.localRotation = Quaternion.Euler(videoData.iconRotation);
        if(cameraPreview != null)
            cameraPreview.rotation = this.transform.rotation;
        UpdatePreview(currentVideoData);
    }

    public void UpdatePreview(VrData.VideoPopups videoData) {
        
    }
}
