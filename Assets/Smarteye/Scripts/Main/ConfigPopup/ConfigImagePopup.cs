using Crosstales.FB.Demo;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class ConfigImagePopup : MonoBehaviour {
    [SerializeField]
    private InputField input_Title;
    [SerializeField]
    private InputField input_Caption;
    [SerializeField]
    private InputField input_ImageUrl;

    [SerializeField]
    private Image content_Edit;
    [SerializeField]
    private GameObject configureImagePopup;
    [SerializeField]
    private ConfigImage configureImage;

    [Header("Slide Component")]
    [SerializeField]
    private Transform slideNumberContent;
    [SerializeField]
    private ObjectPool slideNumberPool;

    private VrData.ImageSlidePopup currentImageSlidePopup;
    private VrData.ImageSlidePopup imageSlidePopupCache;
    private int currentIndex = 0;

    public static ConfigImagePopup Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        configureImagePopup.SetActive(false);
        configureImage.gameObject.SetActive(false);
    }

    public void CloseConfigure() {
        content_Edit.enabled = true;
        configureImagePopup.SetActive(false);
        configureImage.gameObject.SetActive(false);
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenConfigure(VrData.ImageSlidePopup _currentImageSlidePopup) {
        content_Edit.enabled = false;
        currentImageSlidePopup = _currentImageSlidePopup;
        InitHandler();
        configureImage.InitHandler(imageSlidePopupCache);
        configureImagePopup.SetActive(true);
        configureImage.gameObject.SetActive(true);
        SelectSlide(currentIndex);
        BackHandler.Instance.AssignBackEvent(CloseConfigure);
    }

    private void InitHandler() {
        imageSlidePopupCache = new VrData.ImageSlidePopup();
        imageSlidePopupCache.CopyData(currentImageSlidePopup);
        currentIndex = 0;
        input_Title.text = imageSlidePopupCache.content.title;
        SpawnAllSlideNumber();
    }

    private void SelectSlide(int index) {
        SlideNumber[] slideNumberList = slideNumberContent.GetComponentsInChildren<SlideNumber>();
        if (slideNumberList.Length > currentIndex) {
            slideNumberList[currentIndex].Deselect();
        }
        currentIndex = index;
        input_Caption.text = imageSlidePopupCache.content.slides[currentIndex].caption;

        string imageUrl = $"{StaticUrl.projectPath}{imageSlidePopupCache.content.slides[currentIndex].imgUrl}";
        if (imageUrl.Length > 30) {
            imageUrl = "..." + imageUrl.Substring(imageUrl.Length - 25);
        }

        input_ImageUrl.text = imageUrl;

        configureImage.SelectSlide(currentIndex);
        slideNumberList[currentIndex].Select();
    }

    public void OnTitleFieldEdit() {
        imageSlidePopupCache.content.title = input_Title.text;
        SelectSlide(currentIndex);
        configureImage.UpdateTitle(input_Title.text);
    }

    public void OnCaptionFieldEdit() {
        imageSlidePopupCache.content.slides[currentIndex].caption = input_Caption.text;
        configureImage.UpdateCaption(input_Caption.text);
    }


    public void AddImage() {
        FileManager.Instance.OpenFile(FileType.image, AddImageDone);
    }

    public void AddImageDone(string url) {
        FileInfo fileInfo = new FileInfo(url);
        if (fileInfo.Length > 1000000) {
            MessageHandler.Instance.ActivePanel("Max file size is 1MB");
            return;
        }
        imageSlidePopupCache.content.slides[currentIndex].imgUrl = url;

        string imageUrl = $"{StaticUrl.projectPath}{imageSlidePopupCache.content.slides[currentIndex].imgUrl}";
        if (imageUrl.Length > 30) {
            imageUrl = "..." + imageUrl.Substring(imageUrl.Length - 25);
        }

        input_ImageUrl.text = imageUrl;

        configureImage.UpdateImageUrl();
    }

    public void OnSave() {
        currentImageSlidePopup.CopyData(imageSlidePopupCache);
        StaticData.currentHotspotObj.UpdateTitle(imageSlidePopupCache.content.title);
        CloseConfigure();
    }

    private void SpawnSlideNumber(int index) {
        GameObject g = slideNumberPool.GetObjectFromPool();
        Transform gTransform = g.transform;
        gTransform.SetParent(slideNumberContent);
        gTransform.localScale = Vector3.one;
        gTransform.localPosition = Vector3.zero;
        gTransform.SetAsLastSibling();
        SlideNumber slideNumber = gTransform.GetComponent<SlideNumber>();
        slideNumber.InitObj(index, SelectSlide);
        slideNumber.Deselect();
    }

    public void SpawnAllSlideNumber() {
        ResetAllSlideNumber();
        for (int i = 0; i < imageSlidePopupCache.content.slides.Count; i++) {
            SpawnSlideNumber(i);
        }
    }

    private void ResetAllSlideNumber() {
        SlideNumber[] list = slideNumberContent.GetComponentsInChildren<SlideNumber>();
        for (int i = 0; i < list.Length; i++) {
            slideNumberPool.AddObjectToPool(list[i].gameObject);
        }
    }

    public void AddNewSlide() {
        VrData.ImageSlide slide = new VrData.ImageSlide();
        imageSlidePopupCache.content.slides.Add(slide);
        int newIndex = imageSlidePopupCache.content.slides.Count - 1;
        SpawnSlideNumber(newIndex);
        SelectSlide(newIndex);
    }

    public void DeleteCurrentSlide() {
        if (imageSlidePopupCache.content.slides.Count > 1) {
            imageSlidePopupCache.content.slides.RemoveAt(currentIndex);
            SpawnAllSlideNumber();
            SelectSlide(currentIndex == 0 ? currentIndex : currentIndex - 1);
        }
    }
}
