using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class ConfigImage : MonoBehaviour
{
    [SerializeField]
    private Text title;
    [SerializeField]
    private Text caption;
    [SerializeField]
    private RawImage image;
    [SerializeField]
    private AspectRatioFitter aspectRatio;

    [SerializeField]
    private GameObject buttonNext;
    [SerializeField]
    private GameObject buttonPrev;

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
        UpdateButtonNextPrev();
        UpdateCaption(currentImageData.content.slides[currentIndex].caption);
        UpdateImageUrl();
    }

    public void UpdateTitle(string content) {
        title.text = content;
    }

    public void UpdateCaption(string content) {
        caption.text = content;
    }

    public void UpdateImageUrl() {
        image.color = Color.clear;
        string imgUrl = currentImageData.content.slides[currentIndex].imgUrl;
        if (string.IsNullOrEmpty(imgUrl))
            return;
        StartCoroutine(SetTextureByPath(imgUrl));
    }

    private IEnumerator SetTextureByPath(string path) {
        string fileName = Path.GetFileName(path);
        string filePath = path;
        if (!File.Exists(path)) {
            filePath = Path.Combine(StaticUrl.imageSlideFolderPath, fileName);
            if (!File.Exists(filePath)) {
                Debug.LogWarning("File path didn't exist : " + path);
                yield break;
            }
        }
        Texture2D tex = new Texture2D(4, 4, TextureFormat.ARGB32, false);
        byte[] fileData;
        fileData = File.ReadAllBytes(filePath);
        tex.LoadImage(fileData);
        yield return tex;
        image.color = Color.white;
        image.texture = tex;
        aspectRatio.aspectRatio = (float)tex.width / (float)tex.height;
    }

    public void UpdateButtonNextPrev() {
        buttonNext.SetActive(false);
        buttonPrev.SetActive(false);
        int slidesCount = currentImageData.content.slides.Count;
        if (slidesCount == 1)
            return;
        if (currentIndex == 0) {
            buttonNext.SetActive(true);
        } else if (currentIndex == slidesCount - 1) {
            buttonPrev.SetActive(true);
        } else {
            buttonNext.SetActive(true);
            buttonPrev.SetActive(true);
        }
    }

    public void OnNextButton() {
        int slidesCount = currentImageData.content.slides.Count;
        int newIndex = currentIndex + 1;
        if (newIndex >= slidesCount)
            return;
        SelectSlide(newIndex);

    }

    public void OnPreviousButton() {
        int newIndex = currentIndex - 1;
        if (newIndex < 0)
            return;
        SelectSlide(newIndex);
    }
}
