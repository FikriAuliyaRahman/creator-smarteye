using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfigImage : MonoBehaviour
{
    [SerializeField]
    private Text title;
    [SerializeField]
    private Text caption;

    public GameObject canvasImage;
    [SerializeField]
    private Transform cameraPreview;
    private VrData.ImageSlidePopup currentImageData;
    private int currentIndex = 0;

    public void InitHandler(VrData.ImageSlidePopup imageData) {
        currentImageData = imageData;
        this.transform.localRotation = Quaternion.Euler(currentImageData.iconRotation);
        if (cameraPreview != null)
            cameraPreview.rotation = this.transform.rotation;
        currentIndex = 0;
        UpdateTitle(currentImageData.content.title);
    }

    public void UpdatePreview(VrData.ImageSlidePopup imageData) {
        currentImageData = imageData;
        UpdateTitle(currentImageData.content.title);
        SelectSlide(currentIndex);
    }

    public void SelectSlide(int index) {
        currentIndex = index;
        UpdateCaption(currentImageData.content.slides[currentIndex].caption);
    }

    public void UpdateTitle(string content) {
        title.text = content;
    }

    public void UpdateCaption(string content) {
        caption.text = content;
    }
}
