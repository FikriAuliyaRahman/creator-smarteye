using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConfigImage : MonoBehaviour
{
    public GameObject canvasImage;
    [SerializeField]
    private Transform cameraPreview;
    private VrData.ImageSlidePopup currentImageData;

    public void InitHandler(VrData.ImageSlidePopup imageData) {
        currentImageData = imageData;
        this.transform.localRotation = Quaternion.Euler(currentImageData.iconRotation);
        cameraPreview.rotation = this.transform.rotation;
        UpdatePreview(currentImageData);
    }

    public void UpdatePreview(VrData.ImageSlidePopup imageData) {

    }
}
